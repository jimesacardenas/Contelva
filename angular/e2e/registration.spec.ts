import { expect, test } from '@playwright/test';
import { openRegistration, register } from './registration';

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
