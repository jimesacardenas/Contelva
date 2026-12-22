import { LocalizationPipe } from '@abp/ng.core';
import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'abp-footer',
  template: `
    <div class="lpx-footbar-container end-0">
      <div class="lpx-footbar">{{ '::DemoNotice' | abpLocalization }}</div>
    </div>
  `,
  imports: [LocalizationPipe],
  changeDetection: ChangeDetectionStrategy.Eager,
})
export class FooterComponent {}
