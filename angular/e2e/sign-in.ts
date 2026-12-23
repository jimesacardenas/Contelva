import { expect, Page } from '@playwright/test';

export const API = 'http://localhost:5080';
export const PROTECTED_PAGE = '/identity/users';
/** The saved session of "admin". Git ignores this folder. */
export const SIGNED_IN = 'test-results/signed-in.json';

export async function signIn(page: Page) {
  await page.goto(PROTECTED_PAGE);
  // Never type the password into another application that uses the same port.
  await expectSignInPage(page);
  await page.locator('[name="LoginInput.UserNameOrEmailAddress"]').fill('admin');
  const password = page.locator('[name="LoginInput.Password"]');
  await password.fill(process.env['ADMIN_PASSWORD']!);
  await password.press('Enter');
  await expect(page).toHaveURL(PROTECTED_PAGE);
}

export async function expectSignInPage(page: Page) {
  await expect(page).toHaveURL(url => url.origin === API && url.pathname === '/Account/Login');
}
