import { expect, Page, test } from '@playwright/test';
import { openRegistration, register } from './registration';
import { expectUsable } from './usable';

test('shows the detail of the models 303 and 130, and why the 130 is not required', async ({ browser, isMobile }) => {
  // Everything that a new user has to fill in first.
  test.setTimeout(120_000);
  // A user of its own: the amounts depend on every record and on the profile, and "admin" keeps those of other tests.
  const id = Date.now();
  const page = await openRegistration(browser);
  await register(page, `estimate${id}`, `estimate${id}@example.com`);
  await expect(page).toHaveURL(url => url.origin === 'http://localhost:4200');

  await page.goto('/estimates/2027/1/130');
  await expect(page.getByRole('alert')).toContainText('Aún no hay perfil fiscal de 2027');
  await expectUsable(page, 'without-profile');
  await page.getByRole('link', { name: 'Rellenar el perfil fiscal' }).press('Enter');

  await expect(page.getByLabel('Ejercicio')).toHaveValue('2027');
  await page.getByLabel('Fecha de inicio de la actividad').fill('2020-03-15');
  await page.getByLabel('Rendimiento neto').fill('18000');
  await page.getByLabel('Porcentaje de ingresos con retención').fill('50');
  await page.getByLabel('Saldo de IVA a compensar').fill('0');
  await page.getByRole('spinbutton', { name: 'Cifra de negocios' }).fill('42000');
  await page.getByLabel('Cuota diferencial del IRPF').fill('500');
  await page.getByLabel('Pagos fraccionados').fill('1600');
  await page.getByLabel('Pagos fraccionados').press('Enter');
  await expect(page.getByText('Perfil guardado.')).toBeVisible();

  // CP-01: its withholding of 300 is the 15 % of one of two incomes.
  await addIncome(page, 'F-1', '2000', '15 %');
  await addIncome(page, 'F-2', '3000', '0 %');
  await page.goto('/expenses/new');
  await page.getByLabel('Proveedor').fill('Proveedor de prueba');
  await page.getByLabel('Fecha').fill('2027-03-01');
  await page.getByLabel('Concepto').fill('Material de oficina');
  await page.getByLabel('Base').fill('1000');
  await page.getByLabel('Cuota de IVA').fill('210');
  await page.getByLabel('Base').press('Enter');
  await expect(page).toHaveURL('/expenses');

  // Cards on a phone, and a table on a desktop.
  const record = (text: string) => page.getByRole(isMobile ? 'listitem' : 'row').filter({ hasText: text });

  await page.goto('/estimates/2027/1/303');
  const ticket = page.locator('app-estimate-ticket');
  await expect(ticket).toContainText(/Resultado\s*840,00\s€/);
  await expect(ticket).toContainText(/A apartar\s*840,00\s€/);
  await expect(record('F-1')).toContainText(/420,00\s€/);
  await expect(record('F-2')).toContainText(/630,00\s€/);
  await expect(record('Proveedor de prueba')).toContainText(/210,00\s€/);
  await expect(page.getByRole('region', { name: 'Lo que no incluye' })).toContainText('Inversión del sujeto pasivo');
  await expectUsable(page, 'model-303');

  await page.goto('/estimates/2027/1/130');
  await expect(ticket).toContainText(/Casilla 04\s*Porcentaje de la casilla 03, si es positiva\s*760,00\s€/);
  await expect(ticket).toContainText(/A apartar\s*460,00\s€/);
  await expect(record('F-1')).toContainText(/300,00\s€/);
  await expect(page.getByRole('region', { name: 'Lo que no incluye' })).toContainText('Estimación directa simplificada');
  await expectUsable(page, 'model-130');

  await page.goto('/estimates/2025/1/303');
  await expect(page.getByRole('alert')).toContainText('Contelva no tiene reglas fiscales para 2025');
  await expectUsable(page, 'without-rules');

  await page.goto('/profile');
  await page.getByLabel('Ejercicio').selectOption('2027');
  await page.getByLabel('Porcentaje de ingresos con retención').fill('75');
  await page.getByLabel('Pagos fraccionados').press('Enter');
  await expect(page.getByText('Perfil guardado.')).toBeVisible();
  await page.goto('/estimates/2027/1/130');
  await expect(ticket).toContainText('No obligado: al menos el 70 % de tus ingresos tiene retención.');
  await expect(ticket).toContainText('El IRPF se pagará en la declaración anual.');
  await expect(page.getByText('€')).toHaveCount(0);
  await expectUsable(page, 'not-required');
});

async function addIncome(page: Page, number: string, base: string, withholding: string) {
  await page.goto('/incomes/new');
  await page.getByLabel('Número').fill(number);
  await page.getByLabel('Cliente').fill('Cliente de prueba');
  await page.getByLabel('Fecha de expedición').fill('2027-02-01');
  await page.getByLabel('Base').fill(base);
  await page.getByLabel('Tipo de IVA').selectOption({ label: '21 %' });
  await page.getByLabel('Retención').selectOption({ label: withholding });
  await page.getByLabel('Base').press('Enter');
  await expect(page).toHaveURL('/incomes');
}
