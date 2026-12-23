import type { EntityDto, PagedResultRequestDto } from '@abp/ng.core';
import type { RecordSource } from './record-source.enum';

export interface CreateExpenseDto {
  supplier: string | null;
  date: string | null;
  concept: string | null;
  base: number | null;
  vatAmount: number | null;
  vatDeductiblePct?: number | null;
  incomeTaxDeductiblePct?: number | null;
}

export interface CreateIncomeDto {
  number: string | null;
  customer: string | null;
  issueDate: string | null;
  operationDate?: string | null;
  base: number | null;
  vatRate: number | null;
  withholdingRate: number | null;
}

export interface ExpenseDto extends EntityDto<string> {
  supplier?: string;
  date?: string;
  concept?: string;
  base?: number;
  vatAmount?: number;
  vatDeductiblePct?: number;
  incomeTaxDeductiblePct?: number;
  source?: RecordSource;
  voidedAt?: string | null;
}

export interface GetExpensesDto extends PagedResultRequestDto {
  year: number | null;
  quarter?: number | null;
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
