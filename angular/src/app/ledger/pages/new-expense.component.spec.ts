import { LocalizationPipe } from '@abp/ng.core';
import { ToasterService } from '@abp/ng.theme.shared';
import { HttpErrorResponse } from '@angular/common/http';
import { Pipe, PipeTransform } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { ExpenseService } from '../../proxy/ledger';
import { TaxYearService } from '../../shared/tax-year.service';
import { ExpenseFormComponent } from '../components/expense-form.component';
import { NewExpenseComponent } from './new-expense.component';

@Pipe({ name: 'abpLocalization' })
class FakeLocalizationPipe implements PipeTransform {
  transform(key: string): string {
    return key;
  }
}

const rejected = (status: number, error: object) => throwError(() => new HttpErrorResponse({ status, error: { error } }));

describe('NewExpenseComponent', () => {
  let service: { create: ReturnType<typeof vi.fn> };
  let fixture: ComponentFixture<NewExpenseComponent>;
  let page: HTMLElement;

  beforeEach(() => {
    service = { create: vi.fn(() => of({ date: '2026-12-30' })) };
    TestBed.configureTestingModule({
      imports: [NewExpenseComponent],
      providers: [
        provideRouter([]),
        { provide: ExpenseService, useValue: service },
        { provide: ToasterService, useValue: { success: vi.fn() } },
      ],
    });
    for (const component of [NewExpenseComponent, ExpenseFormComponent]) {
      TestBed.overrideComponent(component, {
        remove: { imports: [LocalizationPipe] },
        add: { imports: [FakeLocalizationPipe] },
      });
    }
  });

  async function render(): Promise<void> {
    vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    fixture = TestBed.createComponent(NewExpenseComponent);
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

  async function submit(): Promise<void> {
    page.querySelector<HTMLButtonElement>('button[type=submit]')!.click();
    await fixture.whenStable();
  }

  async function fillAll(): Promise<void> {
    await type('supplier', 'Proveedor Uno');
    await type('date', '2026-12-30');
    await type('concept', 'Material de oficina');
    await type('base', '100');
    await type('vatAmount', '21');
  }

  it('warns about capital goods before anything is typed', async () => {
    await render();

    expect(page.textContent).toContain('::Expenses:CapitalGoods');
  });

  it('saves the expense, fully deductible by default, and opens the list on its year', async () => {
    await render();
    await fillAll();

    await submit();

    expect(service.create).toHaveBeenCalledWith(
      {
        supplier: 'Proveedor Uno',
        date: '2026-12-30',
        concept: 'Material de oficina',
        base: 100,
        vatAmount: 21,
        vatDeductiblePct: 100,
        incomeTaxDeductiblePct: 100,
      },
      expect.anything(),
    );
    expect(TestBed.inject(TaxYearService).pick([2026, 2027])).toBe(2026);
    expect(TestBed.inject(Router).navigateByUrl).toHaveBeenCalledWith('/expenses');
  });

  it('accepts 0 as the VAT and as the deductible percentages', async () => {
    await render();
    await fillAll();
    await type('vatAmount', '0');
    await type('vatDeductiblePct', '50');
    await type('incomeTaxDeductiblePct', '0');

    await submit();

    expect(service.create.mock.calls[0][0]).toMatchObject({ vatAmount: 0, vatDeductiblePct: 50, incomeTaxDeductiblePct: 0 });
  });

  it.each([
    ['vatAmount', ''],
    ['vatDeductiblePct', ''],
    ['incomeTaxDeductiblePct', '101'],
  ])('does not send %s with the value "%s"', async (id, value) => {
    await render();
    await fillAll();
    await type(id, value);

    await submit();

    expect(service.create).not.toHaveBeenCalled();
    expect(document.activeElement).toBe(field(id));
  });

  it('does not send an incomplete form, and takes the focus to the first field', async () => {
    await render();

    await submit();

    expect(service.create).not.toHaveBeenCalled();
    expect(field('supplier').getAttribute('aria-invalid')).toBe('true');
    expect(document.activeElement).toBe(field('supplier'));
  });

  it('shows apart what the API rejects without naming a field', async () => {
    service.create.mockReturnValue(rejected(422, { code: 'Contelva:UnsupportedTaxYear', message: 'no rules' }));
    await render();
    await fillAll();

    await submit();

    expect(page.querySelector('[role=alert]')!.textContent).toContain('no rules');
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

  it('says that it may not have been saved when the API gives no reason', async () => {
    service.create.mockReturnValue(throwError(() => new HttpErrorResponse({ status: 0 })));
    await render();
    await fillAll();

    await submit();

    expect(page.querySelector('[role=alert]')!.textContent).toContain('::Expenses:SaveFailed');
  });
});
