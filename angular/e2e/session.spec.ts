import { expect, Page, test } from '@playwright/test';

const API = 'http://localhost:5080';
const PROTECTED_PAGE = '/identity/users';

test('asks to sign in when there is no session', async ({ page }) => {
  await page.goto(PROTECTED_PAGE);

  await expectSignInPage(page);
});

test('signs in, and out again', async ({ page }) => {
  await signIn(page);
  await expect(page.getByRole('cell', { name: 'admin', exact: true })).toBeVisible();

  const userMenu = page.getByRole('button', { name: 'admin', exact: true });
  await userMenu.click();
  await page.getByText('Cerrar sesión').click();
  await expect(userMenu).toBeHidden();

  await page.goto(PROTECTED_PAGE);
  await expectSignInPage(page);
});

test('shows a message when the API answers 403', async ({ page }) => {
  // Simulated: the web does not call the API for pages that it already knows are forbidden.
  await page.route('**/api/identity/users?*', route =>
    route.fulfill({
      status: 403,
      headers: {
        'access-control-allow-origin': new URL(page.url()).origin,
        'access-control-allow-credentials': 'true',
      },
    }),
  );

  await signIn(page);

  await expect(page.getByText('[403]')).toBeVisible();
});

async function signIn(page: Page) {
  await page.goto(PROTECTED_PAGE);
  // Never type the password into another application that uses the same port.
  await expectSignInPage(page);
  await page.locator('[name="LoginInput.UserNameOrEmailAddress"]').fill('admin');
  const password = page.locator('[name="LoginInput.Password"]');
  await password.fill(process.env['ADMIN_PASSWORD']!);
  await password.press('Enter');
  await expect(page).toHaveURL(PROTECTED_PAGE);
}

async function expectSignInPage(page: Page) {
  await expect(page).toHaveURL(url => url.origin === API && url.pathname === '/Account/Login');
}
