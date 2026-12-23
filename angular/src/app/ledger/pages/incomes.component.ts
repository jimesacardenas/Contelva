import { LocalizationPipe } from '@abp/ng.core';
import { ToasterService } from '@abp/ng.theme.shared';
import { Component, DestroyRef, ElementRef, TemplateRef, computed, inject, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { NgbModal, NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
import { Subject, catchError, of, switchMap } from 'rxjs';
import { IncomeDto, IncomeService } from '../../proxy/ledger';
import { ProfileService } from '../../proxy/profiles';
import { QUIET } from '../../shared/api-rejection';
import { TaxYearSelectComponent } from '../../shared/tax-year-select.component';
import { TaxYearService } from '../../shared/tax-year.service';
import { IncomeListComponent } from '../components/income-list.component';

const PAGE_SIZE = 10;

@Component({
  selector: 'app-incomes',
  templateUrl: './incomes.component.html',
  imports: [RouterLink, LocalizationPipe, TaxYearSelectComponent, IncomeListComponent],
})
export class IncomesComponent {
  private readonly incomes = inject(IncomeService);
  private readonly profiles = inject(ProfileService);
  private readonly taxYear = inject(TaxYearService);
  // Not the confirmation of ABP, which does not take the focus: it cannot be used with a keyboard.
  private readonly modal = inject(NgbModal);
  private readonly toaster = inject(ToasterService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly heading = viewChild.required<ElementRef<HTMLElement>>('heading');
  private readonly voidDialog = viewChild.required<TemplateRef<unknown>>('voidDialog');
  private readonly pageToLoad = new Subject<void>();
  private dialog?: NgbModalRef;

  protected readonly years = signal<number[]>([]);
  protected readonly year = signal(0);
  /** The first page is 0. */
  protected readonly page = signal(0);
  protected readonly items = signal<IncomeDto[]>([]);
  protected readonly total = signal(0);
  protected readonly pages = computed(() => Math.ceil(this.total() / PAGE_SIZE));
  protected readonly status = signal<'loading' | 'failed' | 'ready'>('loading');
  protected readonly voiding = signal(false);
  /** The number of the income that the dialog asks about. */
  protected readonly pendingNumber = signal('');

  constructor() {
    this.pageToLoad
      .pipe(
        switchMap(() =>
          this.incomes
            .getList({ year: this.year(), skipCount: this.page() * PAGE_SIZE, maxResultCount: PAGE_SIZE }, QUIET)
            .pipe(catchError(() => of(null))),
        ),
        takeUntilDestroyed(),
      )
      .subscribe(result => {
        if (!result) {
          // The pager, which may have the focus, is about to disappear.
          this.focusHeadingIfReady();
          this.status.set('failed');
          return;
        }
        this.items.set(result.items ?? []);
        this.total.set(result.totalCount ?? 0);
        this.status.set('ready');
      });

    this.loadYears();

    // Otherwise the dialog stays open after leaving the screen, and accepting it does nothing.
    this.destroyRef.onDestroy(() => this.dialog?.dismiss());
  }

  protected changeYear(year: number): void {
    this.taxYear.choose(year);
    this.year.set(year);
    this.page.set(0);
    this.load();
  }

  /** The list and the pager stay on the screen meanwhile, so that the focus is not lost. */
  protected goTo(page: number): void {
    if (page >= 0 && page < this.pages()) {
      this.page.set(page);
      this.pageToLoad.next();
    }
  }

  protected retry(): void {
    // The button is about to disappear.
    this.heading().nativeElement.focus();
    if (this.years().length) {
      this.load();
    } else {
      this.loadYears();
    }
  }

  protected confirmVoid(income: IncomeDto): void {
    this.pendingNumber.set(income.number!);
    this.dialog = this.modal.open(this.voidDialog(), { ariaLabelledBy: 'void-title', ariaDescribedBy: 'void-message' });
    this.dialog.result.then(
        () => this.void(income),
        // Dismissed: nothing changes.
        () => undefined,
      );
  }

  private void(income: IncomeDto): void {
    this.voiding.set(true);
    this.incomes
      .void(income.id!)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.voiding.set(false);
          // Without the close button, which ABP leaves without a name.
          this.toaster.success('::Incomes:Voided:Done', undefined, { closable: false });
          // The button that had the focus is about to disappear.
          this.heading().nativeElement.focus();
          this.load();
        },
        // ABP already shows what went wrong. The income may no longer be as the list shows it.
        error: () => {
          this.voiding.set(false);
          this.heading().nativeElement.focus();
          this.load();
        },
      });
  }

  private loadYears(): void {
    this.status.set('loading');
    this.profiles
      .getYears(QUIET)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: years => {
          this.years.set(years);
          this.year.set(this.taxYear.pick(years));
          this.load();
        },
        error: () => this.status.set('failed'),
      });
  }

  private focusHeadingIfReady(): void {
    if (this.status() === 'ready') {
      this.heading().nativeElement.focus();
    }
  }

  private load(): void {
    this.status.set('loading');
    this.pageToLoad.next();
  }
}
