import { test, expect } from '@playwright/test'
import { registerAndLogin, registerUser, uniqueLogin, field } from './helpers.js'

test.describe('Autenticação', () => {
  test('cadastro seguido de login leva à tela de conversas', async ({ page }) => {
    const user = await registerAndLogin(page, 'Usuário E2E')

    await expect(page).toHaveURL(/\/chat$/)
    await expect(page.getByTestId('current-user-name')).toHaveText(user.name)
  })

  test('login com senha errada mostra erro e não navega', async ({ page }) => {
    const login = uniqueLogin()
    await registerUser(page, { name: 'Usuário Senha Errada', login })
    await expect(page.getByTestId('register-success')).toBeVisible()
    await page.waitForURL('**/login')

    await field(page, 'login-input').fill(login)
    await field(page, 'password-input').fill('senha-errada')
    await page.getByTestId('login-submit').click()

    await expect(page.getByTestId('login-error')).toBeVisible()
    await expect(page).toHaveURL(/\/login$/)
  })

  test('cadastro com campos vazios mostra erro de validação', async ({ page }) => {
    await page.goto('/register')
    await page.getByTestId('register-submit').click()

    await expect(page.getByTestId('register-error')).toBeVisible()
    await expect(page).toHaveURL(/\/register$/)
  })

  test('logout volta para a tela de login', async ({ page }) => {
    await registerAndLogin(page, 'Usuário Logout')

    await page.getByTestId('logout-button').click()

    await expect(page).toHaveURL(/\/login$/)
  })
})

test.describe('Guarda de rotas', () => {
  test('acessar /chat sem estar autenticado redireciona para o login', async ({ page }) => {
    await page.goto('/chat')
    await expect(page).toHaveURL(/\/login$/)
  })
})
