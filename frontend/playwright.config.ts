import { defineConfig } from '@playwright/test';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const apiPort = 5300;
const webPort = 4300;
const serverConnection = process.env['CHATTER_TEST_SQL'];

if (!serverConnection) {
  throw new Error('Set CHATTER_TEST_SQL to a SQL Server connection string (the same one the backend tests use).');
}

const database = `chatter_e2e_${Date.now()}`;
const apiLog = join(__dirname, 'e2e', '.api.log');
process.env['E2E_API_LOG'] = apiLog;

export default defineConfig({
  testDir: 'e2e',
  testMatch: '*.e2e.ts',
  timeout: 60_000,
  workers: 1,
  reporter: [['list']],
  use: {
    baseURL: `http://localhost:${webPort}`,
    channel: process.env['CI'] ? undefined : 'chrome',
    trace: 'retain-on-failure',
  },
  webServer: [
    {
      command: `dotnet run --project ../backend/src/Chatter.Api --no-launch-profile --urls http://localhost:${apiPort} > "${apiLog}" 2>&1`,
      url: `http://localhost:${apiPort}/api/health`,
      timeout: 180_000,
      reuseExistingServer: false,
      env: {
        ASPNETCORE_ENVIRONMENT: 'Development',
        ConnectionStrings__Chatter: `${serverConnection};Database=${database}`,
        DataProtection__KeysPath: join(tmpdir(), `chatter-e2e-keys-${database}`),
        Providers__UseMocks: 'true',
        App__PublicUrl: `http://localhost:${webPort}`,
        App__AdminEmail: 'e2e-admin@example.com',
      },
    },
    {
      command: `npx ng serve --port ${webPort} --proxy-config e2e/proxy.e2e.conf.json`,
      url: `http://localhost:${webPort}`,
      timeout: 180_000,
      reuseExistingServer: false,
    },
  ],
});
