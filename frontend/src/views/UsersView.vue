<script setup>
import { ref, onMounted, onUnmounted } from 'vue'
import api from '../services/api'
import webSocketService from '../services/websocket'

const props = defineProps({
  currentUser: {
    type: Object,
    required: true
  }
})

const emit = defineEmits(['select-user', 'logout'])

const users = ref([])
const isLoading = ref(true)
const errorMessage = ref('')
let presenceSubscription = null

/**
 * Carrega a lista completa de usuários cadastrados do backend
 */
const fetchUsers = async () => {
  isLoading.value = true
  errorMessage.value = ''
  try {
    const response = await api.get('/users')
    // Filtra para remover o próprio usuário logado da lista de conversa
    users.value = response.data.filter(u => u.id !== props.currentUser.id && u.email !== props.currentUser.email)
  } catch (error) {
    console.error('Erro ao buscar usuários:', error)
    errorMessage.value = 'Falha ao carregar a lista de usuários.'
  } finally {
    isLoading.value = false
  }
}

/**
 * Atualiza o status do usuário na lista quando uma mensagem de presença via STOMP chega
 */
const handlePresenceEvent = (presenceDTO) => {
  console.log('📢 Evento de Presença Recebido:', presenceDTO)
  const targetUser = users.value.find(u => u.id === presenceDTO.uuid || u.email === presenceDTO.email)
  if (targetUser) {
    targetUser.userStatus = presenceDTO.userStatus
    if (presenceDTO.name) {
      targetUser.username = presenceDTO.name
    }
  } else {
    // Se for um novo usuário registrado, recarrega a lista
    fetchUsers()
  }
}

onMounted(() => {
  fetchUsers()
  // Inscreve-se no tópico público de presença WebSocket (/topic/presence)
  presenceSubscription = webSocketService.subscribe('/topic/presence', handlePresenceEvent)
})

onUnmounted(() => {
  if (presenceSubscription) {
    presenceSubscription.unsubscribe()
  }
})
</script>

<template>
  <div class="users-container">
    <div class="users-card">
      <!-- Top Bar com Perfil do Usuário Logado -->
      <div class="user-header">
        <div class="profile-info">
          <div class="avatar">
            {{ (currentUser.username || currentUser.name || currentUser.email).charAt(0).toUpperCase() }}
          </div>
          <div class="details">
            <h3>{{ currentUser.username || currentUser.name }}</h3>
            <span class="user-email">✉️ {{ currentUser.email }}</span>
          </div>
        </div>
        <button class="logout-btn" @click="emit('logout')">
          <span>🚪</span> Sair
        </button>
      </div>

      <div class="section-title">
        <h2>Usuários Disponíveis</h2>
        <p>Selecione um contato para iniciar uma conversa em tempo real</p>
      </div>

      <div v-if="errorMessage" class="alert alert-error">
        {{ errorMessage }}
      </div>

      <!-- Estado de Carregamento -->
      <div v-if="isLoading" class="loading-state">
        <div class="spinner"></div>
        <p>Buscando usuários...</p>
      </div>

      <!-- Lista de Usuários -->
      <div v-else-if="users.length > 0" class="users-list">
        <div
          v-for="user in users"
          :key="user.id || user.email"
          class="user-item"
          @click="emit('select-user', user)"
        >
          <div class="user-avatar">
            {{ (user.username || user.name || user.email).charAt(0).toUpperCase() }}
            <span
              class="status-indicator"
              :class="user.userStatus === 'ONLINE' ? 'online' : 'offline'"
            ></span>
          </div>

          <div class="user-info">
            <div class="user-name-row">
              <h4>{{ user.username || user.name || 'Usuário' }}</h4>
              <span
                class="status-tag"
                :class="user.userStatus === 'ONLINE' ? 'tag-online' : 'tag-offline'"
              >
                {{ user.userStatus === 'ONLINE' ? 'Online' : 'Offline' }}
              </span>
            </div>
            <p class="user-email-text">✉️ {{ user.email }}</p>
          </div>

          <div class="action-icon">💬</div>
        </div>
      </div>

      <!-- Estado Vazio (Nenhum outro usuário) -->
      <div v-else class="empty-state">
        <div class="empty-icon">👥</div>
        <p>Nenhum outro usuário cadastrado no momento.</p>
        <small>Abra uma nova guia anônima e cadastre outro usuário para testar!</small>
      </div>
    </div>
  </div>
</template>

