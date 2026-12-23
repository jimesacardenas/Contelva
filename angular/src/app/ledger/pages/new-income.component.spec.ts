import { LocalizationPipe } from '@abp/ng.core';
import { ToasterService } from '@abp/ng.theme.shared';
import { HttpErrorResponse } from '@angular/common/http';
import { Pipe, PipeTransform } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { IncomeService } from '../../proxy/ledger';
import { TaxYearService } from '../../shared/tax-year.service';
import { IncomeFormComponent } from '../components/income-form.component';
import { NewIncomeComponent } from './new-income.component';

@Pipe({ name: 'abpLocalization' })
class FakeLocalizationPipe implements PipeTransform {
  transform(key: string): string {
    return key;
  }
}

const rejected = (status: number, error: object) => throwError(() => new HttpErrorResponse({ status, error: { error } }));

describe('NewIncomeComponent', () => {
  let service: { create: ReturnType<typeof vi.fn> };
  let fixture: ComponentFixture<NewIncomeComponent>;
  let page: HTMLElement;

  beforeEach(() => {
    service = { create: vi.fn(() => of({ accrualDate: '2026-12-30' })) };
    TestBed.configureTestingModule({
      imports: [NewIncomeComponent],
      providers: [
        provideRouter([]),
        { provide: IncomeService, useValue: service },
        { provide: ToasterService, useValue: { success: vi.fn() } },
      ],
    });
    for (const component of [NewIncomeComponent, IncomeFormComponent]) {
      TestBed.overrideComponent(component, {
        remove: { imports: [LocalizationPipe] },
        add: { imports: [FakeLocalizationPipe] },
      });
    }
  });

  async function render(): Promise<void> {
    vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    fixture = TestBed.createComponent(NewIncomeComponent);
    fixture.autoDetectChanges();
    page = fixture.nativeElement;
    document.body.appendChild(page);
    await fixture.whenStable();
  }

  const field = <T extends HTMLElement = HTMLInputElement>(id: string) => page.querySelector<T>(`#${id}`)!;

  async function type(id: string, value: string): Promise<void> {
    const input = field(id);
    input.value = value;
    input.dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  async function choose(id: string, label: string): Promise<void> {
    const select = field<HTMLSelectElement>(id);
    select.selectedIndex = [...select.options].findIndex(x => x.textContent!.trim() === label);
    select.dispatchEvent(new Event('change'));
    await fixture.whenStable();
  }

  async function submit(): Promise<void> {
    page.querySelector<HTMLButtonElement>('button[type=submit]')!.click();
    await fixture.whenStable();
  }

  async function fillAll(vatRate = '21 %'): Promise<void> {
    await type('number', 'F-1');
    await type('customer', 'Cliente Uno');
    await type('issueDate', '2027-01-05');
    await type('operationDate', '2026-12-30');
    await type('base', '1000');
    await choose('vatRate', vatRate);
    await choose('withholdingRate', '15 %');
  }

  it('saves the income and opens the list on the year where it counts', async () => {
    await render();
    await fillAll();

    await submit();

    expect(service.create).toHaveBeenCalledWith(
      {
        number: 'F-1',
        customer: 'Cliente Uno',
        issueDate: '2027-01-05',
        operationDate: '2026-12-30',
        base: 1000,
        vatRate: 21,
        withholdingRate: 15,
      },
      expect.anything(),
    );
    expect(TestBed.inject(TaxYearService).pick([2026, 2027])).toBe(2026);
    expect(TestBed.inject(Router).navigateByUrl).toHaveBeenCalledWith('/incomes');
  });

  it('sends no operation date when there is none', async () => {
    await render();
    await fillAll();
    await type('operationDate', '');

    await submit();

    expect(service.create.mock.calls[0][0].operationDate).toBeNull();
  });

  it('does not send an incomplete form, and takes the focus to the first field', async () => {
    await render();

    await submit();

    expect(service.create).not.toHaveBeenCalled();
    expect(field('number').getAttribute('aria-invalid')).toBe('true');
    expect(document.activeElement).toBe(field('number'));
  });

  it('sends an income without VAT as 0, so that the API explains why it is rejected', async () => {
    service.create.mockReturnValue(rejected(422, { code: 'Contelva:IncomeWithoutVat', message: 'no VAT' }));
    await render();
    await fillAll('::Incomes:WithoutVatOption');

    await submit();

    expect(service.create.mock.calls[0][0].vatRate).toBe(0);
    expect(page.querySelector('[role=alert]')!.textContent).toContain('no VAT');
  });

  it('marks the field that the API rejects, and tells a screen reader why', async () => {
    service.create.mockReturnValue(
      rejected(400, { validationErrors: [{ message: 'two decimals', members: ['base'] }] }),
    );
    await render();
    await fillAll();

    await submit();

    expect(field('base').getAttribute('aria-describedby')).toBe('base-error');
    expect(field('base-error').textContent).toContain('two decimals');
    expect(document.activeElement).toBe(field('base'));
  });

  it('says that it could not be saved when the API gives no reason', async () => {
    service.create.mockReturnValue(throwError(() => new HttpErrorResponse({ status: 0 })));
    await render();
    await fillAll();

    await submit();

    expect(page.querySelector('[role=alert]')!.textContent).toContain('::Incomes:SaveFailed');
  });
});
