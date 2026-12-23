import AxeBuilder from '@axe-core/playwright';
import { expect, Page, test } from '@playwright/test';

/**
 * No sideways scroll, nothing under the fixed notice, and no serious or critical accessibility errors (RNF-04).
 * Pass `within` to check only an open menu, on a page that may belong to ABP.
 * Leaves a screenshot in test-results, to look at before accepting a screen.
 */
export async function expectUsable(page: Page, name: string, within?: string) {
  // Something that is still fading in has neither its final look nor its final contrast.
  await page.evaluate(() =>
    Promise.allSettled(
      document
        .getAnimations()
        .filter(x => x.effect?.getComputedTiming().endTime !== Infinity)
        .map(x => x.finished),
    ),
  );

  // A full-page screenshot resizes the window for a moment, and that can close an open menu.
  await page.screenshot({ path: test.info().outputPath(`${name}.png`), fullPage: !within });

  // With isMobile the layout viewport grows with wide content, so compare with the configured width.
  const width = page.viewportSize()!.width;
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBeLessThanOrEqual(width);

  if (!within) {
    await expectNothingCovered(page);
  }

  const axe = new AxeBuilder({ page });
  const { violations } = await (within ? axe.include(within) : axe).analyze();
  expect(violations.filter(x => x.impact === 'serious' || x.impact === 'critical')).toEqual([]);
}

/** Nothing stays under the fixed notice at the end of the page. */
async function expectNothingCovered(page: Page) {
  const covered = await page.evaluate(() => {
    // Bootstrap scrolls smoothly, which would still be moving when the positions are read.
    scrollTo({ top: document.body.scrollHeight, behavior: 'instant' });
    const notice = document.querySelector('.lpx-footbar-container')?.getBoundingClientRect();
    const content = document.querySelector('router-outlet ~ *')?.getBoundingClientRect();
    return notice && content ? content.bottom - notice.top : 0;
  });
  expect(covered).toBeLessThanOrEqual(0);
}
