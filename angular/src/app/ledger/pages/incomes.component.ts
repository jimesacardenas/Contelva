import { LocalizationPipe } from '@abp/ng.core';
import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { IncomeDto, IncomeService } from '../../proxy/ledger';
import { QUIET } from '../../shared/api-rejection';
import { TaxYearSelectComponent } from '../../shared/tax-year-select.component';
import { IncomeListComponent } from '../components/income-list.component';
import { RecordPagerComponent } from '../components/record-pager.component';
import { VoidDialogComponent } from '../components/void-dialog.component';
import { PageRequest, RecordsPage } from './records-page';

@Component({
  selector: 'app-incomes',
  templateUrl: './incomes.component.html',
  imports: [
    RouterLink,
    LocalizationPipe,
    TaxYearSelectComponent,
    IncomeListComponent,
    RecordPagerComponent,
    VoidDialogComponent,
  ],
})
export class IncomesComponent extends RecordsPage<IncomeDto> {
  private readonly incomes = inject(IncomeService);

  protected readonly voidedText = '::Incomes:Voided:Done';

  protected getPage(request: PageRequest) {
    return this.incomes.getList(request, QUIET);
  }

  protected voidRecord(id: string) {
    return this.incomes.void(id);
  }
}
