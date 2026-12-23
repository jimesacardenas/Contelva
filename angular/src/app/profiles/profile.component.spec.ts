import { LocalizationPipe } from '@abp/ng.core';
import { HttpErrorResponse } from '@angular/common/http';
import { Pipe, PipeTransform } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { ProfileDto, ProfileService } from '../proxy/profiles';
import { TaxYearSelectComponent } from '../shared/tax-year-select.component';
import { ProfileComponent } from './profile.component';

@Pipe({ name: 'abpLocalization' })
class FakeLocalizationPipe implements PipeTransform {
  transform(key: string, ...args: unknown[]): string {
    return [key, ...args].join(' ');
  }
}

const saved: ProfileDto = {
  year: 2027,
  activityType: 0,
  activityStartDate: '2020-03-15',
  previousYearNetIncome: 18000,
  previousYearWithheldPct: 75,
  openingVatCredit: 120,
  referenceTurnover: 42000,
  referenceTaxBalance: -1500,
  referenceInstalments: 1600,
  model130: 1,
};

const fail = (status: number, code?: string) =>
  throwError(() => new HttpErrorResponse({ status, error: { error: { code, message: 'server says no', data: { CaseNames: 'TurnoverLimit' } } } }));

describe('ProfileComponent', () => {
  let service: Record<'get' | 'getYears' | 'update', ReturnType<typeof vi.fn>>;
  let profiles: Record<number, ProfileDto>;
  let fixture: ComponentFixture<ProfileComponent>;
  let page: HTMLElement;

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date(2027, 4, 1));
    profiles = {};
    service = {
      getYears: vi.fn(() => of([2026, 2027])),
      get: vi.fn((year: number) => (profiles[year] ? of(profiles[year]) : fail(404))),
      update: vi.fn(() => of(saved)),
    };
    TestBed.configureTestingModule({
      imports: [ProfileComponent],
      providers: [{ provide: ProfileService, useValue: service }],
    });
    for (const component of [ProfileComponent, TaxYearSelectComponent]) {
      TestBed.overrideComponent(component, {
        remove: { imports: [LocalizationPipe] },
        add: { imports: [FakeLocalizationPipe] },
      });
    }
  });

  afterEach(() => vi.useRealTimers());

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(ProfileComponent);
    fixture.autoDetectChanges();
    page = fixture.nativeElement;
    document.body.appendChild(page);
    await fixture.whenStable();
  }

  const field = <T extends HTMLElement = HTMLInputElement>(id: string) => page.querySelector<T>(`#${id}`)!;

  async function type(id: string, value: string): Promise<void> {
    const input = field(id);
    input.value = value;
    input.dispatchEvent(new Event(input.tagName === 'SELECT' ? 'change' : 'input'));
    await fixture.whenStable();
  }

  async function submit(): Promise<void> {
    page.querySelector<HTMLButtonElement>('button[type=submit]')!.click();
    await fixture.whenStable();
  }

  async function fillAll(): Promise<void> {
    for (const [id, value] of [
      ['activityStartDate', '2020-03-15'],
      ['previousYearNetIncome', '18000'],
      ['previousYearWithheldPct', '75'],
      ['openingVatCredit', '120'],
      ['referenceTurnover', '42000'],
      ['referenceTaxBalance', '-1500'],
      ['referenceInstalments', '1600'],
    ]) {
      await type(id, value);
    }
  }

  it('opens on the current year and offers only the years with tax rules', async () => {
    await render();

    const select = field<HTMLSelectElement>('year');
    expect([...select.options].map(o => o.textContent!.trim())).toEqual(['2026', '2027']);
    expect(select.options[select.selectedIndex].textContent!.trim()).toBe('2027');
  });

  it('opens on the last year with rules when the current one has none', async () => {
    vi.setSystemTime(new Date(2029, 0, 1));

    await render();

    expect(service.get).toHaveBeenCalledWith(2027, expect.anything());
  });

  it('remembers the chosen year', async () => {
    await render();
    const select = field<HTMLSelectElement>('year');
    select.selectedIndex = 0;
    select.dispatchEvent(new Event('change'));
    await fixture.whenStable();
    fixture.destroy();

    await render();

    expect(field<HTMLSelectElement>('year').selectedIndex).toBe(0);
  });

  it('shows the saved data and whether the model 130 has to be filed', async () => {
    profiles[2027] = saved;

    await render();

    expect(field('referenceTurnover').value).toBe('42000');
    expect(page.textContent).toContain('::Profile:Model130:ExemptByWithholdings');
  });

  it('saves the data of the chosen year', async () => {
    await render();
    await fillAll();

    await submit();

    expect(service.update).toHaveBeenCalledWith(
      2027,
      {
        unsupportedCases: [],
        activityType: 0,
        activityStartDate: '2020-03-15',
        previousYearNetIncome: 18000,
        previousYearWithheldPct: 75,
        openingVatCredit: 120,
        referenceTurnover: 42000,
        referenceTaxBalance: -1500,
        referenceInstalments: 1600,
      },
      expect.anything(),
    );
    expect(page.textContent).toContain('::Profile:Saved');
    expect(page.textContent).toContain('::Profile:Model130:ExemptByWithholdings');
  });

  it('does not send an incomplete form', async () => {
    await render();

    await submit();

    expect(service.update).not.toHaveBeenCalled();
    expect(field('activityStartDate').getAttribute('aria-invalid')).toBe('true');
  });

  it('asks a business for no withheld percentage', async () => {
    await render();
    await fillAll();
    const type_ = field<HTMLSelectElement>('activityType');
    type_.selectedIndex = 1;
    type_.dispatchEvent(new Event('change'));
    await fixture.whenStable();

    await submit();

    expect(field('previousYearWithheldPct')).toBeNull();
    expect(service.update.mock.calls[0][1]).toMatchObject({ activityType: 1, previousYearWithheldPct: null });
  });

  it('does not ask for the VAT credit when the previous year is in Contelva', async () => {
    profiles[2026] = { ...saved, year: 2026 };
    await render();

    expect(field('openingVatCredit')).toBeNull();
  });

  it('shows the cause of a declared unsupported case and no figure, without sending anything', async () => {
    profiles[2027] = saved;
    await render();
    field('case-0').click();
    await fixture.whenStable();

    await submit();

    expect(service.update).not.toHaveBeenCalled();
    expect(page.textContent).toContain('::Profile:UnsupportedTitle');
    expect(page.textContent).toContain('::UnsupportedCase:Modules');
    expect(page.textContent).not.toContain('::Profile:Model130');
    expect(page.querySelector('input[type=number]')?.closest('[hidden]')).not.toBeNull();
  });

  it('shows the turnover limit when the API rejects the profile', async () => {
    service.update.mockReturnValue(fail(422, 'Contelva:UnsupportedCase'));
    await render();
    await fillAll();

    await submit();

    expect(page.textContent).toContain('::UnsupportedCase:TurnoverLimit');
  });

  it('shows what the API says about data it rejects', async () => {
    service.update.mockReturnValue(fail(400));
    await render();
    await fillAll();

    await submit();

    expect(page.querySelector('[role=alert]')!.textContent).toContain('server says no');
  });

  it('tries again to read the years, without reloading the page', async () => {
    service.getYears.mockReturnValueOnce(fail(500));
    await render();

    page.querySelector<HTMLButtonElement>('button')!.click();
    await fixture.whenStable();

    expect(page.querySelector('form')).not.toBeNull();
  });

  it('marks the field that the API rejects, and tells a screen reader why', async () => {
    service.update.mockReturnValue(
      throwError(
        () =>
          new HttpErrorResponse({
            status: 400,
            error: { error: { validationErrors: [{ message: 'out of range', members: ['previousYearNetIncome'] }] } },
          }),
      ),
    );
    await render();
    await fillAll();

    await submit();

    const input = field('previousYearNetIncome');
    expect(input.getAttribute('aria-invalid')).toBe('true');
    expect(input.getAttribute('aria-describedby')).toContain('previousYearNetIncome-error');
    expect(field('previousYearNetIncome-error').textContent).toContain('out of range');
    expect(document.activeElement).toBe(input);
  });

  it('keeps figures hidden while a case stays ticked, and gives the focus back', async () => {
    profiles[2027] = saved;
    await render();
    field('case-0').click();
    await submit();

    page.querySelector<HTMLButtonElement>('button[type=button]')!.click();
    await fixture.whenStable();

    expect(page.textContent).not.toContain('::Profile:Model130');
    expect(document.activeElement).toBe(field('case-0'));
  });

  it('stops saying that it is saved once something changes', async () => {
    await render();
    await fillAll();
    await submit();

    await type('referenceTurnover', '1');

    expect(page.textContent).not.toContain('::Profile:Saved');
  });

  it('offers no form when the profile cannot be read, so that nothing gets overwritten', async () => {
    service.get.mockReturnValue(fail(500));

    await render();

    expect(page.querySelector('form')).toBeNull();
    expect(page.querySelector('[role=alert]')!.textContent).toContain('::Profile:LoadFailed');
  });
});
