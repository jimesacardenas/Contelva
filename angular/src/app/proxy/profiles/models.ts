import type { ActivityType } from './activity-type.enum';
import type { Model130Status } from '../taxes/engine/model130-status.enum';
import type { UnsupportedCase } from './unsupported-case.enum';

export interface ProfileDto {
  year?: number;
  activityType?: ActivityType;
  activityStartDate?: string;
  previousYearNetIncome?: number;
  previousYearWithheldPct?: number | null;
  openingVatCredit?: number | null;
  referenceTurnover?: number;
  referenceTaxBalance?: number;
  referenceInstalments?: number;
  model130?: Model130Status;
}

export interface SaveProfileDto {
  unsupportedCases?: UnsupportedCase[];
  activityType: ActivityType | null;
  activityStartDate: string | null;
  previousYearNetIncome: number | null;
  previousYearWithheldPct?: number | null;
  openingVatCredit?: number | null;
  referenceTurnover: number | null;
  referenceTaxBalance: number | null;
  referenceInstalments: number | null;
}
