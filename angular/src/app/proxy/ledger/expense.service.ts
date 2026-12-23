import type { CreateExpenseDto, ExpenseDto, GetExpensesDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedResultDto } from '@abp/ng.core';
import { Injectable, inject } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class ExpenseService {
  private restService = inject(RestService);
  apiName = 'Default';
  

  create = (input: CreateExpenseDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, ExpenseDto>({
      method: 'POST',
      headers: { Accept: 'application/json' },
      url: '/api/app/expenses',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: GetExpensesDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<ExpenseDto>>({
      method: 'GET',
      headers: { Accept: 'application/json' },
      url: '/api/app/expenses',
      params: { year: input.year, quarter: input.quarter, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  void = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, ExpenseDto>({
      method: 'POST',
      headers: { Accept: 'application/json' },
      url: `/api/app/expenses/${id}/void`,
    },
    { apiName: this.apiName,...config });
}