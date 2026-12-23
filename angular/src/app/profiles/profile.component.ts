import { LocalizationPipe, Rest } from '@abp/ng.core';
import { NgTemplateOutlet } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, ElementRef, Injector, afterNextRender, effect, inject, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable, Subject, catchError, forkJoin, of, switchMap, throwError } from 'rxjs';
import { ProfileDto, ProfileService, SaveProfileDto } from '../proxy/profiles';
import { ActivityType } from '../proxy/profiles/activity-type.enum';
import { UnsupportedCase, unsupportedCaseOptions } from '../proxy/profiles/unsupported-case.enum';
import { Model130Status } from '../proxy/taxes/engine/model130-status.enum';
import { TaxYearService } from './tax-year.service';

// The messages are shown in the form, instead of in the dialog that ABP opens.
const QUIET: Partial<Rest.Config> = { skipHandleError: true };

const amount = (min: number | null = 0) =>
  new FormControl<number | null>(null, min === null ? Validators.required : [Validators.required, Validators.min(min)]);

const caseKey = (name: string) => `::UnsupportedCase:${name}`;

@Component({
  selector: 'app-profile',
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.scss'],
  imports: [NgTemplateOutlet, ReactiveFormsModule, LocalizationPipe],
})
export class ProfileComponent {
  private readonly service = inject(ProfileService);
  private readonly taxYear = inject(TaxYearService);
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly blockedPanel = viewChild<ElementRef<HTMLElement>>('blockedPanel');
  private readonly destroyRef = inject(DestroyRef);
  private readonly injector = inject(Injector);
  private readonly yearToLoad = new Subject<number>();

  protected readonly ActivityType = ActivityType;
  protected readonly Model130Status = Model130Status;
  protected readonly cases = unsupportedCaseOptions.map(x => ({ value: x.value as UnsupportedCase, key: caseKey(x.key) }));

  protected readonly years = signal<number[]>([]);
  protected readonly year = signal(0);
  protected readonly status = signal<'loading' | 'failed' | 'ready'>('loading');
  protected readonly saving = signal(false);
  protected readonly profile = signal<ProfileDto | null>(null);
  protected readonly justSaved = signal(false);
  protected readonly error = signal<string | null>(null);
  /** The causes of an unsupported case. While there are any, no figure is shown. */
  protected readonly causes = signal<string[]>([]);
  protected readonly declared = signal<ReadonlySet<UnsupportedCase>>(new Set());

  protected readonly form = new FormGroup({
    activityType: new FormControl<ActivityType>(ActivityType.Professional, { nonNullable: true }),
    activityStartDate: new FormControl<string | null>(null, Validators.required),
    previousYearNetIncome: amount(null),
    previousYearWithheldPct: new FormControl<number | null>(null, [
      Validators.required,
      Validators.min(0),
      Validators.max(100),
    ]),
    openingVatCredit: amount(),
    referenceTurnover: amount(),
    referenceTaxBalance: amount(null),
    referenceInstalments: amount(),
  });

  constructor() {
    this.form.valueChanges.pipe(takeUntilDestroyed()).subscribe(() => this.justSaved.set(false));

    const { activityType, previousYearWithheldPct } = this.form.controls;
    activityType.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(type =>
        type === ActivityType.Professional ? previousYearWithheldPct.enable() : previousYearWithheldPct.disable(),
      );

    this.yearToLoad
      .pipe(
        switchMap(year =>
          forkJoin({
            profile: this.find(year),
            // Contelva only holds profiles of years with rules.
            previous: this.years().includes(year - 1) ? this.find(year - 1) : of(null),
          }).pipe(catchError(() => of(null))),
        ),
        takeUntilDestroyed(),
      )
      .subscribe(result => (result ? this.show(result.profile, !!result.previous) : this.status.set('failed')));

    this.loadYears();

    // The button that had the focus is gone, so it moves to the explanation.
    effect(() => this.blockedPanel()?.nativeElement.focus());
  }

  protected changeYear(year: number): void {
    this.taxYear.choose(year);
    this.load(year);
  }

  protected retry(): void {
    if (this.years().length) {
      this.load(this.year());
    } else {
      this.loadYears();
    }
  }

