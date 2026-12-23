import AxeBuilder from '@axe-core/playwright';
import { expect, Page, test } from '@playwright/test';
import { signIn } from './sign-in';

test.use({ viewport: { width: 360, height: 740 } });

test('saves the tax profile with the keyboard, and blocks an unsupported case', async ({ page }) => {
  await signIn(page);
  await page.goto('/profile');
  await page.getByLabel('Ejercicio').selectOption('2027');

  await page.getByLabel('Fecha de inicio de la actividad').fill('2020-03-15');
  await page.getByLabel('Rendimiento neto').fill('18000.50');
  await page.getByLabel('Porcentaje de ingresos con retención').fill('75');
  // Only asked when the previous year has no profile.
  const vatCredit = page.getByLabel('Saldo de IVA a compensar');
  if (await vatCredit.isVisible()) {
    await vatCredit.fill('0');
  }
  await page.getByRole('spinbutton', { name: 'Cifra de negocios' }).fill('42000');
  await page.getByLabel('Cuota diferencial del IRPF').fill('-1500');
  const instalments = page.getByLabel('Pagos fraccionados');
  await instalments.fill('1600');
  await instalments.press('Enter');

  await expect(page.getByText('Perfil guardado.')).toBeVisible();
  await expect(page.getByRole('region', { name: 'Modelo 130' })).toContainText('No obligado');
  await expectUsable(page);

  await page.reload();
  await page.getByLabel('Ejercicio').selectOption('2027');
  await expect(page.getByLabel('Rendimiento neto')).toHaveValue('18000.5');

  await page.getByRole('checkbox', { name: 'módulos' }).press('Space');
  await page.getByRole('button', { name: 'Guardar' }).press('Enter');

  const blocked = page.getByRole('alert').filter({ hasText: 'Contelva aún no soporta tu caso' });
  await expect(blocked).toContainText('módulos');
  await expect(blocked).toBeFocused();
  await expect(page.getByRole('spinbutton')).toHaveCount(0);
  await expect(page.getByRole('region', { name: 'Modelo 130' })).toBeHidden();
  await expectUsable(page);
});

/** No sideways scroll at this width, and no critical accessibility errors (RNF-04). */
async function expectUsable(page: Page) {
  expect(await page.evaluate(() => document.documentElement.scrollWidth)).toBeLessThanOrEqual(360);
  const { violations } = await new AxeBuilder({ page }).analyze();
  expect(violations.filter(x => x.impact === 'critical')).toEqual([]);
}
