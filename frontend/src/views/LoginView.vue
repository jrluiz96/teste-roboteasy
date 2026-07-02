<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
const router = useRouter()

const login = ref('')
const password = ref('')
const loading = ref(false)
const errorMessage = ref('')

async function handleSubmit() {
  errorMessage.value = ''
  loading.value = true
  try {
    await auth.login({ login: login.value, password: password.value })
    router.push({ name: 'chat' })
  } catch (error) {
    errorMessage.value =
      error.response?.status === 401
        ? 'Usuário ou senha inválidos.'
        : 'Não foi possível fazer login. Tente novamente.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <v-container class="fill-height" fluid>
    <v-row align="center" justify="center">
      <v-col cols="12" sm="8" md="4">
        <v-card elevation="8" rounded="lg">
          <v-card-title class="text-h5 pt-6 text-center">RoboteasyChat</v-card-title>
          <v-card-subtitle class="text-center pb-4">Entre para começar a conversar</v-card-subtitle>
          <v-card-text>
            <v-form @submit.prevent="handleSubmit">
              <v-text-field
                v-model="login"
                label="Login"
                prepend-inner-icon="mdi-account"
                variant="outlined"
                autofocus
                required
                data-testid="login-input"
              />
              <v-text-field
                v-model="password"
                label="Senha"
                type="password"
                prepend-inner-icon="mdi-lock"
                variant="outlined"
                required
                data-testid="password-input"
              />
              <v-alert v-if="errorMessage" type="error" density="compact" class="mb-4" data-testid="login-error">
                {{ errorMessage }}
              </v-alert>
              <v-btn
                type="submit"
                color="primary"
                block
                size="large"
                :loading="loading"
                data-testid="login-submit"
              >
                Entrar
              </v-btn>
            </v-form>
          </v-card-text>
          <v-card-actions class="justify-center pb-6">
            <span class="text-body-2">Não tem uma conta?</span>
            <v-btn variant="text" color="primary" :to="{ name: 'register' }" data-testid="go-to-register">
              Cadastrar-se
            </v-btn>
          </v-card-actions>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>