  protected toggle(value: UnsupportedCase): void {
    const declared = new Set(this.declared());
    if (!declared.delete(value)) {
      declared.add(value);
    }
    this.declared.set(declared);
    this.justSaved.set(false);
  }

  protected review(): void {
    this.causes.set([]);
    // The turnover limit is the only cause without a box to untick.
    this.focusOn(this.declared().size ? '.form-check-input:checked' : '#referenceTurnover');
  }

  protected describedBy(name: keyof typeof this.form.controls): string {
    return this.invalid(name) ? `${name}-error ${name}-help` : `${name}-help`;
  }

  protected control(name: keyof typeof this.form.controls): FormControl {
    return this.form.controls[name] as FormControl;
  }

  protected invalid(name: keyof typeof this.form.controls): boolean {
    const control = this.form.controls[name];
    return control.invalid && control.touched;
  }

  protected save(): void {
    this.error.set(null);
    this.justSaved.set(false);

    // Nothing to send: an unsupported profile is not saved, and its figures are not needed.
    if (this.declared().size) {
      this.causes.set(this.cases.filter(x => this.declared().has(x.value)).map(x => x.key));
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.focusOn('.form-control.ng-invalid');
      return;
    }

    this.saving.set(true);
    // Disabled controls are left out of the value, and the API expects them as null.
    const input: SaveProfileDto = {
      unsupportedCases: [],
      previousYearWithheldPct: null,
      openingVatCredit: null,
      ...(this.form.value as Omit<SaveProfileDto, 'unsupportedCases'>),
    };
    this.service.update(this.year(), input, QUIET).subscribe({
      next: profile => {
        this.saving.set(false);
        this.profile.set(profile);
        this.justSaved.set(true);
      },
      error: (response: HttpErrorResponse) => {
        this.saving.set(false);
        const error = response.error?.error;
        if (error?.code === 'Contelva:UnsupportedCase') {
          this.causes.set(String(error.data.CaseNames).split(',').map(caseKey));
        } else {
          this.showRejection(error);
        }
      },
    });
  }

  /** Each message goes to its field; what belongs to none is shown above the button. */
  private showRejection(error?: { message?: string; validationErrors?: { message: string; members: string[] }[] }): void {
    const others: string[] = [];
    let marked = false;
    for (const { message, members } of error?.validationErrors ?? []) {
      const found = Object.entries(this.form.controls).find(
        ([name, control]) => control.enabled && members?.some(x => x.toLowerCase() === name.toLowerCase()),
      );
      if (found) {
        // It lasts until the value changes.
        found[1].setErrors({ server: message });
        found[1].markAsTouched();
        marked = true;
      } else {
        others.push(message);
      }
    }

    if (marked) {
      this.focusOn('.form-control.is-invalid');
    }
    this.error.set(others.join(' ') || (marked ? null : error?.message || '::Profile:SaveFailed'));
  }

  /** Once the screen shows the change. */
  private focusOn(selector: string): void {
    afterNextRender(() => this.host.nativeElement.querySelector<HTMLElement>(selector)?.focus(), {
      injector: this.injector,
    });
  }

  private loadYears(): void {
    this.status.set('loading');
    this.service
      .getYears(QUIET)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: years => {
          this.years.set(years);
          this.load(this.taxYear.pick(years));
        },
        error: () => this.status.set('failed'),
      });
  }

  private load(year: number): void {
    this.year.set(year);
    this.status.set('loading');
    this.yearToLoad.next(year);
  }

  /** The profile of a year, or null when there is none yet. */
  private find(year: number): Observable<ProfileDto | null> {
    return this.service.get(year, QUIET).pipe(
      catchError((response: HttpErrorResponse) =>
        response.status === 404 ? of(null) : throwError(() => response),
      ),
    );
  }

  private show(profile: ProfileDto | null, previousYearIsHere: boolean): void {
    this.form.reset({ ...profile });
    const { openingVatCredit } = this.form.controls;
    if (previousYearIsHere) {
      openingVatCredit.disable();
    } else {
      openingVatCredit.enable();
    }

    this.profile.set(profile);
    this.declared.set(new Set());
    this.causes.set([]);
    this.error.set(null);
    this.justSaved.set(false);
    this.status.set('ready');
  }
}
