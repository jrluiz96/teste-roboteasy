<script setup>
const props = defineProps({
  message: { type: Object, required: true },
  isOwn: { type: Boolean, required: true },
})

function formatTime(dateString) {
  return new Date(dateString).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
}
</script>

<template>
  <div class="d-flex mb-2" :class="isOwn ? 'justify-end' : 'justify-start'">
    <v-sheet
      :color="isOwn ? 'primary' : 'grey-lighten-3'"
      :class="isOwn ? 'text-white' : ''"
      rounded="lg"
      class="pa-3"
      max-width="70%"
    >
      <div class="text-body-2" style="white-space: pre-wrap">{{ props.message.content }}</div>
      <div class="text-caption text-right mt-1" :class="isOwn ? 'text-white' : 'text-medium-emphasis'" style="opacity: 0.8">
        {{ formatTime(props.message.createdAt) }}
      </div>
    </v-sheet>
  </div>
</template>
