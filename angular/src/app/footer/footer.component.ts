import { LocalizationPipe } from '@abp/ng.core';
import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'abp-footer',
  template: `
    <div class="lpx-footbar-container end-0">
      <div class="lpx-footbar">{{ '::DemoNotice' | abpLocalization }}</div>
    </div>
  `,
  // On a phone, LeptonX lifts it above a bar that the free theme does not have, and it covers the buttons.
  styles: '.lpx-footbar-container { bottom: 0 !important; }',
  imports: [LocalizationPipe],
  changeDetection: ChangeDetectionStrategy.Eager,
})
export class FooterComponent {}
