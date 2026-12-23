import { mapEnumToOptions } from '@abp/ng.core';

export enum UnsupportedCase {
  Modules = 0,
  SimplifiedDirectEstimation = 1,
  AnnualVat = 2,
  EquivalenceSurcharge = 3,
  Reagp = 4,
  ExemptActivityOrProrata = 5,
  VatCashAccounting = 6,
  IncomeTaxCashBasis = 7,
  IntraCommunityOperations = 8,
  ForeignClients = 9,
  Exports = 10,
  CanaryIslands = 11,
  Ceuta = 12,
  Melilla = 13,
  ForalTerritory = 14,
  Company = 15,
  Employees = 16,
  TurnoverLimit = 17,
  HomeDeduction = 18,
  QuarterlyFractionOptions = 19,
}

export const unsupportedCaseOptions = mapEnumToOptions(UnsupportedCase);
