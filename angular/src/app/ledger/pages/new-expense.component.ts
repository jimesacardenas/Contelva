import { LocalizationPipe } from '@abp/ng.core';
import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CreateExpenseDto, ExpenseDto, ExpenseService } from '../../proxy/ledger';
import { QUIET } from '../../shared/api-rejection';
import { ExpenseFormComponent } from '../components/expense-form.component';
import { NewRecordPage } from './new-record-page';

@Component({
  selector: 'app-new-expense',
  imports: [RouterLink, LocalizationPipe, ExpenseFormComponent],
  template: `
    <h1 class="h3">{{ '::Expenses:New' | abpLocalization }}</h1>
    <p><a routerLink="..">{{ '::Expenses:Back' | abpLocalization }}</a></p>
    <app-expense-form [saving]="saving()" [rejection]="rejection()" (save)="create($event)" />
  `,
  styles: ':host { display: block; max-width: 40rem; }',
})
export class NewExpenseComponent extends NewRecordPage<CreateExpenseDto, ExpenseDto> {
  private readonly expenses = inject(ExpenseService);

  protected readonly savedText = '::Expenses:Saved';
  protected readonly listUrl = '/expenses';

  protected send(input: CreateExpenseDto) {
    return this.expenses.create(input, QUIET);
  }

  protected dateOf(expense: ExpenseDto) {
    return expense.date!;
  }
}
