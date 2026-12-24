import { LocalizationPipe } from '@abp/ng.core';
import { Component, input, output } from '@angular/core';

/** Moves through the pages of a list. Nothing is shown when there is only one. */
@Component({
  selector: 'app-record-pager',
  imports: [LocalizationPipe],
  template: `
    @if (pages() > 1) {
      <nav class="d-flex justify-content-between align-items-center" [attr.aria-label]="label() | abpLocalization">
        <!-- Not disabled: a disabled button loses the focus. -->
        <button type="button" class="btn btn-outline-primary" [class.disabled]="page() === 0" [attr.aria-disabled]="page() === 0" (click)="pageChange.emit(page() - 1)">
          {{ previousText() | abpLocalization }}
        </button>
        <span>{{ pageText() | abpLocalization: '' + (page() + 1) : '' + pages() }}</span>
        <button type="button" class="btn btn-outline-primary" [class.disabled]="page() + 1 >= pages()" [attr.aria-disabled]="page() + 1 >= pages()" (click)="pageChange.emit(page() + 1)">
          {{ nextText() | abpLocalization }}
        </button>
      </nav>
    }
  `,
  styles: ':host { display: block; }',
})
export class RecordPagerComponent {
  /** The first page is 0. */
  readonly page = input.required<number>();
  readonly pages = input.required<number>();
  readonly label = input.required<string>();
  readonly previousText = input.required<string>();
  /** Takes the number of the page and how many there are. */
  readonly pageText = input.required<string>();
  readonly nextText = input.required<string>();
  /** May be out of range: the screen ignores it then. */
  readonly pageChange = output<number>();
}
