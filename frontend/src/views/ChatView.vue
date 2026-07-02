<script setup>
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useChatStore } from '@/stores/chat'
import TopBar from '@/components/TopBar.vue'
import ConversationPanel from '@/components/ConversationPanel.vue'

const props = defineProps({
  userId: { type: String, default: null },
})

const chat = useChatStore()
const router = useRouter()
const loadingUsers = ref(true)

async function loadUsers() {
  loadingUsers.value = true
  try {
    await chat.fetchUsers()
  } finally {
    loadingUsers.value = false
  }
}

function selectUser(userId) {
  router.push({ name: 'chat', params: { userId } })
}

onMounted(async () => {
  chat.attachRealtimeListener()
  await loadUsers()
})
</script>

<template>
  <div
    class="d-flex flex-column"
    style="height: 100vh; padding-top: var(--v-layout-top, 64px); box-sizing: border-box"
  >
    <TopBar />
    <div class="d-flex flex-grow-1" style="min-height: 0">
      <div
        class="d-flex flex-column flex-shrink-0"
        style="width: 320px; border-right: 1px solid rgba(0, 0, 0, 0.12); min-height: 0"
      >
        <div class="d-flex align-center pa-3">
          <span class="text-subtitle-1">Conversas</span>
        </div>
        <v-divider />
        <div class="flex-grow-1 overflow-y-auto">
          <v-list v-if="chat.users.length" lines="two" nav data-testid="user-list">
            <v-list-item
              v-for="user in chat.users"
              :key="user.id"
              :active="user.id === props.userId"
              :subtitle="user.login"
              data-testid="user-list-item"
              :data-login="user.login"
              @click="selectUser(user.id)"
            >
              <template #title>
                <span :class="{ 'font-weight-bold': chat.hasUnread(user.id) }">{{ user.name }}</span>
              </template>
              <template #prepend>
                <v-avatar color="primary">
                  <span class="text-white">{{ user.name.charAt(0).toUpperCase() }}</span>
                </v-avatar>
              </template>
              <template #append>
                <v-chip
                  :color="user.logged ? 'green' : 'grey'"
                  size="small"
                  variant="flat"
                  data-testid="user-status-chip"
                >
                  {{ user.logged ? 'online' : 'offline' }}
                </v-chip>
              </template>
            </v-list-item>
          </v-list>
          <div v-else-if="!loadingUsers" class="text-center text-medium-emphasis pa-4">
            Nenhum outro usuário cadastrado ainda.
          </div>
        </div>
      </div>

      <div class="flex-grow-1 d-flex flex-column" style="min-height: 0">
        <ConversationPanel v-if="props.userId" :key="props.userId" :user-id="props.userId" />
        <div
          v-else
          class="d-flex flex-column align-center justify-center flex-grow-1 text-medium-emphasis"
        >
          <v-icon icon="mdi-chat-outline" size="64" class="mb-2" />
          Selecione um usuário à esquerda para iniciar a conversa.
        </div>
      </div>
    </div>
  </div>
</template>
