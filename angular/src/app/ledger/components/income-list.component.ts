import { LocalizationPipe } from '@abp/ng.core';
import { CurrencyPipe, DatePipe, NgTemplateOutlet } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { IncomeDto } from '../../proxy/ledger';

/** The incomes as a table on a wide screen and as cards on a phone. */
@Component({
  selector: 'app-income-list',
  templateUrl: './income-list.component.html',
  // The headers wrap instead of being cut.
  styles: '::ng-deep app-income-list .datatable-header-cell-label { white-space: normal; }',
  imports: [NgxDatatableModule, CurrencyPipe, DatePipe, NgTemplateOutlet, LocalizationPipe],
})
export class IncomeListComponent {
  readonly incomes = input.required<IncomeDto[]>();
  readonly disabled = input(false);
  readonly voidRequested = output<IncomeDto>();
}
