import { LocalizationPipe } from '@abp/ng.core';
import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CreateIncomeDto, IncomeDto, IncomeService } from '../../proxy/ledger';
import { QUIET } from '../../shared/api-rejection';
import { IncomeFormComponent } from '../components/income-form.component';
import { NewRecordPage } from './new-record-page';

@Component({
  selector: 'app-new-income',
  imports: [RouterLink, LocalizationPipe, IncomeFormComponent],
  template: `
    <h1 class="h3">{{ '::Incomes:New' | abpLocalization }}</h1>
    <p><a routerLink="..">{{ '::Incomes:Back' | abpLocalization }}</a></p>
    <app-income-form [saving]="saving()" [rejection]="rejection()" (save)="create($event)" />
  `,
  styles: ':host { display: block; max-width: 40rem; }',
})
export class NewIncomeComponent extends NewRecordPage<CreateIncomeDto, IncomeDto> {
  private readonly incomes = inject(IncomeService);

  protected readonly savedText = '::Incomes:Saved';
  protected readonly listUrl = '/incomes';

  protected send(input: CreateIncomeDto) {
    return this.incomes.create(input, QUIET);
  }

  protected dateOf(income: IncomeDto) {
    return income.accrualDate!;
  }
}
