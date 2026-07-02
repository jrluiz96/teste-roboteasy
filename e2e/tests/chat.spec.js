import { test, expect } from '@playwright/test'
import { registerAndLogin, openConversationWith, sendMessage } from './helpers.js'

test.describe('Chat em tempo real', () => {
  test('usuário recém-cadastrado aparece ao vivo para quem já está na tela, sem refresh', async ({
    browser,
  }) => {
    const viewerContext = await browser.newContext()
    const viewerPage = await viewerContext.newPage()
    await registerAndLogin(viewerPage, 'Observador')
    await expect(viewerPage.getByTestId('user-list')).toBeVisible()

    const newcomerContext = await browser.newContext()
    const newcomerPage = await newcomerContext.newPage()
    const newcomer = await registerAndLogin(newcomerPage, 'Recém-chegado')

    await expect(
      viewerPage.locator(`[data-testid="user-list-item"][data-login="${newcomer.login}"]`),
    ).toBeVisible()

    await viewerContext.close()
    await newcomerContext.close()
  })

  test('mensagem enviada chega em tempo real para o destinatário', async ({ browser }) => {
    const senderContext = await browser.newContext()
    const senderPage = await senderContext.newPage()
    const sender = await registerAndLogin(senderPage, 'Remetente')

    const recipientContext = await browser.newContext()
    const recipientPage = await recipientContext.newPage()
    const recipient = await registerAndLogin(recipientPage, 'Destinatário')

    await openConversationWith(senderPage, recipient.login)
    await openConversationWith(recipientPage, sender.login)

    const uniqueText = `Olá, tudo bem? ${Date.now()}`
    await sendMessage(senderPage, uniqueText)

    await expect(senderPage.getByTestId('message-bubble').filter({ hasText: uniqueText })).toBeVisible()
    await expect(
      recipientPage.getByTestId('message-bubble').filter({ hasText: uniqueText }),
    ).toBeVisible()

    await senderContext.close()
    await recipientContext.close()
  })

  test('nome do usuário fica em negrito quando há mensagem não lida', async ({ browser }) => {
    const senderContext = await browser.newContext()
    const senderPage = await senderContext.newPage()
    const sender = await registerAndLogin(senderPage, 'Remetente Unread')

    const recipientContext = await browser.newContext()
    const recipientPage = await recipientContext.newPage()
    const recipient = await registerAndLogin(recipientPage, 'Destinatário Unread')

    await openConversationWith(senderPage, recipient.login)
    await sendMessage(senderPage, `Mensagem não lida ${Date.now()}`)

    const recipientItem = recipientPage.locator(
      `[data-testid="user-list-item"][data-login="${sender.login}"] .font-weight-bold`,
    )
    await expect(recipientItem).toBeVisible()

    await senderContext.close()
    await recipientContext.close()
  })
})
