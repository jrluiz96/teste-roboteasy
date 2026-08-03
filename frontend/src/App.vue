<script setup>
import { ref, onMounted } from 'vue'
import LoginView from './views/LoginView.vue'
import RegisterView from './views/RegisterView.vue'
import UsersView from './views/UsersView.vue'
import ChatView from './views/ChatView.vue'
import { setAuthToken } from './services/api'
import webSocketService from './services/websocket'

const currentToken = ref(null)
const currentUser = ref(null)
const activeContact = ref(null)

// Controle da Tela Ativa: 'login' | 'register' | 'users' | 'chat'
const currentView = ref('login')

/**
 * Processa a autenticação (Login ou Cadastro com Sucesso)
 * @param {Object} authData - Objeto { token, user } retornado pelo backend
 */
const handleAuthSuccess = (authData) => {
  console.log('🔑 Autenticação realizada com sucesso:', authData)

  currentToken.value = authData.token
  currentUser.value = authData.user

  // Salva no sessionStorage para que a sessão sobreviva ao F5 na mesma aba
  sessionStorage.setItem('auth_token', authData.token)
  sessionStorage.setItem('auth_user', JSON.stringify(authData.user))

  // Injeta o Header Authorization "Bearer <token>" no Axios
  setAuthToken(authData.token)

  // Inicializa a Conexão WebSocket STOMP passando o token no handshake
  webSocketService.connect(
    authData.token,
    () => {
      console.log('🟢 Conexão WebSocket inicializada para:', currentUser.value.email)
    },
    (error) => {
      console.error('🔴 Erro na conexão WebSocket:', error)
    }
  )

  currentView.value = 'users'
}

/**
 * Seleciona um usuário da lista para abrir a janela de chat
 */
const handleSelectUser = (user) => {
  activeContact.value = user
  currentView.value = 'chat'
}

/**
 * Retorna para a tela de lista de usuários
 */
const handleBackToUsers = () => {
  activeContact.value = null
  currentView.value = 'users'
}

/**
 * Encerra a sessão do usuário com segurança
 */
const handleLogout = () => {
  webSocketService.disconnect()
  setAuthToken(null)

  sessionStorage.removeItem('auth_token')
  sessionStorage.removeItem('auth_user')

  currentToken.value = null
  currentUser.value = null
  activeContact.value = null
  currentView.value = 'login'
}

// Ao recarregar a página (F5), recupera a sessão do sessionStorage se existir
onMounted(() => {
  const savedToken = sessionStorage.getItem('auth_token')
  const savedUser = sessionStorage.getItem('auth_user')

  if (savedToken && savedUser) {
    try {
      const parsedUser = JSON.parse(savedUser)
      handleAuthSuccess({ token: savedToken, user: parsedUser })
    } catch (e) {
      handleLogout()
    }
  }
})
</script>

<template>
  <main class="app-container">
    <!-- Tela 1: Login -->
    <LoginView
      v-if="currentView === 'login'"
      @login-success="handleAuthSuccess"
      @switch-to-register="currentView = 'register'"
    />

    <!-- Tela 1 (Alternativa): Cadastro -->
    <RegisterView
      v-else-if="currentView === 'register'"
      @registration-success="handleAuthSuccess"
      @switch-to-login="currentView = 'login'"
    />

    <!-- Tela 2: Usuários Disponíveis / Online -->
    <UsersView
      v-else-if="currentView === 'users' && currentUser"
      :current-user="currentUser"
      @select-user="handleSelectUser"
      @logout="handleLogout"
    />

    <!-- Tela 3: Janela de Conversa em Tempo Real -->
    <ChatView
      v-else-if="currentView === 'chat' && currentUser && activeContact"
      :current-user="currentUser"
      :active-contact="activeContact"
      @back-to-users="handleBackToUsers"
    />
  </main>
</template>

<style>
/* Resets Globais e Estilização */
html, body {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
  background-color: #0f172a;
  color: #f8fafc;
  font-family: 'Inter', system-ui, -apple-system, sans-serif;
  -webkit-font-smoothing: antialiased;
}

*, *:before, *:after {
  box-sizing: inherit;
}

.app-container {
  min-height: 100vh;
}
</style>
