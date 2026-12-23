import { LocalizationPipe } from '@abp/ng.core';
import { Component, ElementRef, Injector, afterNextRender, effect, inject, input, output, signal, untracked } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CreateIncomeDto } from '../../proxy/ledger';
import { ApiError, markRejected } from '../../shared/api-rejection';

const required = <T>() => new FormControl<T | null>(null, Validators.required);

/** The data of an income (RF-03). It only collects them: the API calculates and decides. */
@Component({
  selector: 'app-income-form',
  templateUrl: './income-form.component.html',
  imports: [ReactiveFormsModule, LocalizationPipe],
})
export class IncomeFormComponent {
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly injector = inject(Injector);

  readonly saving = input(false);
  /** Why the API did not accept the last attempt. */
  readonly rejection = input<ApiError | null>(null);
  readonly save = output<CreateIncomeDto>();

  /** 0 is offered so that the API can explain why it is not supported. */
  protected readonly vatRates = [21, 10, 4, 0];
  protected readonly withholdingRates = [0, 7, 15, 19];

  protected readonly error = signal<string | null>(null);

  protected readonly form = new FormGroup({
    number: new FormControl<string | null>(null, [Validators.required, Validators.maxLength(50)]),
    customer: new FormControl<string | null>(null, [Validators.required, Validators.maxLength(200)]),
    issueDate: required<string>(),
    operationDate: new FormControl<string | null>(null),
    base: new FormControl<number | null>(null, [Validators.required, Validators.min(0.01)]),
    vatRate: required<number>(),
    withholdingRate: required<number>(),
  });

  constructor() {
    effect(() => {
      const rejection = this.rejection();
      untracked(() => this.showRejection(rejection));
    });
  }

  protected invalid(name: keyof typeof this.form.controls): boolean {
    const control = this.form.controls[name];
    return control.invalid && control.touched;
  }

  protected message(name: keyof typeof this.form.controls): string {
    return this.form.controls[name].errors?.['server'] ?? '::Incomes:FieldInvalid';
  }

  protected submit(): void {
    this.error.set(null);

    // A half typed date has no value, and it must not be saved as if there were no date.
    const operationDate = this.host.nativeElement.querySelector<HTMLInputElement>('#operationDate')!;
    const { controls } = this.form;
    controls.operationDate.setErrors(operationDate.validity?.badInput ? { date: true } : null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.focusFirstInvalid();
      return;
    }

    const value = this.form.getRawValue();
    this.save.emit({ ...value, operationDate: value.operationDate || null } as CreateIncomeDto);
  }

  private showRejection(rejection: ApiError | null): void {
    if (!rejection) {
      return;
    }
    const { marked, others } = markRejected(this.form, rejection);
    this.error.set(others || (marked ? null : rejection.message || '::Incomes:SaveFailed'));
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
