import { mapEnumToOptions } from '@abp/ng.core';

export enum RecordSource {
  Manual = 0,
}

export const recordSourceOptions = mapEnumToOptions(RecordSource);
