<script setup>
import { ref, onMounted, onUnmounted, nextTick } from 'vue'
import api from '../services/api'
import webSocketService from '../services/websocket'

const props = defineProps({
  currentUser: {
    type: Object,
    required: true
  },
  activeContact: {
    type: Object,
    required: true
  }
})

const emit = defineEmits(['back-to-users'])

const messages = ref([])
const newMessage = ref('')
const isLoadingHistory = ref(true)
const chatContainer = ref(null)
let messageSubscription = null

/**
 * Carrega o histórico de mensagens anteriores trocadas com o contactId via REST API
 */
const fetchChatHistory = async () => {
  isLoadingHistory.value = true
  try {
    const contactId = props.activeContact.id || props.activeContact.uuid
    const response = await api.get(`/messages/${contactId}`)
    messages.value = response.data
    scrollToBottom()
  } catch (error) {
    console.error('Erro ao carregar histórico de chat:', error)
  } finally {
    isLoadingHistory.value = false
  }
}

/**
 * Envia uma mensagem em tempo real via STOMP
 */
const handleSendMessage = () => {
  if (!newMessage.value.trim()) return

  const messagePayload = {
    senderId: props.currentUser.id || props.currentUser.uuid,
    receiverId: props.activeContact.id || props.activeContact.uuid,
    content: newMessage.value.trim(),
    timeStamp: new Date().toISOString()
  }

  // Envia a mensagem para o endpoint STOMP do backend (@MessageMapping("/chat.sendMessage"))
  webSocketService.sendMessage('/app/chat.sendMessage', messagePayload)

  // Adiciona otimistamente na tela local para feedback instantâneo
  messages.value.push({
    id: Date.now(),
    senderId: messagePayload.senderId,
    receiverId: messagePayload.receiverId,
    content: messagePayload.content,
    timeStamp: messagePayload.timeStamp
  })

  newMessage.value = ''
  scrollToBottom()
}

/**
 * Processa mensagens recebidas em tempo real da fila privada STOMP (/user/queue/messages)
 */
const handleIncomingMessage = (messageDTO) => {
  console.log('📩 Nova Mensagem de Chat Recebida:', messageDTO)
  
  // Verifica se a mensagem pertence a esta conversa aberta
  const contactId = props.activeContact.id || props.activeContact.uuid
  if (messageDTO.senderId === contactId || messageDTO.receiverId === contactId) {
    // Evita duplicar se já foi adicionada otimistamente
    const exists = messages.value.some(m => m.id === messageDTO.id)
    if (!exists) {
      messages.value.push(messageDTO)
      scrollToBottom()
    }
  }
}

/**
 * Rola a caixa de chat para a mensagem mais recente
 */
const scrollToBottom = () => {
  nextTick(() => {
    if (chatContainer.value) {
      chatContainer.value.scrollTop = chatContainer.value.scrollHeight
    }
  })
}

/**
 * Formata o timestamp de ISO para formato legível (HH:mm)
 */
const formatTime = (isoString) => {
  if (!isoString) return ''
  const date = new Date(isoString)
  return date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
}

onMounted(() => {
  fetchChatHistory()
  
  // Inscreve-se na fila privada de mensagens do usuário logado (/user/queue/messages)
  messageSubscription = webSocketService.subscribe('/user/queue/messages', handleIncomingMessage)
})

onUnmounted(() => {
  if (messageSubscription) {
    messageSubscription.unsubscribe()
  }
})
</script>

<template>
  <div class="chat-wrapper">
    <div class="chat-card">
      <!-- Cabeçalho da Conversa com o Contato Ativo -->
      <div class="chat-header">
        <button class="back-btn" @click="emit('back-to-users')">
          <span>←</span> Voltar
        </button>

        <div class="contact-profile">
          <div class="avatar">
            {{ (activeContact.username || activeContact.name || activeContact.email).charAt(0).toUpperCase() }}
            <span
              class="status-dot"
              :class="activeContact.userStatus === 'ONLINE' ? 'online' : 'offline'"
            ></span>
          </div>
          <div class="contact-details">
            <h3>{{ activeContact.username || activeContact.name || 'Contato' }}</h3>
            <span class="status-label">
              ✉️ {{ activeContact.email }} • {{ activeContact.userStatus === 'ONLINE' ? 'Online em tempo real' : 'Offline' }}
            </span>
          </div>
        </div>
      </div>

      <!-- Container do Histórico de Mensagens -->
      <div class="messages-area" ref="chatContainer">
        <div v-if="isLoadingHistory" class="loading-messages">
          <div class="spinner"></div>
          <p>Carregando histórico...</p>
        </div>

        <div v-else-if="messages.length === 0" class="empty-chat">
          <div class="chat-icon">💬</div>
          <p>Nenhuma mensagem ainda.</p>
          <small>Envie um "Olá!" para começar a conversa.</small>
        </div>

        <div v-else class="messages-list">
          <div
            v-for="msg in messages"
            :key="msg.id || msg.timeStamp"
            class="message-row"
            :class="msg.senderId === (currentUser.id || currentUser.uuid) ? 'sent' : 'received'"
          >
            <div class="message-bubble">
              <p class="message-text">{{ msg.content }}</p>
              <span class="message-time">{{ formatTime(msg.timeStamp) }}</span>
            </div>
          </div>
        </div>
      </div>

      <!-- Área de Entrada e Envio de Mensagem -->
      <form @submit.prevent="handleSendMessage" class="input-area">
        <input
          type="text"
          v-model="newMessage"
          placeholder="Digite sua mensagem aqui..."
          autocomplete="off"
        />
        <button type="submit" class="send-btn" :disabled="!newMessage.trim()">
          Enviar 🚀
        </button>
      </form>
    </div>
  </div>
