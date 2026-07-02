<script setup>
import { computed, nextTick, onMounted, ref, watch } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { useChatStore } from '@/stores/chat'
import MessageBubble from '@/components/MessageBubble.vue'
import MessageInput from '@/components/MessageInput.vue'

const props = defineProps({
  userId: { type: String, required: true },
})

const auth = useAuthStore()
const chat = useChatStore()
const loading = ref(true)
const messagesEnd = ref(null)
const isOtherTyping = computed(() => chat.isTyping(props.userId))

function scrollToBottom() {
  nextTick(() => {
    messagesEnd.value?.scrollIntoView({ block: 'end' })
  })
}

async function loadConversation() {
  loading.value = true
  try {
    await chat.openConversation(props.userId)
  } finally {
    loading.value = false
    scrollToBottom()
  }
}

async function handleSend(text) {
  await chat.sendMessage(text)
  scrollToBottom()
}

function handleTyping() {
  chat.notifyTyping(props.userId)
}

watch(
  () => props.userId,
  () => loadConversation(),
)

watch(
  () => chat.activeMessages.length,
  () => scrollToBottom(),
)

onMounted(loadConversation)
</script>

<template>
  <div class="d-flex flex-column" style="height: 100%; min-height: 0">
    <div class="flex-grow-1 overflow-y-auto pa-4" style="background-color: #f5f5f5; min-height: 0">
      <v-progress-circular v-if="loading" indeterminate color="primary" class="d-block mx-auto mt-8" />
      <template v-else>
        <div v-if="!chat.activeMessages.length" class="text-center text-medium-emphasis mt-8">
          Nenhuma mensagem ainda. Diga olá!
        </div>
        <MessageBubble
          v-for="message in chat.activeMessages"
          :key="message.id"
          :message="message"
          :is-own="message.senderUserId === auth.user.id"
          data-testid="message-bubble"
        />
        <div ref="messagesEnd" />
      </template>
    </div>
    <div
      v-if="isOtherTyping"
      class="px-4 pb-1 text-caption text-medium-emphasis font-italic"
      data-testid="typing-indicator"
    >
      {{ chat.activeUser?.name || 'Usuário' }} está digitando...
    </div>
    <v-divider />
    <MessageInput @send="handleSend" @typing="handleTyping" />
  </div>
</template>
