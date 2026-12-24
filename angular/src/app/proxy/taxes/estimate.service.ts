import type { EstimateDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable, inject } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class EstimateService {
  private restService = inject(RestService);
  apiName = 'Default';
  

  get = (year: number, quarter: number, model: number, config?: Partial<Rest.Config>) =>
    this.restService.request<any, EstimateDto>({
      method: 'GET',
      headers: { Accept: 'application/json' },
      url: `/api/app/estimates/${year}/${quarter}/${model}`,
    },
    { apiName: this.apiName,...config });
}