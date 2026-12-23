import type { EntityDto, PagedResultRequestDto } from '@abp/ng.core';
import type { RecordSource } from './record-source.enum';

export interface CreateIncomeDto {
  number: string | null;
  customer: string | null;
  issueDate: string | null;
  operationDate?: string | null;
  base: number | null;
  vatRate: number | null;
  withholdingRate: number | null;
}

export interface GetIncomesDto extends PagedResultRequestDto {
  year: number | null;
  quarter?: number | null;
}

export interface IncomeDto extends EntityDto<string> {
  number?: string;
  customer?: string;
  issueDate?: string;
  operationDate?: string | null;
  accrualDate?: string;
  base?: number;
  vatRate?: number;
  vatAmount?: number;
  withholdingRate?: number;
  withholdingAmount?: number;
  source?: RecordSource;
  voidedAt?: string | null;
}
