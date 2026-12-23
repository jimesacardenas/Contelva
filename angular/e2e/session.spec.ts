import { expect, test } from '@playwright/test';
import { expectSignInPage, PROTECTED_PAGE, signIn } from './sign-in';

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
