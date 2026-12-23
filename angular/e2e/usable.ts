import AxeBuilder from '@axe-core/playwright';
import { expect, Page } from '@playwright/test';

/** No sideways scroll at 360 px, and no critical accessibility errors (RNF-04). */
export async function expectUsable(page: Page) {
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBeLessThanOrEqual(360);
  // Nothing stays under the fixed notice at the end of the page.
  const covered = await page.evaluate(() => {
    // Bootstrap scrolls smoothly, which would still be moving when the positions are read.
    scrollTo({ top: document.body.scrollHeight, behavior: 'instant' });
    const notice = document.querySelector('.lpx-footbar-container')?.getBoundingClientRect();
    const content = document.querySelector('router-outlet ~ *')?.getBoundingClientRect();
    return notice && content ? content.bottom - notice.top : 0;
  });
  expect(covered).toBeLessThanOrEqual(0);
  const { violations } = await new AxeBuilder({ page }).analyze();
  expect(violations.filter(x => x.impact === 'critical')).toEqual([]);
}
