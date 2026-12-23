import { mapEnumToOptions } from '@abp/ng.core';

export enum ActivityType {
  Professional = 0,
  Business = 1,
}

export const activityTypeOptions = mapEnumToOptions(ActivityType);
