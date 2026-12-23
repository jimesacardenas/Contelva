import { Rest } from '@abp/ng.core';
import { FormGroup } from '@angular/forms';

/** The messages are shown in the form, instead of in the dialog that ABP opens. */
export const QUIET: Partial<Rest.Config> = { skipHandleError: true };

/** The `error` of the body of a failed request to the API. */
export interface ApiError {
  code?: string;
  message?: string;
  data?: Record<string, unknown>;
  validationErrors?: { message: string; members: string[] }[];
}

/** Marks the fields that the API rejects. What belongs to none of them is returned, to be shown apart. */
export function markRejected(form: FormGroup, error?: ApiError): { marked: boolean; others: string } {
  const others: string[] = [];
  let marked = false;
  for (const { message, members } of error?.validationErrors ?? []) {
    const found = Object.entries(form.controls).find(
      ([name, control]) => control.enabled && members?.some(x => x.toLowerCase() === name.toLowerCase()),
    );
    if (found) {
      // It lasts until the value changes.
      found[1].setErrors({ server: message });
      found[1].markAsTouched();
      marked = true;
    } else {
      others.push(message);
    }
  }
  return { marked, others: others.join(' ') };
}
