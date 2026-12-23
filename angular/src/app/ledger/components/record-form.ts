import { Directive, ElementRef, Injector, afterNextRender, effect, inject, input, output, signal, untracked } from '@angular/core';
import { AbstractControl, FormGroup } from '@angular/forms';
import { ApiError, markRejected } from '../../shared/api-rejection';

/** What the forms of incomes and expenses share: checking before saving, and showing what the API rejects. */
@Directive()
export abstract class RecordForm<T, C extends { [K in keyof C]: AbstractControl }> {
  protected readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly injector = inject(Injector);

  readonly saving = input(false);
  /** Why the API did not accept the last attempt. */
  readonly rejection = input<ApiError | null>(null);
  readonly save = output<T>();

  protected readonly error = signal<string | null>(null);

  protected abstract readonly form: FormGroup<C>;
  /** The text for a wrong value that the API has not explained. */
  protected abstract readonly invalidText: string;
  /** The text for a failure without a reason: the answer may have been lost after saving. */
  protected abstract readonly failedText: string;
  protected abstract value(): T;

  constructor() {
    effect(() => {
      const rejection = this.rejection();
      untracked(() => this.showRejection(rejection));
    });
  }

  protected invalid(name: keyof C): boolean {
    const control = this.control(name);
    return control.invalid && control.touched;
  }

  protected message(name: keyof C): string {
    return this.control(name).errors?.['server'] ?? this.invalidText;
  }

  protected submit(): void {
    this.error.set(null);
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.focusFirstInvalid();
      return;
    }
    this.save.emit(this.value());
  }

  private control(name: keyof C): AbstractControl {
    return this.form.get(name as string)!;
  }

  private showRejection(rejection: ApiError | null): void {
    if (!rejection) {
      return;
    }
    const { marked, others } = markRejected(this.form, rejection);
    this.error.set(others || (marked ? null : rejection.message || this.failedText));
    if (marked) {
      this.focusFirstInvalid();
    }
  }

  /** Once the screen shows the change. */
  private focusFirstInvalid(): void {
    afterNextRender(() => this.host.nativeElement.querySelector<HTMLElement>('.is-invalid')?.focus(), {
      injector: this.injector,
    });
  }
}
