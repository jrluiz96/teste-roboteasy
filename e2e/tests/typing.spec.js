import { test, expect } from '@playwright/test'
import { registerAndLogin, openConversationWith, messageField } from './helpers.js'

test.describe('Indicador de digitação', () => {
  test('aparece quando o outro usuário digita e some após alguns segundos parado', async ({
    browser,
  }) => {
    const typerContext = await browser.newContext()
    const typerPage = await typerContext.newPage()
    const typer = await registerAndLogin(typerPage, 'Digitador')

    const watcherContext = await browser.newContext()
    const watcherPage = await watcherContext.newPage()
    const watcher = await registerAndLogin(watcherPage, 'Observador Digitação')

    await openConversationWith(typerPage, watcher.login)
    await openConversationWith(watcherPage, typer.login)

    await messageField(typerPage).pressSequentially('oi', { delay: 50 })

    await expect(watcherPage.getByTestId('typing-indicator')).toBeVisible()
    await expect(watcherPage.getByTestId('typing-indicator')).toContainText(typer.name)

    await expect(watcherPage.getByTestId('typing-indicator')).toBeHidden({ timeout: 6000 })

    await typerContext.close()
    await watcherContext.close()
  })
})
