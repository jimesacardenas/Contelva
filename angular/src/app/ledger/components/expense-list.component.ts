import { LocalizationPipe } from '@abp/ng.core';
import { CurrencyPipe, DatePipe, DecimalPipe, NgTemplateOutlet } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';
import { ExpenseDto } from '../../proxy/ledger';

/** The expenses as a table on a wide screen and as cards on a phone. */
@Component({
  selector: 'app-expense-list',
  templateUrl: './expense-list.component.html',
  // Nine columns fit with less padding. The headers wrap instead of being cut.
  styles: `
    ::ng-deep app-expense-list .datatable-header-cell-label { white-space: normal; }
    ::ng-deep app-expense-list :is(.datatable-header-cell, .datatable-body-cell) { padding-inline: 0.5rem !important; }
  `,
  imports: [NgxDatatableModule, CurrencyPipe, DatePipe, DecimalPipe, NgTemplateOutlet, LocalizationPipe],
})
export class ExpenseListComponent {
  readonly expenses = input.required<ExpenseDto[]>();
  readonly disabled = input(false);
  readonly voidRequested = output<ExpenseDto>();
}
