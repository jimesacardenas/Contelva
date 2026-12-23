import { existsSync } from 'node:fs';
import { defineConfig } from '@playwright/test';

// The tests sign in as "admin", with the password that Docker Compose reads from .env.
if (existsSync('../.env')) {
  process.loadEnvFile('../.env');
}

export default defineConfig({
  testDir: 'e2e',
  forbidOnly: !!process.env['CI'],
  // The first request to an API that has just started is slow.
  expect: { timeout: 15_000 },
  use: {
    baseURL: 'http://localhost:4200',
    // The installed Chrome, so that there is no browser to download.
    channel: 'chrome',
    locale: 'es-ES',
    // Docker publishes its ports on 127.0.0.1. Another project may be using the same port on ::1.
    launchOptions: { args: ['--host-resolver-rules=MAP localhost 127.0.0.1'] },
  },
});
