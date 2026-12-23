import { PagedResultDto } from '@abp/ng.core';
import { ToasterService } from '@abp/ng.theme.shared';
import { DestroyRef, Directive, ElementRef, OnInit, TemplateRef, computed, inject, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NgbModal, NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
import { Observable, Subject, catchError, of, switchMap } from 'rxjs';
import { ProfileService } from '../../proxy/profiles';
import { QUIET } from '../../shared/api-rejection';
import { TaxYearService } from '../../shared/tax-year.service';

const PAGE_SIZE = 10;

/** What a request for a page of the list carries. */
export interface PageRequest {
  year: number;
  skipCount: number;
  maxResultCount: number;
}

/**
 * What the screens of incomes and expenses share: the list of a year, page by page, and voiding one of its records.
 * The template needs a `#heading`, which can take the focus, and a `#voidDialog`.
 */
@Directive()
export abstract class RecordsPage<T extends { id?: string }> implements OnInit {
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
  protected readonly items = signal<T[]>([]);
  protected readonly total = signal(0);
  protected readonly pages = computed(() => Math.ceil(this.total() / PAGE_SIZE));
  protected readonly status = signal<'loading' | 'failed' | 'ready'>('loading');
  protected readonly voiding = signal(false);
  /** The record that the dialog asks about. */
  protected readonly pending = signal<T | null>(null);

  /** The text shown once a record has been voided. */
  protected abstract readonly voidedText: string;
  protected abstract getPage(request: PageRequest): Observable<PagedResultDto<T>>;
  protected abstract voidRecord(id: string): Observable<T>;

  constructor() {
    this.pageToLoad
      .pipe(
        switchMap(() =>
          this.getPage({
            year: this.year(),
            skipCount: this.page() * PAGE_SIZE,
            maxResultCount: PAGE_SIZE,
          }).pipe(catchError(() => of(null))),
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

    // Otherwise the dialog stays open after leaving the screen, and accepting it does nothing.
    this.destroyRef.onDestroy(() => this.dialog?.dismiss());
  }

  /** Not in the constructor, which runs before the fields of the screen that extends this one exist. */
  ngOnInit(): void {
    this.loadYears();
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

  protected confirmVoid(record: T): void {
    this.pending.set(record);
    this.dialog = this.modal.open(this.voidDialog(), { ariaLabelledBy: 'void-title', ariaDescribedBy: 'void-message' });
    this.dialog.result.then(
      () => this.void(record),
      // Dismissed: nothing changes.
      () => undefined,
    );
  }

  private void(record: T): void {
    this.voiding.set(true);
    this.voidRecord(record.id!)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.voiding.set(false);
          // Without the close button, which ABP leaves without a name.
          this.toaster.success(this.voidedText, undefined, { closable: false });
          // The button that had the focus is about to disappear.
          this.heading().nativeElement.focus();
          this.load();
        },
        // ABP already shows what went wrong. The record may no longer be as the list shows it.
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
