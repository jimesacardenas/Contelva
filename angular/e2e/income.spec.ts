import { expect, test } from '@playwright/test';
import { signIn } from './sign-in';
import { expectUsable } from './usable';

test.use({ viewport: { width: 360, height: 740 } });

test('registers an income with the keyboard, sees why another is rejected, and voids it', async ({ page }) => {
  // The database is kept between runs, so each one uses its own number. The last day of the year sorts first.
  const number = `E2E-${Date.now()}`;
  await signIn(page);
  await page.goto('/incomes');
  await page.getByLabel('Ejercicio').selectOption('2026');
  await expectUsable(page);

  await page.getByRole('link', { name: 'Nuevo ingreso' }).press('Enter');
  await page.getByLabel('Número').fill(number);
  await page.getByLabel('Cliente').fill('Cliente de prueba');
  await page.getByLabel('Fecha de expedición').fill('2026-12-31');
  await page.getByLabel('Base').fill('1000');
  await page.getByLabel('Tipo de IVA').selectOption({ label: 'Sin IVA' });
  await page.getByLabel('Retención').selectOption({ label: '15 %' });
  await page.getByLabel('Base').press('Enter');

  await expect(page.getByRole('alert').filter({ hasText: 'Contelva no admite ingresos sin IVA' })).toBeVisible();
  await expectUsable(page);

  await page.getByLabel('Tipo de IVA').selectOption({ label: '21 %' });
  await page.getByLabel('Base').press('Enter');

  await expect(page).toHaveURL('/incomes');
  const card = page.getByRole('listitem').filter({ hasText: number });
  await expect(card).toContainText(/210,00\s€/);
  await expect(card).toContainText('En vigor');
  await expectUsable(page);

  await card.getByRole('button', { name: `Anular el ingreso ${number}` }).press('Enter');
  // The focus goes into the dialog, on the option that changes nothing, and comes back when it is closed.
  const dialog = page.getByRole('dialog', { name: 'Anular ingreso' });
  await expect(dialog).toContainText(number);
  await expect(dialog.getByRole('button', { name: 'Cancelar' })).toBeFocused();
  await expectUsable(page);
  await page.keyboard.press('Escape');
  await expect(dialog).toBeHidden();
  await expect(card.getByRole('button')).toBeFocused();

  await card.getByRole('button').press('Enter');
  await dialog.getByRole('button', { name: 'Anular ingreso' }).press('Enter');

  await expect(card).toContainText('Anulado');
  await expect(card.getByRole('button')).toHaveCount(0);
  await expectUsable(page);
});
