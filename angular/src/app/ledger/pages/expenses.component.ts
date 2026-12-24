import { LocalizationPipe } from '@abp/ng.core';
import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ExpenseDto, ExpenseService } from '../../proxy/ledger';
import { QUIET } from '../../shared/api-rejection';
import { TaxYearSelectComponent } from '../../shared/tax-year-select.component';
import { ExpenseListComponent } from '../components/expense-list.component';
import { RecordPagerComponent } from '../components/record-pager.component';
import { VoidDialogComponent } from '../components/void-dialog.component';
import { PageRequest, RecordsPage } from './records-page';

@Component({
  selector: 'app-expenses',
  templateUrl: './expenses.component.html',
  imports: [
    RouterLink,
    LocalizationPipe,
    TaxYearSelectComponent,
    ExpenseListComponent,
    RecordPagerComponent,
    VoidDialogComponent,
  ],
})
export class ExpensesComponent extends RecordsPage<ExpenseDto> {
  private readonly expenses = inject(ExpenseService);

  protected readonly voidedText = '::Expenses:Voided:Done';

  protected getPage(request: PageRequest) {
    return this.expenses.getList(request, QUIET);
  }

  protected voidRecord(id: string) {
    return this.expenses.void(id);
  }
}
