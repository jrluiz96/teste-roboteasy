<script setup>
import { onMounted } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { startConnection } from '@/services/signalr'

const auth = useAuthStore()

onMounted(() => {
  if (auth.isAuthenticated) {
    startConnection().catch(() => {})
  }
})
</script>

<template>
  <v-app>
    <router-view />
  </v-app>
</template>
