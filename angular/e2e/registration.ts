import { Browser, expect, Page } from '@playwright/test';
import { API, expectSignInPage } from './sign-in';

/** A new visitor, without a session, who goes from the web to the registration page. */
export async function openRegistration(browser: Browser): Promise<Page> {
  const page = await (await browser.newContext()).newPage();
  await page.goto('/identity/users');
  await expectSignInPage(page);
  await page.getByRole('link', { name: 'Registrarse' }).click();
  await expect(page).toHaveURL(url => url.origin === API && url.pathname === '/Account/Register');
  return page;
}

export async function register(page: Page, userName: string, email: string) {
  await page.locator('[name="Input.UserName"]').fill(userName);
  await page.locator('[name="Input.EmailAddress"]').fill(email);
  const password = page.locator('[name="Input.Password"]');
  await password.fill('Test-only-1');
  await password.press('Enter');
}
