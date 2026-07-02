<script setup>
import { ref } from 'vue'

const emit = defineEmits(['send'])
const text = ref('')
const sending = ref(false)

async function handleSend() {
  const trimmed = text.value.trim()
  if (!trimmed || sending.value) {
    return
  }
  sending.value = true
  try {
    await emit('send', trimmed)
    text.value = ''
  } finally {
    sending.value = false
  }
}
</script>

<template>
  <v-form class="d-flex align-center ga-2 pa-3" @submit.prevent="handleSend">
    <v-text-field
      v-model="text"
      placeholder="Digite uma mensagem..."
      variant="outlined"
      density="comfortable"
      hide-details
      autofocus
      @keydown.enter.exact.prevent="handleSend"
    />
    <v-btn icon="mdi-send" color="primary" :loading="sending" @click="handleSend" />
  </v-form>
</template>
