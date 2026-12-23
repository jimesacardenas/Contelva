import { expect, test } from '@playwright/test';
import { expectSignInPage, PROTECTED_PAGE, SIGNED_IN, signIn } from './sign-in';
import { expectUsable } from './usable';

test('asks to sign in when there is no session', async ({ page }) => {
  await page.goto(PROTECTED_PAGE);

  await expectSignInPage(page);
});

test('signs in, and out again', async ({ page, isMobile }) => {
  await signIn(page);
  // Any user: the ones that other runs registered may push "admin" to another page.
  await expect(page.getByRole('cell', { name: '@' }).first()).toBeVisible();

  // With the keyboard. On a phone, the name of the user is one level further down.
  const userName = page.getByRole('button', { name: 'admin', exact: true });
  const userMenu = isMobile ? page.getByRole('button', { name: 'Menú de usuario' }) : userName;
  await userMenu.press('Enter');
  if (isMobile) {
    await userName.press('Enter');
  }
  const signOut = page.getByText('Cerrar sesión');
  await expect(signOut).toBeVisible();
  await expectUsable(page, 'user-menu', isMobile ? '.lpx-mobile-navbar-container' : '.lpx-topbar');
  await signOut.press('Enter');
  await expect(page.getByRole('button', { name: 'Entrar' })).toBeVisible();

  await page.goto(PROTECTED_PAGE);
  await expectSignInPage(page);
});

test.describe('with a session', () => {
  test.use({ storageState: SIGNED_IN });

  test('opens the main menu with the keyboard', async ({ page, isMobile }) => {
    await page.goto('/profile');
    if (isMobile) {
      await page.getByRole('button', { name: 'Menú principal' }).press('Enter');
    }

    const group = page.getByRole('button', { name: 'Administración' });
    await expect(group).toHaveAttribute('aria-expanded', 'false');
    await group.press('Enter');
    await expect(group).toHaveAttribute('aria-expanded', 'true');
    await expect(page.getByRole('button', { name: 'Gestión de identidades' })).toBeVisible();
    await expectUsable(page, 'main-menu');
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

    await page.goto(PROTECTED_PAGE);

    await expect(page.getByText('[403]')).toBeVisible();
  });
});
