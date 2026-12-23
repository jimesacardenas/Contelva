import { LocalizationPipe } from '@abp/ng.core';
import { Component, input, output } from '@angular/core';

/** The selector of the tax year, the same in every screen that has one. */
@Component({
  selector: 'app-tax-year-select',
  imports: [LocalizationPipe],
  template: `
    <div class="mb-3">
      <label class="form-label" for="year">{{ '::Profile:Year' | abpLocalization }}</label>
      <select id="year" class="form-select" [disabled]="disabled()" (change)="yearChange.emit(+$any($event.target).value)">
        @for (option of years(); track option) {
          <option [value]="option" [selected]="option === year()">{{ option }}</option>
        }
      </select>
    </div>
  `,
})
export class TaxYearSelectComponent {
  readonly years = input.required<number[]>();
  readonly year = input.required<number>();
  readonly disabled = input(false);
  readonly yearChange = output<number>();
}
