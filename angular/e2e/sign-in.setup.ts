import { mkdirSync, writeFileSync } from 'node:fs';
import { test as setup } from '@playwright/test';
import { signIn, SIGNED_IN } from './sign-in';

// The API allows 10 account forms per minute, so the tests that only need a session share this one.
setup('signs in once for the tests that need a session', async ({ page }) => {
  await signIn(page);
  // Only the cookies: a refresh token works once, and using it again makes the API end the session.
  const { cookies } = await page.context().storageState();
  mkdirSync('test-results', { recursive: true });
  writeFileSync(SIGNED_IN, JSON.stringify({ cookies, origins: [] }));
});
