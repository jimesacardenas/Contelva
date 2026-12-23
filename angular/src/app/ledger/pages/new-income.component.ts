import { LocalizationPipe } from '@abp/ng.core';
import { ToasterService } from '@abp/ng.theme.shared';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import { CreateIncomeDto, IncomeService } from '../../proxy/ledger';
import { ApiError, QUIET } from '../../shared/api-rejection';
import { TaxYearService } from '../../shared/tax-year.service';
import { IncomeFormComponent } from '../components/income-form.component';

@Component({
  selector: 'app-new-income',
  imports: [RouterLink, LocalizationPipe, IncomeFormComponent],
  template: `
    <h1 class="h3">{{ '::Incomes:New' | abpLocalization }}</h1>
    <p><a routerLink="..">{{ '::Incomes:Back' | abpLocalization }}</a></p>
    <app-income-form [saving]="saving()" [rejection]="rejection()" (save)="create($event)" />
  `,
  styles: ':host { display: block; max-width: 40rem; }',
})
export class NewIncomeComponent {
  private readonly incomes = inject(IncomeService);
  private readonly taxYear = inject(TaxYearService);
  private readonly toaster = inject(ToasterService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly saving = signal(false);
  protected readonly rejection = signal<ApiError | null>(null);

  protected create(input: CreateIncomeDto): void {
    this.saving.set(true);
    this.rejection.set(null);
    this.incomes
      .create(input, QUIET)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: income => {
          // The list opens on the year where the new income counts.
          this.taxYear.choose(Number(income.accrualDate!.slice(0, 4)));
          // Without the close button, which ABP leaves without a name.
          this.toaster.success('::Incomes:Saved', undefined, { closable: false });
          void this.router.navigateByUrl('/incomes');
        },
        error: (response: HttpErrorResponse) => {
          this.saving.set(false);
          this.rejection.set(response.error?.error ?? {});
        },
      });
  }
}
