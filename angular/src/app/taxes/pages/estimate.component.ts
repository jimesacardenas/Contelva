import { LocalizationPipe } from '@abp/ng.core';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, ElementRef, computed, inject, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Subject, catchError, map, merge, of, switchMap, tap } from 'rxjs';
import { EstimateDto, EstimateService } from '../../proxy/taxes';
import { QUIET } from '../../shared/api-rejection';
import { TaxYearService } from '../../shared/tax-year.service';
import { EstimateRecordsComponent, RecordColumn } from '../components/estimate-records.component';
import { EstimateTicketComponent } from '../components/estimate-ticket.component';

/** What Contelva does not calculate: "Fuera de alcance" in docs/requirements.md. */
const EXCLUDED_303 = ['CorrectiveInvoices', 'ReverseCharge', 'CashAccounting', 'SeveralVatRates', 'WithoutVat'];
const EXCLUDED_130 = ['Simplified', 'Model115', 'CashBasis', 'CapitalGoods'];

const INCOME_COLUMNS: RecordColumn[] = [
  { prop: 'number', name: '::Incomes:Number', type: 'text' },
  { prop: 'customer', name: '::Incomes:Customer', type: 'text' },
  { prop: 'accrualDate', name: '::Incomes:AccrualDate', type: 'date' },
  { prop: 'base', name: '::Incomes:Base', type: 'amount' },
];
const EXPENSE_COLUMNS: RecordColumn[] = [
  { prop: 'supplier', name: '::Expenses:Supplier', type: 'text' },
  { prop: 'concept', name: '::Expenses:Concept', type: 'text' },
  { prop: 'date', name: '::Expenses:Date', type: 'date' },
  { prop: 'base', name: '::Expenses:Base', type: 'amount' },
  { prop: 'vatAmount', name: '::Expenses:VatAmount', type: 'amount' },
];

/** The records behind each model, with what each one adds to it in the last column. */
const LISTS_303 = {
  incomes: {
    title: '::Estimate:Incomes',
    columns: [...INCOME_COLUMNS, { prop: 'vatAmount', name: '::Incomes:VatAmount', type: 'amount' } as RecordColumn],
  },
  expenses: {
    title: '::Estimate:Expenses',
    columns: [...EXPENSE_COLUMNS, { prop: 'deductibleVat', name: '::Estimate:DeductibleVat', type: 'amount' } as RecordColumn],
  },
};
const LISTS_130 = {
  incomes: {
    title: '::Estimate:IncomesSinceJanuary',
    columns: [...INCOME_COLUMNS, { prop: 'withholdingAmount', name: '::Incomes:WithholdingAmount', type: 'amount' } as RecordColumn],
  },
  expenses: {
    title: '::Estimate:ExpensesSinceJanuary',
    columns: [...EXPENSE_COLUMNS, { prop: 'incomeTaxExpense', name: '::Estimate:IncomeTaxExpense', type: 'amount' } as RecordColumn],
  },
};

/** The detail of a model in a quarter: its boxes, the records they are made of and what they leave out. */
@Component({
  selector: 'app-estimate',
  templateUrl: './estimate.component.html',
  imports: [RouterLink, LocalizationPipe, EstimateTicketComponent, EstimateRecordsComponent],
})
export class EstimateComponent {
  private readonly estimates = inject(EstimateService);
  private readonly taxYear = inject(TaxYearService);
  private readonly heading = viewChild.required<ElementRef<HTMLElement>>('heading');
  private readonly retried = new Subject<void>();

  /** As the address says. The API rejects what is not valid. */
  protected readonly request = signal({ year: '', quarter: '', model: '' });
  protected readonly status = signal<'loading' | 'without-profile' | 'rejected' | 'failed' | 'ready'>('loading');
  protected readonly rejection = signal('');
  protected readonly estimate = signal<EstimateDto | null>(null);

  protected readonly hasFigures = computed(() => !!this.estimate()?.model303 || !!this.estimate()?.model130?.required);
  protected readonly lists = computed(() => (this.estimate()?.model === 303 ? LISTS_303 : LISTS_130));
  protected readonly excluded = computed(() =>
    (this.estimate()?.model === 303 ? EXCLUDED_303 : EXCLUDED_130).map(x => `::Estimate:Excluded:${x}`),
  );

  constructor() {
    const asked = inject(ActivatedRoute).paramMap.pipe(
      tap(params =>
        this.request.set({ year: params.get('year')!, quarter: params.get('quarter')!, model: params.get('model')! }),
      ),
    );
    merge(asked, this.retried)
      .pipe(
        tap(() => this.status.set('loading')),
        switchMap(() => {
          const { year, quarter, model } = this.request();
          return this.estimates.get(+year, +quarter, +model, QUIET).pipe(
            map(estimate => ({ estimate, error: null })),
            catchError((error: HttpErrorResponse) => of({ estimate: null, error })),
          );
        }),
        takeUntilDestroyed(),
      )
      .subscribe(({ estimate, error }) => (error ? this.reject(error) : this.show(estimate)));
  }

  protected retry(): void {
    // The button is about to disappear.
    this.heading().nativeElement.focus();
    this.retried.next();
  }

  private show(estimate: EstimateDto | null): void {
    this.estimate.set(estimate);
    this.status.set('ready');
  }

  private reject(error: HttpErrorResponse): void {
    const { message, validationErrors } = error.error?.error ?? {};
    if (error.status === 404) {
      // The profile opens in the year that lacks one.
      this.taxYear.choose(+this.request().year);
      this.status.set('without-profile');
    } else if ((error.status === 400 || error.status === 422) && message) {
      this.rejection.set(validationErrors?.length ? validationErrors.map((x: { message: string }) => x.message).join(' ') : message);
      this.status.set('rejected');
    } else {
      this.status.set('failed');
    }
  }
}
