import { LocalizationPipe } from '@abp/ng.core';
import { CurrencyPipe, DatePipe, NgTemplateOutlet } from '@angular/common';
import { Component, input } from '@angular/core';
import { NgxDatatableModule } from '@swimlane/ngx-datatable';

export interface RecordColumn {
  prop: string;
  name: string;
  type: 'text' | 'date' | 'amount';
}

/**
 * The records behind an estimate, as a table on a wide screen and as cards on a phone. The first column is the title
 * of each card.
 */
@Component({
  selector: 'app-estimate-records',
  templateUrl: './estimate-records.component.html',
  // The headers wrap instead of being cut.
  styles: `::ng-deep app-estimate-records .datatable-header-cell-label { white-space: normal; }`,
  imports: [NgxDatatableModule, CurrencyPipe, DatePipe, NgTemplateOutlet, LocalizationPipe],
})
export class EstimateRecordsComponent {
  readonly title = input.required<string>();
  readonly empty = input.required<string>();
  readonly columns = input.required<RecordColumn[]>();
  readonly records = input.required<{ id?: string }[]>();
}