<style scoped>
.users-container {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  background: linear-gradient(135deg, #0f172a 0%, #1e1b4b 50%, #311042 100%);
  font-family: 'Inter', system-ui, -apple-system, sans-serif;
  padding: 1.5rem;
}

.users-card {
  width: 100%;
  max-width: 540px;
  background: rgba(30, 41, 59, 0.75);
  backdrop-filter: blur(16px);
  -webkit-backdrop-filter: blur(16px);
  border: 1px solid rgba(255, 255, 255, 0.1);
  border-radius: 20px;
  padding: 2rem;
  box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.5);
  color: #f8fafc;
}

.user-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding-bottom: 1.5rem;
  border-bottom: 1px solid rgba(255, 255, 255, 0.1);
  margin-bottom: 1.5rem;
}

.profile-info {
  display: flex;
  align-items: center;
  gap: 1rem;
}

.avatar {
  width: 44px;
  height: 44px;
  border-radius: 50%;
  background: linear-gradient(135deg, #6366f1 0%, #a855f7 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 700;
  font-size: 1.2rem;
  color: #ffffff;
  box-shadow: 0 4px 10px rgba(99, 102, 241, 0.3);
}

.details h3 {
  margin: 0;
  font-size: 1.1rem;
  color: #ffffff;
}

.user-email {
  font-size: 0.8rem;
  color: #94a3b8;
}

.logout-btn {
  background: rgba(239, 68, 68, 0.15);
  border: 1px solid rgba(239, 68, 68, 0.3);
  color: #fca5a5;
  padding: 0.5rem 1rem;
  border-radius: 10px;
  cursor: pointer;
  font-weight: 600;
  font-size: 0.85rem;
  transition: all 0.2s ease;
  display: flex;
  align-items: center;
  gap: 0.4rem;
}

.logout-btn:hover {
  background: rgba(239, 68, 68, 0.3);
  color: #ffffff;
}

.section-title {
  margin-bottom: 1.5rem;
}

.section-title h2 {
  font-size: 1.4rem;
  margin: 0 0 0.25rem 0;
  color: #ffffff;
}

.section-title p {
  font-size: 0.875rem;
  color: #94a3b8;
  margin: 0;
}

.users-list {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
  max-height: 400px;
  overflow-y: auto;
  padding-right: 0.25rem;
}

.user-item {
  display: flex;
  align-items: center;
  gap: 1rem;
  padding: 1rem;
  background: rgba(15, 23, 42, 0.5);
  border: 1px solid rgba(255, 255, 255, 0.08);
  border-radius: 14px;
  cursor: pointer;
  transition: all 0.2s ease;
}

.user-item:hover {
  background: rgba(99, 102, 241, 0.15);
  border-color: rgba(99, 102, 241, 0.4);
  transform: translateY(-2px);
}

.user-avatar {
  position: relative;
  width: 42px;
  height: 42px;
  border-radius: 50%;
  background: rgba(51, 65, 85, 0.8);
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: 700;
  color: #cbd5e1;
}

.status-indicator {
  position: absolute;
  bottom: 0;
  right: 0;
  width: 12px;
  height: 12px;
  border-radius: 50%;
  border: 2px solid #1e293b;
}

.status-indicator.online {
  background-color: #22c55e;
  box-shadow: 0 0 8px #22c55e;
}

.status-indicator.offline {
  background-color: #64748b;
}

.user-info {
  flex: 1;
}

.user-name-row {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.user-name-row h4 {
  margin: 0;
  font-size: 1rem;
  color: #f8fafc;
}

.status-tag {
  font-size: 0.7rem;
  padding: 0.15rem 0.5rem;
  border-radius: 12px;
  font-weight: 600;
}

.tag-online {
  background: rgba(34, 197, 94, 0.15);
  color: #4ade80;
}

.tag-offline {
  background: rgba(100, 116, 139, 0.2);
  color: #94a3b8;
}

.user-email-text {
  margin: 0.25rem 0 0 0;
  font-size: 0.8rem;
  color: #94a3b8;
  display: flex;
  align-items: center;
  gap: 0.25rem;
}

.action-icon {
  font-size: 1.2rem;
  opacity: 0.6;
}

.user-item:hover .action-icon {
  opacity: 1;
}

.loading-state, .empty-state {
  text-align: center;
  padding: 3rem 1rem;
  color: #94a3b8;
}

.empty-icon {
  font-size: 3rem;
  margin-bottom: 0.5rem;
}

.spinner {
  width: 24px;
  height: 24px;
  border: 3px solid rgba(255, 255, 255, 0.2);
  border-radius: 50%;
  border-top-color: #6366f1;
  animation: spin 0.8s linear infinite;
  margin: 0 auto 1rem auto;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}
</style>
