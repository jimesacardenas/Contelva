import { expect, test } from '@playwright/test';
import { SIGNED_IN } from './sign-in';
import { expectUsable } from './usable';

test.use({ storageState: SIGNED_IN });

test('registers an expense with the keyboard, sees why another is rejected, and voids it', async ({ page, isMobile }) => {
  // The database is kept between runs. On the same day the list goes by supplier, so a number that goes down
  // puts the newest one first.
  const supplier = `${9_999_999_999_999 - Date.now()} E2E`;
  const concept = 'Material de oficina';
  await page.goto('/expenses');
  await page.getByLabel('Ejercicio').selectOption('2026');
  await expectUsable(page, 'list');

  await page.getByRole('link', { name: 'Nuevo gasto' }).press('Enter');
  await expect(page.getByText('No registres bienes de inversión')).toBeVisible();
  await expect(page.getByLabel('% deducible en IVA')).toHaveValue('100');
  await expect(page.getByLabel('% deducible en IRPF')).toHaveValue('100');
  await page.getByLabel('Proveedor').fill(supplier);
  await page.getByLabel('Fecha').fill('2025-12-31');
  await page.getByLabel('Concepto').fill(concept);
  await page.getByLabel('Base').fill('100');
  await page.getByLabel('Cuota de IVA').fill('21');
  await page.getByLabel('% deducible en IVA').fill('50');
  await page.getByLabel('% deducible en IRPF').fill('0');
  await page.getByLabel('Base').press('Enter');

  await expect(page.getByRole('alert').filter({ hasText: 'Contelva no tiene reglas fiscales para 2025' })).toBeVisible();
  await expectUsable(page, 'rejected');

  await page.getByLabel('Fecha').fill('2026-12-31');
  await page.getByLabel('Base').press('Enter');

  await expect(page).toHaveURL('/expenses');
  // Cards on a phone, and a table on a desktop.
  const expense = page.getByRole(isMobile ? 'listitem' : 'row').filter({ hasText: supplier });
  await expect(expense).toContainText(concept);
  await expect(expense).toContainText(/21,00\s€/);
  await expect(expense).toContainText('50 %');
  await expect(expense).toContainText('En vigor');
  await expectUsable(page, 'registered');
  // While the notice fades out, axe sees too little contrast in it.
  await expect(page.locator('.abp-toast')).toHaveCount(0);

  await expense.getByRole('button', { name: `Anular el gasto de ${supplier}: ${concept}` }).press('Enter');
  // The focus goes into the dialog, on the option that changes nothing, and comes back when it is closed.
  const dialog = page.getByRole('dialog', { name: 'Anular gasto' });
  await expect(dialog).toContainText(`${supplier} (${concept})`);
  await expect(dialog.getByRole('button', { name: 'Cancelar' })).toBeFocused();
  await expectUsable(page, 'void-dialog');
  await page.keyboard.press('Escape');
  await expect(dialog).toBeHidden();
  await expect(expense.getByRole('button')).toBeFocused();

  await expense.getByRole('button').press('Enter');
  await dialog.getByRole('button', { name: 'Anular gasto' }).press('Enter');

  await expect(expense).toContainText('Anulado');
  await expect(expense.getByRole('button')).toHaveCount(0);
  await expectUsable(page, 'voided');
});
