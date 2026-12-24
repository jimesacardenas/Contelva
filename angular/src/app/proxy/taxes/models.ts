import type { Model130Exemption } from './model130-exemption.enum';

export interface EstimateDto {
  year?: number;
  quarter?: number;
  model?: number;
  model303?: Model303EstimateDto | null;
  model130?: Model130EstimateDto | null;
  incomes?: EstimateIncomeDto[];
  expenses?: EstimateExpenseDto[];
}

export interface EstimateExpenseDto {
  id?: string;
  supplier?: string;
  concept?: string;
  date?: string;
  base?: number;
  vatAmount?: number;
  deductibleVat?: number;
  incomeTaxExpense?: number;
}

export interface EstimateIncomeDto {
  id?: string;
  number?: string;
  customer?: string;
  accrualDate?: string;
  base?: number;
  vatAmount?: number;
  withholdingAmount?: number;
}

export interface Model130BoxesDto {
  box03?: number;
  box04?: number;
  box05?: number;
  box06?: number;
  box07?: number;
  box13?: number;
  box14?: number;
  box15?: number;
  box19?: number;
}

export interface Model130EstimateDto {
  required?: boolean;
  reason?: Model130Exemption | null;
  payment?: number;
  boxes?: Model130BoxesDto | null;
}

export interface Model303EstimateDto {
  vatCharged?: number;
  vatDeductible?: number;
  creditApplied?: number;
  result?: number;
  toSetAside?: number;
}
