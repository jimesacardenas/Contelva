import { Browser, expect, Page, test } from '@playwright/test';

const API = 'http://localhost:5080';

// The attempt limit is not tested here: using it up would block the sign-in of the other tests for a minute.
test('registers from the web, and does not say that an email is taken', async ({ browser }) => {
  const id = Date.now();
  const email = `e2e${id}@example.com`;

  const visitor = await openRegistration(browser);
  await register(visitor, `e2e${id}`, email);
  await expect(visitor).toHaveURL(url => url.origin === 'http://localhost:4200');

  const another = await openRegistration(browser);
  await register(another, `other${id}`, email);
  const alert = another.getByRole('alert');
  await expect(alert).toContainText('No se puede usar ese nombre de usuario o ese email.');
  await expect(alert).not.toContainText(email);
});

/** A new visitor, without a session, who goes from the web to the registration page. */
async function openRegistration(browser: Browser): Promise<Page> {
  const page = await (await browser.newContext()).newPage();
  await page.goto('/identity/users');
  await expect(page).toHaveURL(url => url.origin === API && url.pathname === '/Account/Login');
  await page.getByRole('link', { name: 'Registrarse' }).click();
  await expect(page).toHaveURL(url => url.origin === API && url.pathname === '/Account/Register');
  return page;
}

async function register(page: Page, userName: string, email: string) {
  await page.locator('[name="Input.UserName"]').fill(userName);
  await page.locator('[name="Input.EmailAddress"]').fill(email);
  const password = page.locator('[name="Input.Password"]');
  await password.fill('Test-only-1');
  await password.press('Enter');
}
