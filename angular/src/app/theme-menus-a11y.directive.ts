import { afterEveryRender, Directive, ElementRef, inject } from '@angular/core';

/** Menu entries that the browser does not handle: no button, and no link with a destination. */
const MOUSE_ONLY = ['.lpx-mobile-navbar-container', '.lpx-topbar', '.lpx-sidebar']
  .map(menu => `${menu} :is([role="button"], a):not(button, [href])`)
  .join(', ');

const ICON_NAMES = { 'bi-person': 'Menú de usuario', 'bi-list': 'Menú principal' };

/**
 * LeptonX Lite builds its menus with elements that only answer to the mouse, and the two buttons
 * of the phone header have no name. The theme has no option for it, so they are completed here.
 */
@Directive({
  host: {
    '(keydown.enter)': 'press($event)',
    '(keydown.space)': 'press($event)',
  },
})
export class ThemeMenusA11yDirective {
  private readonly host: HTMLElement = inject(ElementRef).nativeElement;

  constructor() {
    afterEveryRender(() => {
      this.host.querySelectorAll(MOUSE_ONLY).forEach(entry => {
        entry.setAttribute('tabindex', '0');
        if (entry.matches('.lpx-menu-item-link')) {
          // A group of the main menu: it opens its entries instead of a page.
          entry.setAttribute('role', 'button');
          entry.setAttribute('aria-expanded', `${entry.classList.contains('expanded')}`);
        }
      });

      for (const [icon, name] of Object.entries(ICON_NAMES)) {
        this.host
          .querySelector(`.lpx-mobile-navbar .user-menu lpx-icon:has(.${icon})`)
          ?.setAttribute('aria-label', name);
      }
    });
  }

  protected press(event: Event) {
    const target = event.target as HTMLElement;
    if (target.matches(MOUSE_ONLY)) {
      event.preventDefault();
      target.click();
    }
  }
}
