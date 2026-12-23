import type { ProfileDto, SaveProfileDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable, inject } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class ProfileService {
  private restService = inject(RestService);
  apiName = 'Default';
  

  get = (year: number, config?: Partial<Rest.Config>) =>
    this.restService.request<any, ProfileDto>({
      method: 'GET',
      headers: { Accept: 'application/json' },
      url: `/api/app/profiles/${year}`,
    },
    { apiName: this.apiName,...config });
  

  getYears = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, number[]>({
      method: 'GET',
      headers: { Accept: 'application/json' },
      url: '/api/app/profiles/years',
    },
    { apiName: this.apiName,...config });
  

  update = (year: number, input: SaveProfileDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, ProfileDto>({
      method: 'PUT',
      headers: { Accept: 'application/json' },
      url: `/api/app/profiles/${year}`,
      body: input,
    },
    { apiName: this.apiName,...config });
}