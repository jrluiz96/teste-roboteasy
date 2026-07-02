<script setup>
import { ref } from 'vue'
import EmojiPicker from '@/components/EmojiPicker.vue'

const emit = defineEmits(['send', 'typing'])
const text = ref('')
const sending = ref(false)
let typingThrottle = null

function handleInput() {
  if (typingThrottle) {
    return
  }
  emit('typing')
  typingThrottle = setTimeout(() => {
    typingThrottle = null
  }, 2000)
}

function insertEmoji(emoji) {
  text.value += emoji
}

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
    <EmojiPicker @select="insertEmoji" />
    <v-text-field
      v-model="text"
      placeholder="Digite uma mensagem..."
      variant="outlined"
      density="comfortable"
      hide-details
      autofocus
      data-testid="message-input"
      @input="handleInput"
      @keydown.enter.exact.prevent="handleSend"
    />
    <v-btn
      icon="mdi-send"
      color="primary"
      :loading="sending"
      data-testid="send-button"
      @click="handleSend"
    />
  </v-form>
</template>
