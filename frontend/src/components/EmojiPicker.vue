<script setup>
const emit = defineEmits(['select'])

const EMOJIS = [
  '😀', '😂', '😍', '😊', '🙂', '😉', '😢', '😮',
  '😡', '👍', '👎', '🙏', '🎉', '❤️', '🔥', '👏',
  '😅', '🤔', '😴', '🥳', '🚀', '✅', '❌', '😎',
  '🤗', '😭', '🙌', '💯', '👀', '🤝', '⭐', '🎂',
]

function select(emoji) {
  emit('select', emoji)
}
</script>

<template>
  <v-menu :close-on-content-click="false" location="top">
    <template #activator="{ props: menuProps }">
      <v-btn icon="mdi-emoticon-outline" variant="text" data-testid="emoji-button" v-bind="menuProps" />
    </template>
    <v-sheet class="pa-2" width="256">
      <div class="d-flex flex-wrap">
        <v-btn
          v-for="emoji in EMOJIS"
          :key="emoji"
          variant="text"
          size="small"
          class="text-h6"
          data-testid="emoji-option"
          @click="select(emoji)"
        >
          {{ emoji }}
        </v-btn>
      </div>
    </v-sheet>
  </v-menu>
</template>
