import { mapEnumToOptions } from '@abp/ng.core';

export enum Model130Exemption {
  ByWithholdings = 0,
  ByRefund = 1,
  ActivityNotStarted = 2,
}

export const model130ExemptionOptions = mapEnumToOptions(Model130Exemption);
