import { readFileSync } from 'node:fs';
import { expect, test } from '@playwright/test';

const PASSWORD = 'e2e-test-password-1';
const ADMIN_EMAIL = 'e2e-admin@example.com';

test.describe.configure({ mode: 'serial' });

function findInvitationLink(): string {
  const log = readFileSync(process.env['E2E_API_LOG']!, 'utf8');
  const match = log.match(/http:\/\/localhost:\d+\/invite\/\S+/);

  if (!match) {
    throw new Error('The API did not log an invitation link for the first administrator.');
  }

  return match[0];
}

test('the invited administrator can join, chat, manage chats and see flow errors', async ({ page }) => {
  await test.step('accept the emailed invitation', async () => {
    await page.goto(findInvitationLink());
    await page.getByLabel('Password').fill(PASSWORD);
    await page.getByRole('button', { name: 'Create my account' }).click();
    await expect(page).toHaveURL(/\/chats$/);
    await expect(page.getByText('No chats yet')).toBeVisible();
  });

  await test.step('create a chat and send a message', async () => {
    await page.getByLabel('New chat').fill('E2E chat');
    await page.getByRole('button', { name: 'Create' }).click();
    await expect(page.getByRole('heading', { name: 'E2E chat' })).toBeVisible();

    await page.getByLabel('Your message').fill('hello e2e');
    await page.getByRole('button', { name: 'Send' }).click();
    await expect(page.getByRole('log').getByText('hello e2e')).toHaveCount(2);
  });

  await test.step('rename and delete the chat', async () => {
    await page.getByRole('link', { name: 'All chats' }).click();
    await page.getByRole('button', { name: 'Rename E2E chat' }).click();
    await page.getByLabel('New name for E2E chat').fill('Renamed chat');
    await page.getByRole('button', { name: 'Save' }).click();
    await expect(page.getByRole('link', { name: /Renamed chat/ })).toBeVisible();

    page.once('dialog', (dialog) => dialog.accept());
    await page.getByRole('button', { name: 'Delete Renamed chat' }).click();
    await expect(page.getByText('No chats yet')).toBeVisible();
  });

  await test.step('see why an unfinished flow cannot be saved', async () => {
    await page.getByLabel('New chat').fill('Flow chat');
    await page.getByRole('button', { name: 'Create' }).click();
    await page.getByRole('link', { name: 'Edit flow' }).click();
    await page.getByText('+ Ask the AI').click();
    await page.getByRole('button', { name: 'Save flow' }).click();
    await expect(page.getByRole('alert')).toContainText("can't be saved yet");
  });

  await test.step('sign out and sign back in', async () => {
    await page.goto('/chats');
    await page.getByRole('button', { name: 'Sign out' }).click();
    await expect(page).toHaveURL(/\/login/);

    await page.getByLabel('Email').fill(ADMIN_EMAIL);
    await page.getByLabel('Password').fill('not the password');
    await page.getByRole('button', { name: 'Sign in' }).click();
    await expect(page.getByRole('alert')).toContainText('wrong');

    await page.getByLabel('Password').fill(PASSWORD);
    await page.getByRole('button', { name: 'Sign in' }).click();
    await expect(page).toHaveURL(/\/chats$/);
  });
});
