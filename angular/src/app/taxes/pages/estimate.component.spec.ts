import { LocalizationPipe } from '@abp/ng.core';
import { HttpErrorResponse } from '@angular/common/http';
import { Pipe, PipeTransform } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, ParamMap, convertToParamMap, provideRouter } from '@angular/router';
import { BehaviorSubject, of, throwError } from 'rxjs';
import { EstimateDto, EstimateService, Model130Exemption } from '../../proxy/taxes';
import { TaxYearService } from '../../shared/tax-year.service';
import { EstimateRecordsComponent } from '../components/estimate-records.component';
import { EstimateTicketComponent } from '../components/estimate-ticket.component';
import { EstimateComponent } from './estimate.component';

@Pipe({ name: 'abpLocalization' })
class FakeLocalizationPipe implements PipeTransform {
  transform(key: string, ...args: unknown[]): string {
    return [key, ...args].join(' ');
  }
}

/** CP-01 of docs/requirements.md. */
const records: Pick<EstimateDto, 'incomes' | 'expenses'> = {
  incomes: [
    { id: '1', number: 'F-1', customer: 'Cliente Uno', accrualDate: '2027-02-10', base: 5000, vatAmount: 1050, withholdingAmount: 300 },
  ],
  expenses: [
    { id: '2', supplier: 'Proveedor Uno', concept: 'Material', date: '2027-03-10', base: 1000, vatAmount: 211, deductibleVat: 210, incomeTaxExpense: 1001 },
  ],
};
const model303: EstimateDto = {
  year: 2027,
  quarter: 1,
  model: 303,
  model303: { vatCharged: 1050, vatDeductible: 210, creditApplied: 0, result: 840, toSetAside: 840 },
  ...records,
};
const model130: EstimateDto = {
  year: 2027,
  quarter: 1,
  model: 130,
  model130: {
    required: true,
    reason: null,
    payment: 460,
    boxes: { box03: 4000, box04: 760, box05: 1, box06: 300, box07: 460, box13: 2, box14: 461, box15: 3, box19: 462 },
  } as EstimateDto['model130'],
  ...records,
};

