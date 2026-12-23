import { LocalizationPipe } from '@abp/ng.core';
import { Component } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CreateExpenseDto } from '../../proxy/ledger';
import { RecordForm } from './record-form';

interface ExpenseControls {
  supplier: FormControl<string | null>;
  date: FormControl<string | null>;
  concept: FormControl<string | null>;
  base: FormControl<number | null>;
  vatAmount: FormControl<number | null>;
  vatDeductiblePct: FormControl<number | null>;
  incomeTaxDeductiblePct: FormControl<number | null>;
}

const text = () => new FormControl<string | null>(null, [Validators.required, Validators.maxLength(200)]);
const percentage = () => new FormControl<number | null>(100, [Validators.required, Validators.min(0), Validators.max(100)]);

/** The data of an expense (RF-04). It only collects them: the API calculates and decides. */
@Component({
  selector: 'app-expense-form',
  templateUrl: './expense-form.component.html',
  imports: [ReactiveFormsModule, LocalizationPipe],
})
export class ExpenseFormComponent extends RecordForm<CreateExpenseDto, ExpenseControls> {
  protected readonly invalidText = '::Expenses:FieldInvalid';
  protected readonly failedText = '::Expenses:SaveFailed';

  protected readonly form = new FormGroup<ExpenseControls>({
    supplier: text(),
    date: new FormControl<string | null>(null, Validators.required),
    concept: text(),
    base: new FormControl<number | null>(null, [Validators.required, Validators.min(0.01)]),
    vatAmount: new FormControl<number | null>(null, [Validators.required, Validators.min(0)]),
    vatDeductiblePct: percentage(),
    incomeTaxDeductiblePct: percentage(),
  });

  protected value(): CreateExpenseDto {
    return this.form.getRawValue();
  }
}
