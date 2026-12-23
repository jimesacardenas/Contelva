import { LocalizationPipe } from '@abp/ng.core';
import { Component } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CreateIncomeDto } from '../../proxy/ledger';
import { RecordForm } from './record-form';

const required = <T>() => new FormControl<T | null>(null, Validators.required);

interface IncomeControls {
  number: FormControl<string | null>;
  customer: FormControl<string | null>;
  issueDate: FormControl<string | null>;
  operationDate: FormControl<string | null>;
  base: FormControl<number | null>;
  vatRate: FormControl<number | null>;
  withholdingRate: FormControl<number | null>;
}

/** The data of an income (RF-03). It only collects them: the API calculates and decides. */
@Component({
  selector: 'app-income-form',
  templateUrl: './income-form.component.html',
  imports: [ReactiveFormsModule, LocalizationPipe],
})
export class IncomeFormComponent extends RecordForm<CreateIncomeDto, IncomeControls> {
  protected readonly invalidText = '::Incomes:FieldInvalid';
  protected readonly failedText = '::Incomes:SaveFailed';

  /** 0 is offered so that the API can explain why it is not supported. */
  protected readonly vatRates = [21, 10, 4, 0];
  protected readonly withholdingRates = [0, 7, 15, 19];

  protected readonly form = new FormGroup<IncomeControls>({
    number: new FormControl<string | null>(null, [Validators.required, Validators.maxLength(50)]),
    customer: new FormControl<string | null>(null, [Validators.required, Validators.maxLength(200)]),
    issueDate: required<string>(),
    operationDate: new FormControl<string | null>(null),
    base: new FormControl<number | null>(null, [Validators.required, Validators.min(0.01)]),
    vatRate: required<number>(),
    withholdingRate: required<number>(),
  });

  protected override submit(): void {
    // A half typed date has no value, and it must not be saved as if there were no date.
    const operationDate = this.host.nativeElement.querySelector<HTMLInputElement>('#operationDate')!;
    this.form.controls.operationDate.setErrors(operationDate.validity?.badInput ? { date: true } : null);
    super.submit();
  }

  protected value(): CreateIncomeDto {
    const value = this.form.getRawValue();
    return { ...value, operationDate: value.operationDate || null };
  }
}