</template>

<style scoped>
.chat-wrapper {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  background: linear-gradient(135deg, #0f172a 0%, #1e1b4b 50%, #311042 100%);
  font-family: 'Inter', system-ui, -apple-system, sans-serif;
  padding: 1rem;
}

.chat-card {
  width: 100%;
  max-width: 680px;
  height: 85vh;
  background: rgba(30, 41, 59, 0.85);
  backdrop-filter: blur(16px);
  -webkit-backdrop-filter: blur(16px);
  border: 1px solid rgba(255, 255, 255, 0.1);
  border-radius: 20px;
  display: flex;
  flex-direction: column;
  box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.5);
  overflow: hidden;
  color: #f8fafc;
}

.chat-header {
  display: flex;
  align-items: center;
  gap: 1rem;
  padding: 1.25rem 1.5rem;
  background: rgba(15, 23, 42, 0.6);
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
}

.back-btn {
  background: rgba(255, 255, 255, 0.08);
  border: 1px solid rgba(255, 255, 255, 0.15);
  color: #cbd5e1;
  padding: 0.5rem 0.875rem;
  border-radius: 10px;
  cursor: pointer;
  font-size: 0.875rem;
  font-weight: 600;
  transition: all 0.2s ease;
}

.back-btn:hover {
  background: rgba(255, 255, 255, 0.18);
  color: #ffffff;
}

.contact-profile {
  display: flex;
  align-items: center;
  gap: 0.875rem;
}

.avatar {
  position: relative;
  width: 42px;
  height: 42px;
  border-radius: 50%;
  background: linear-gradient(135deg, #a855f7 0%, #ec4899 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 700;
  color: #ffffff;
}

.status-dot {
  position: absolute;
  bottom: 0;
  right: 0;
  width: 11px;
  height: 11px;
  border-radius: 50%;
  border: 2px solid #1e293b;
}

.status-dot.online {
  background-color: #22c55e;
  box-shadow: 0 0 8px #22c55e;
}

.status-dot.offline {
  background-color: #64748b;
}

.contact-details h3 {
  margin: 0;
  font-size: 1.05rem;
  color: #ffffff;
}

.status-label {
  font-size: 0.75rem;
  color: #94a3b8;
}

.messages-area {
  flex: 1;
  padding: 1.5rem;
  overflow-y: auto;
  display: flex;
  flex-direction: column;
  gap: 0.875rem;
  background: rgba(15, 23, 42, 0.3);
}

.loading-messages, .empty-chat {
  margin: auto;
  text-align: center;
  color: #94a3b8;
}

.chat-icon {
  font-size: 2.5rem;
  margin-bottom: 0.5rem;
}

.messages-list {
  display: flex;
  flex-direction: column;
  gap: 0.875rem;
}

.message-row {
  display: flex;
  width: 100%;
}

.message-row.sent {
  justify-content: flex-end;
}

.message-row.received {
  justify-content: flex-start;
}

.message-bubble {
  max-width: 70%;
  padding: 0.75rem 1rem;
  border-radius: 16px;
  position: relative;
  word-wrap: break-word;
  box-shadow: 0 4px 10px rgba(0, 0, 0, 0.15);
}

.message-row.sent .message-bubble {
  background: linear-gradient(135deg, #6366f1 0%, #4f46e5 100%);
  color: #ffffff;
  border-bottom-right-radius: 4px;
}

.message-row.received .message-bubble {
  background: rgba(30, 41, 59, 0.9);
  border: 1px solid rgba(255, 255, 255, 0.1);
  color: #f1f5f9;
  border-bottom-left-radius: 4px;
}

.message-text {
  margin: 0 0 0.25rem 0;
  font-size: 0.95rem;
  line-height: 1.4;
}

.message-time {
  font-size: 0.65rem;
  opacity: 0.75;
  float: right;
}

.input-area {
  display: flex;
  gap: 0.75rem;
  padding: 1.25rem 1.5rem;
  background: rgba(15, 23, 42, 0.7);
  border-top: 1px solid rgba(255, 255, 255, 0.1);
}

.input-area input {
  flex: 1;
  padding: 0.875rem 1.25rem;
  border-radius: 12px;
  background: rgba(30, 41, 59, 0.8);
  border: 1px solid rgba(255, 255, 255, 0.15);
  color: #ffffff;
  font-size: 0.95rem;
}

.input-area input:focus {
  outline: none;
  border-color: #6366f1;
  box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.2);
}

.send-btn {
  padding: 0.875rem 1.5rem;
  border-radius: 12px;
  border: none;
  background: linear-gradient(135deg, #6366f1 0%, #4f46e5 100%);
  color: #ffffff;
  font-weight: 600;
  font-size: 0.95rem;
  cursor: pointer;
  transition: all 0.2s ease;
}

.send-btn:hover:not(:disabled) {
  transform: translateY(-1px);
  box-shadow: 0 4px 14px rgba(99, 102, 241, 0.4);
}

.send-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.spinner {
  width: 20px;
  height: 20px;
  border: 3px solid rgba(255, 255, 255, 0.2);
  border-radius: 50%;
  border-top-color: #6366f1;
  animation: spin 0.8s linear infinite;
  margin: 0 auto 0.5rem auto;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}
</style>
