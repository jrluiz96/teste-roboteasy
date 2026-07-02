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
      <div
        class="d-flex align-center justify-end mt-1 ga-1"
        :class="isOwn ? 'text-white' : 'text-medium-emphasis'"
        style="opacity: 0.8"
      >
        <span class="text-caption">{{ formatTime(props.message.createdAt) }}</span>
        <v-icon
          v-if="isOwn"
          :icon="props.message.readAt ? 'mdi-check-all' : 'mdi-check'"
          size="16"
          :color="props.message.readAt ? 'lightblue' : undefined"
        />
      </div>
    </v-sheet>
  </div>
</template>
