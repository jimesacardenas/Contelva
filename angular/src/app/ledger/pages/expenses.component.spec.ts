import { LocalizationPipe } from '@abp/ng.core';
import { ToasterService } from '@abp/ng.theme.shared';
import { HttpErrorResponse } from '@angular/common/http';
import { Pipe, PipeTransform } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { Subject, of, throwError } from 'rxjs';
import { ExpenseDto, ExpenseService } from '../../proxy/ledger';
import { ProfileService } from '../../proxy/profiles';
import { TaxYearSelectComponent } from '../../shared/tax-year-select.component';
import { ExpenseListComponent } from '../components/expense-list.component';
import { RecordPagerComponent } from '../components/record-pager.component';
import { VoidDialogComponent } from '../components/void-dialog.component';
import { ExpensesComponent } from './expenses.component';

@Pipe({ name: 'abpLocalization' })
class FakeLocalizationPipe implements PipeTransform {
  transform(key: string, ...args: unknown[]): string {
    return [key, ...args].join(' ');
  }
}

const expense: ExpenseDto = {
  id: '1',
  supplier: 'Proveedor Uno',
  concept: 'Material de oficina',
  date: '2027-03-10',
  base: 100,
  vatAmount: 21,
  vatDeductiblePct: 50,
  incomeTaxDeductiblePct: 0,
  voidedAt: null,
};

describe('ExpensesComponent', () => {
  let service: Record<'getList' | 'void', ReturnType<typeof vi.fn>>;
  let modal: { open: ReturnType<typeof vi.fn> };
  let fixture: ComponentFixture<ExpensesComponent>;
  let page: HTMLElement;

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date(2027, 4, 1));
    service = {
      getList: vi.fn(() => of({ items: [expense], totalCount: 1 })),
      void: vi.fn(() => of(expense)),
    };
    modal = { open: vi.fn(() => ({ result: Promise.resolve(), dismiss: vi.fn() })) };
    TestBed.configureTestingModule({
      imports: [ExpensesComponent],
      providers: [
        provideRouter([]),
        { provide: ExpenseService, useValue: service },
        { provide: ProfileService, useValue: { getYears: vi.fn(() => of([2026, 2027])) } },
        { provide: NgbModal, useValue: modal },
        { provide: ToasterService, useValue: { success: vi.fn() } },
      ],
    });
    for (const component of [
      ExpensesComponent,
      ExpenseListComponent,
      TaxYearSelectComponent,
      RecordPagerComponent,
      VoidDialogComponent,
    ]) {
      TestBed.overrideComponent(component, {
        remove: { imports: [LocalizationPipe] },
        add: { imports: [FakeLocalizationPipe] },
      });
    }
  });

  afterEach(() => vi.useRealTimers());

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(ExpensesComponent);
    fixture.autoDetectChanges();
    page = fixture.nativeElement;
    document.body.appendChild(page);
    await fixture.whenStable();
  }

  /** The cards: the table holds the same data for wide screens. */
  const cards = () => page.querySelector('ul')!;

  async function click(selector: string): Promise<void> {
    page.querySelector<HTMLButtonElement>(selector)!.click();
    await fixture.whenStable();
  }

  it('asks for the first page of the current year and shows each expense', async () => {
    await render();

    expect(service.getList).toHaveBeenCalledWith({ year: 2027, skipCount: 0, maxResultCount: 10 }, expect.anything());
    expect(cards().textContent).toContain('Proveedor Uno');
    expect(cards().textContent).toContain('10/03/2027');
    expect(cards().textContent).toContain('50 %');
    expect(cards().textContent).toContain('0 %');
    expect(cards().textContent).toContain('::Expenses:Active');
  });

  it('names the supplier and the concept in each button, as an expense has no number', async () => {
    await render();

    expect(cards().querySelector('button')!.getAttribute('aria-label')).toBe(
      '::Expenses:VoidNamed Proveedor Uno Material de oficina',
    );
  });

  it('asks for another year from its first page', async () => {
    await render();
    const select = page.querySelector('select')!;
    select.selectedIndex = 0;
    select.dispatchEvent(new Event('change'));
    await fixture.whenStable();

    expect(service.getList).toHaveBeenLastCalledWith({ year: 2026, skipCount: 0, maxResultCount: 10 }, expect.anything());
  });

  it('moves between pages', async () => {
    service.getList.mockReturnValue(of({ items: [expense], totalCount: 11 }));
    await render();

    await click('nav button:last-child');

    expect(service.getList).toHaveBeenLastCalledWith({ year: 2027, skipCount: 10, maxResultCount: 10 }, expect.anything());
  });

  it('keeps the pager while the next page arrives, so that the focus stays on it', async () => {
    service.getList.mockReturnValue(of({ items: [expense], totalCount: 11 }));
    await render();
    service.getList.mockReturnValue(new Subject());
    const next = page.querySelector<HTMLButtonElement>('nav button:last-child')!;
    next.focus();

    await click('nav button:last-child');
    await click('nav button:last-child');

    expect(document.activeElement).toBe(next);
    expect(next.getAttribute('aria-disabled')).toBe('true');
    expect(service.getList).toHaveBeenCalledTimes(2);
  });

  it('closes the dialog when the screen is left', async () => {
    const dismiss = vi.fn();
    modal.open.mockReturnValue({ result: new Promise(() => undefined), dismiss });
    await render();
    await click('ul button');

    fixture.destroy();

    expect(dismiss).toHaveBeenCalled();
  });

  it('reads the list again when an expense cannot be voided', async () => {
    service.void.mockReturnValue(throwError(() => new HttpErrorResponse({ status: 500 })));
    await render();

    await click('ul button');

    expect(service.getList).toHaveBeenCalledTimes(2);
    expect(document.activeElement).toBe(page.querySelector('h1'));
  });

  it('says so when the year has no expenses', async () => {
    service.getList.mockReturnValue(of({ items: [], totalCount: 0 }));

    await render();

    expect(page.textContent).toContain('::Expenses:Empty 2027');
    expect(page.querySelector('ul')).toBeNull();
  });

  it('marks a voided expense, which cannot be voided again', async () => {
    service.getList.mockReturnValue(of({ items: [{ ...expense, voidedAt: '2027-03-11T10:00:00Z' }], totalCount: 1 }));

    await render();

    expect(cards().textContent).toContain('::Expenses:Voided');
    expect(cards().querySelector('button')).toBeNull();
  });

  it('voids an expense after a confirmation, and reads the list again', async () => {
    await render();

    await click('ul button');

    expect(modal.open).toHaveBeenCalled();
    expect(service.void).toHaveBeenCalledWith('1');
    expect(service.getList).toHaveBeenCalledTimes(2);
    expect(document.activeElement).toBe(page.querySelector('h1'));
  });

  it('voids nothing without the confirmation', async () => {
    modal.open.mockReturnValue({ result: Promise.reject(), dismiss: vi.fn() });
    await render();

    await click('ul button');

    expect(service.void).not.toHaveBeenCalled();
  });

  it('tries again when the list cannot be read', async () => {
    service.getList.mockReturnValueOnce(throwError(() => new HttpErrorResponse({ status: 500 })));
    await render();
    expect(page.querySelector('[role=alert]')!.textContent).toContain('::Expenses:LoadFailed');

    await click('button.btn-primary');

    expect(cards().textContent).toContain('Proveedor Uno');
  });
});
