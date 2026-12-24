import { ToasterService } from '@abp/ng.theme.shared';
import { HttpErrorResponse } from '@angular/common/http';
import { DestroyRef, Directive, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import { ApiError } from '../../shared/api-rejection';
import { TaxYearService } from '../../shared/tax-year.service';

/** What the screens that record a new income or expense share: sending it, and what happens afterwards. */
@Directive()
export abstract class NewRecordPage<TInput, TSaved> {
  private readonly taxYear = inject(TaxYearService);
  private readonly toaster = inject(ToasterService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly saving = signal(false);
  protected readonly rejection = signal<ApiError | null>(null);

  /** The text shown once the record has been saved. */
  protected abstract readonly savedText: string;
  protected abstract readonly listUrl: string;
  protected abstract send(input: TInput): Observable<TSaved>;
  /** The date that decides where the record counts. */
  protected abstract dateOf(saved: TSaved): string;

  protected create(input: TInput): void {
    this.saving.set(true);
    this.rejection.set(null);
    this.send(input)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: saved => {
          // The list opens on the year where the new record counts.
          this.taxYear.choose(Number(this.dateOf(saved).slice(0, 4)));
          // Without the close button, which ABP leaves without a name.
          this.toaster.success(this.savedText, undefined, { closable: false });
          void this.router.navigateByUrl(this.listUrl);
        },
        error: (response: HttpErrorResponse) => {
          this.saving.set(false);
          this.rejection.set(response.error?.error ?? {});
        },
      });
  }
}
