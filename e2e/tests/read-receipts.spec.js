import { test, expect } from '@playwright/test'
import { registerAndLogin, openConversationWith, sendMessage } from './helpers.js'

test.describe('Confirmação de leitura', () => {
  test('mensagem mostra check simples enquanto não lida e check duplo quando o destinatário abre a conversa, ao vivo', async ({
    browser,
  }) => {
    const senderContext = await browser.newContext()
    const senderPage = await senderContext.newPage()
    const sender = await registerAndLogin(senderPage, 'Remetente Leitura')

    const recipientContext = await browser.newContext()
    const recipientPage = await recipientContext.newPage()
    const recipient = await registerAndLogin(recipientPage, 'Destinatário Leitura')

    await openConversationWith(senderPage, recipient.login)

    const uniqueText = `Confirmação de leitura ${Date.now()}`
    await sendMessage(senderPage, uniqueText)

    const sentBubble = senderPage.getByTestId('message-bubble').filter({ hasText: uniqueText })
    await expect(sentBubble.locator('.mdi-check-all')).toBeHidden()
    await expect(sentBubble.locator('.mdi-check')).toBeVisible()

    await openConversationWith(recipientPage, sender.login)
    await expect(recipientPage.getByTestId('message-bubble').filter({ hasText: uniqueText })).toBeVisible()

    await expect(sentBubble.locator('.mdi-check-all')).toBeVisible()

    await senderContext.close()
    await recipientContext.close()
  })
})
