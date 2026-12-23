import { mapEnumToOptions } from '@abp/ng.core';

export enum Model130Status {
  Required = 0,
  ExemptByWithholdings = 1,
  ExemptByRefund = 2,
  DependsOnEachQuarter = 3,
}

export const model130StatusOptions = mapEnumToOptions(Model130Status);