describe('EstimateComponent', () => {
  let get: ReturnType<typeof vi.fn>;
  let params: BehaviorSubject<ParamMap>;
  let fixture: ComponentFixture<EstimateComponent>;
  let page: HTMLElement;

  beforeEach(() => {
    get = vi.fn(() => of(model303));
    params = new BehaviorSubject(address('303'));
    TestBed.configureTestingModule({
      imports: [EstimateComponent],
      providers: [
        provideRouter([]),
        { provide: EstimateService, useValue: { get } },
        { provide: ActivatedRoute, useValue: { paramMap: params } },
      ],
    });
    for (const component of [EstimateComponent, EstimateTicketComponent, EstimateRecordsComponent]) {
      TestBed.overrideComponent(component, {
        remove: { imports: [LocalizationPipe] },
        add: { imports: [FakeLocalizationPipe] },
      });
    }
  });

  function address(model: string): ParamMap {
    return convertToParamMap({ year: '2027', quarter: '1', model });
  }

  async function render(estimate?: EstimateDto): Promise<void> {
    if (estimate) {
      get.mockReturnValue(of(estimate));
    }
    fixture = TestBed.createComponent(EstimateComponent);
    fixture.autoDetectChanges();
    page = fixture.nativeElement;
    document.body.appendChild(page);
    await fixture.whenStable();
  }

  function fail(status: number, message?: string): void {
    get.mockReturnValue(throwError(() => new HttpErrorResponse({ status, error: { error: { message } } })));
  }

  /** The text without the spaces of the template and of the amounts. */
  const text = (selector: string) => page.querySelector(selector)!.textContent!.replace(/\s+/g, ' ');
  const cards = () => [...page.querySelectorAll('app-estimate-records ul')].map(x => x.textContent!.replace(/\s+/g, ' '));

  it('shows the concepts of the model 303 and the records of the quarter', async () => {
    await render();

    expect(get).toHaveBeenCalledWith(2027, 1, 303, expect.anything());
    expect(text('h1')).toBe('::Estimate:Title 303 1 2027');
    expect(text('app-estimate-ticket')).toMatch(/VatCharged €?1,050.*VatDeductible €?210.*CreditApplied €?0.*Result €?840.*ToSetAside ?€?840/);
    expect(page.textContent).toContain('::Estimate:Incomes');
    expect(cards()[0]).toMatch(/F-1.*Cliente Uno.*10\/02\/2027.*Base €?5,000.*Incomes:VatAmount €?1,050/);
    expect(cards()[1]).toMatch(/Proveedor Uno.*Material.*10\/03\/2027.*Base €?1,000.*Expenses:VatAmount €?211.*DeductibleVat €?210/);
  });

  it('shows the boxes of the model 130, with their number, and the records since 1 January', async () => {
    await render(model130);

    expect(text('app-estimate-ticket')).toMatch(
      /Box 03 .*4,000.*Box 04 .*760.*Box 05 .*1\.00.*Box 06 .*300.*Box 07 .*460.*Box 13 .*2\.00.*Box 14 .*461.*Box 15 .*3\.00.*Box 19 .*462.*ToSetAside ?€?460/,
    );
    expect(page.textContent).toContain('::Estimate:IncomesSinceJanuary');
    expect(cards()[0]).toMatch(/Incomes:WithholdingAmount €?300/);
    expect(cards()[1]).toMatch(/IncomeTaxExpense €?1,001/);
  });

  it('keeps the sign of a negative model 303, with nothing to set aside', async () => {
    await render({ ...model303, model303: { ...model303.model303!, result: -160, toSetAside: 0 } });

    expect(text('app-estimate-ticket')).toMatch(/Result -€?160.*ToSetAside ?€?0\.00/);
  });

  it('says what each model leaves out', async () => {
    await render();
    expect(text('section')).toContain('::Estimate:Excluded:ReverseCharge');
    expect(text('section')).not.toContain('Simplified');

    get.mockReturnValue(of(model130));
    params.next(address('130'));
    await fixture.whenStable();

    expect(get).toHaveBeenLastCalledWith(2027, 1, 130, expect.anything());
    expect(text('section')).toContain('::Estimate:Excluded:Simplified');
    expect(text('section')).not.toContain('ReverseCharge');
  });

  it.each([
    [Model130Exemption.ByWithholdings, '::Profile:Model130:ExemptByWithholdings'],
    [Model130Exemption.ByRefund, '::Profile:Model130:ExemptByRefund'],
    [Model130Exemption.ActivityNotStarted, '::Estimate:ActivityNotStarted'],
  ])('says why the model 130 is not required, without figures (%s)', async (reason, expected) => {
    await render({
      ...model130,
      model130: { required: false, reason, payment: 0, boxes: null } as unknown as EstimateDto['model130'],
      incomes: [],
      expenses: [],
    });

    expect(text('app-estimate-ticket').trim()).toBe(expected);
    expect(page.textContent).not.toMatch(/\d\.\d\d/);
    expect(page.querySelector('app-estimate-records, section')).toBeNull();
  });

  it('says so when the period has no records', async () => {
    await render({ ...model303, incomes: [], expenses: [] });

    expect(page.textContent).toContain('::Estimate:NoIncomes');
    expect(page.textContent).toContain('::Estimate:NoExpenses');
  });

  it('leads to the profile of the year when there is none', async () => {
    fail(404);

    await render();

    expect(text('[role=alert]')).toBe('::Estimate:WithoutProfile 2027');
    expect(page.querySelector('a')!.getAttribute('href')).toBe('/profile');
    expect(TestBed.inject(TaxYearService).pick([2026, 2027, 2028])).toBe(2027);
    expect(page.querySelector('app-estimate-ticket')).toBeNull();
  });

  it('shows why the API rejects a year without rules', async () => {
    fail(422, 'Contelva no tiene reglas fiscales para 2025.');

    await render();

    expect(text('[role=alert]')).toBe('Contelva no tiene reglas fiscales para 2025.');
    expect(page.querySelector('button')).toBeNull();
  });

  it('tries again when the estimate cannot be read', async () => {
    fail(500, 'Error interno');
    await render();
    expect(text('[role=alert]')).toBe('::Estimate:LoadFailed');

    get.mockReturnValue(of(model303));
    page.querySelector('button')!.click();
    await fixture.whenStable();

    expect(document.activeElement).toBe(page.querySelector('h1'));
    expect(page.querySelector('app-estimate-ticket')).not.toBeNull();
  });
});
