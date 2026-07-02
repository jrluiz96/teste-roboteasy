<script setup>
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useChatStore } from '@/stores/chat'

defineProps({
  title: { type: String, default: 'RoboteasyChat' },
})

const auth = useAuthStore()
const chat = useChatStore()
const router = useRouter()

async function handleLogout() {
  await auth.logout()
  chat.reset()
  router.push({ name: 'login' })
}
</script>

<template>
  <v-app-bar color="primary" density="comfortable">
    <v-app-bar-title>{{ title }}</v-app-bar-title>
    <v-spacer />
    <span class="text-body-2 mr-3" data-testid="current-user-name">{{ auth.user?.name }}</span>
    <v-btn icon="mdi-logout" @click="handleLogout" title="Sair" data-testid="logout-button" />
  </v-app-bar>
</template>
