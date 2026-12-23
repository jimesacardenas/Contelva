import type { CreateIncomeDto, GetIncomesDto, IncomeDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import type { PagedResultDto } from '@abp/ng.core';
import { Injectable, inject } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class IncomeService {
  private restService = inject(RestService);
  apiName = 'Default';
  

  create = (input: CreateIncomeDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, IncomeDto>({
      method: 'POST',
      headers: { Accept: 'application/json' },
      url: '/api/app/incomes',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  getList = (input: GetIncomesDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, PagedResultDto<IncomeDto>>({
      method: 'GET',
      headers: { Accept: 'application/json' },
      url: '/api/app/incomes',
      params: { year: input.year, quarter: input.quarter, skipCount: input.skipCount, maxResultCount: input.maxResultCount },
    },
    { apiName: this.apiName,...config });
  

  void = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, IncomeDto>({
      method: 'POST',
      headers: { Accept: 'application/json' },
      url: `/api/app/incomes/${id}/void`,
    },
    { apiName: this.apiName,...config });
}