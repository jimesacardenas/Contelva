import { LocalizationPipe } from '@abp/ng.core';
import { ToasterService } from '@abp/ng.theme.shared';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import { CreateExpenseDto, ExpenseService } from '../../proxy/ledger';
import { ApiError, QUIET } from '../../shared/api-rejection';
import { TaxYearService } from '../../shared/tax-year.service';
import { ExpenseFormComponent } from '../components/expense-form.component';

@Component({
  selector: 'app-new-expense',
  imports: [RouterLink, LocalizationPipe, ExpenseFormComponent],
  template: `
    <h1 class="h3">{{ '::Expenses:New' | abpLocalization }}</h1>
    <p><a routerLink="..">{{ '::Expenses:Back' | abpLocalization }}</a></p>
    <app-expense-form [saving]="saving()" [rejection]="rejection()" (save)="create($event)" />
  `,
  styles: ':host { display: block; max-width: 40rem; }',
})
export class NewExpenseComponent {
  private readonly expenses = inject(ExpenseService);
  private readonly taxYear = inject(TaxYearService);
  private readonly toaster = inject(ToasterService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly saving = signal(false);
  protected readonly rejection = signal<ApiError | null>(null);

  protected create(input: CreateExpenseDto): void {
    this.saving.set(true);
    this.rejection.set(null);
    this.expenses
      .create(input, QUIET)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: expense => {
          // The list opens on the year where the new expense counts.
          this.taxYear.choose(Number(expense.date!.slice(0, 4)));
          // Without the close button, which ABP leaves without a name.
          this.toaster.success('::Expenses:Saved', undefined, { closable: false });
          void this.router.navigateByUrl('/expenses');
        },
        error: (response: HttpErrorResponse) => {
          this.saving.set(false);
          this.rejection.set(response.error?.error ?? {});
        },
      });
  }
}
