import { expect, test } from '@playwright/test';
import { SIGNED_IN } from './sign-in';
import { expectUsable } from './usable';

test.use({ storageState: SIGNED_IN });

test('registers an income with the keyboard, sees why another is rejected, and voids it', async ({ page, isMobile }) => {
  // The database is kept between runs, so each one uses its own number. The last day of the year sorts first.
  const number = `E2E-${Date.now()}`;
  await page.goto('/incomes');
  await page.getByLabel('Ejercicio').selectOption('2026');
  await expectUsable(page, 'list');

  await page.getByRole('link', { name: 'Nuevo ingreso' }).press('Enter');
  await page.getByLabel('Número').fill(number);
  await page.getByLabel('Cliente').fill('Cliente de prueba');
  await page.getByLabel('Fecha de expedición').fill('2026-12-31');
  await page.getByLabel('Base').fill('1000');
  await page.getByLabel('Tipo de IVA').selectOption({ label: 'Sin IVA' });
  await page.getByLabel('Retención').selectOption({ label: '15 %' });
  await page.getByLabel('Base').press('Enter');

  await expect(page.getByRole('alert').filter({ hasText: 'Contelva no admite ingresos sin IVA' })).toBeVisible();
  await expectUsable(page, 'rejected');

  await page.getByLabel('Tipo de IVA').selectOption({ label: '21 %' });
  await page.getByLabel('Base').press('Enter');

  await expect(page).toHaveURL('/incomes');
  // Cards on a phone, and a table on a desktop.
  const income = page.getByRole(isMobile ? 'listitem' : 'row').filter({ hasText: number });
  await expect(income).toContainText(/210,00\s€/);
  await expect(income).toContainText('En vigor');
  await expectUsable(page, 'registered');
  // While the notice fades out, axe sees too little contrast in it.
  await expect(page.locator('.abp-toast')).toHaveCount(0);

  await income.getByRole('button', { name: `Anular el ingreso ${number}` }).press('Enter');
  // The focus goes into the dialog, on the option that changes nothing, and comes back when it is closed.
  const dialog = page.getByRole('dialog', { name: 'Anular ingreso' });
  await expect(dialog).toContainText(number);
  await expect(dialog.getByRole('button', { name: 'Cancelar' })).toBeFocused();
  await expectUsable(page, 'void-dialog');
  await page.keyboard.press('Escape');
  await expect(dialog).toBeHidden();
  await expect(income.getByRole('button')).toBeFocused();

  await income.getByRole('button').press('Enter');
  await dialog.getByRole('button', { name: 'Anular ingreso' }).press('Enter');

  await expect(income).toContainText('Anulado');
  await expect(income.getByRole('button')).toHaveCount(0);
  await expectUsable(page, 'voided');
});
