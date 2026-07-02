import { expect } from '@playwright/test'

export const DEFAULT_PASSWORD = '1234'

export function uniqueLogin(prefix = 'e2e') {
  return `${prefix}${Date.now()}${Math.floor(Math.random() * 10000)}`
}

export function field(page, testId) {
  return page.getByTestId(testId).locator('input')
}

export async function registerUser(page, { name, login, password = DEFAULT_PASSWORD }) {
  await page.goto('/register')
  await field(page, 'name-input').fill(name)
  await field(page, 'login-input').fill(login)
  await field(page, 'password-input').fill(password)
  await page.getByTestId('register-submit').click()
}

export async function loginUser(page, login, password = DEFAULT_PASSWORD) {
  await page.goto('/login')
  await field(page, 'login-input').fill(login)
  await field(page, 'password-input').fill(password)
  await page.getByTestId('login-submit').click()
  await page.waitForURL('**/chat')
}

export async function registerAndLogin(page, name) {
  const login = uniqueLogin()
  await registerUser(page, { name, login })
  await expect(page.getByTestId('register-success')).toBeVisible()
  await page.waitForURL('**/login', { timeout: 5000 })
  await loginUser(page, login)
  return { name, login, password: DEFAULT_PASSWORD }
}

export async function openConversationWith(page, otherUserLogin) {
  await page.locator(`[data-testid="user-list-item"][data-login="${otherUserLogin}"]`).click()
  await page.waitForURL('**/chat/**')
}

export function messageField(page) {
  return field(page, 'message-input')
}

export async function sendMessage(page, text) {
  await messageField(page).fill(text)
  await page.getByTestId('send-button').click()
}
