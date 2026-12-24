import { LocalizationPipe } from '@abp/ng.core';
import { Component, input, output } from '@angular/core';

/** The content of the modal that asks before voiding a record. The modal is labelled by its two ids. */
@Component({
  selector: 'app-void-dialog',
  imports: [LocalizationPipe],
  template: `
    <div class="modal-header">
      <h2 id="void-title" class="modal-title h5">{{ title() | abpLocalization }}</h2>
    </div>
    <div class="modal-body">
      <p id="void-message" class="mb-0 text-break">{{ message() }}</p>
    </div>
    <div class="modal-footer">
      <button type="button" class="btn btn-outline-primary" ngbAutofocus (click)="cancelled.emit()">
        {{ 'AbpUi::Cancel' | abpLocalization }}
      </button>
      <button type="button" class="btn btn-danger" (click)="accepted.emit()">{{ title() | abpLocalization }}</button>
    </div>
  `,
  // The parts are laid out by the modal itself.
  styles: ':host { display: contents; }',
})
export class VoidDialogComponent {
  /** Also the text of the button that accepts. */
  readonly title = input.required<string>();
  /** Already translated. */
  readonly message = input.required<string>();
  readonly cancelled = output<void>();
  readonly accepted = output<void>();
}
