<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
const router = useRouter()

const name = ref('')
const login = ref('')
const password = ref('')
const loading = ref(false)
const errorMessage = ref('')
const successMessage = ref('')

async function handleSubmit() {
  errorMessage.value = ''
  successMessage.value = ''
  loading.value = true
  try {
    await auth.register({ name: name.value, login: login.value, password: password.value })
    successMessage.value = 'Cadastro realizado com sucesso! Faça login para continuar.'
    setTimeout(() => router.push({ name: 'login' }), 1200)
  } catch (error) {
    const errors = error.response?.data?.errors
    errorMessage.value = Array.isArray(errors)
      ? errors.join(' ')
      : 'Não foi possível concluir o cadastro. Verifique os dados informados.'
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
          <v-card-title class="text-h5 pt-6 text-center">Criar conta</v-card-title>
          <v-card-subtitle class="text-center pb-4">Cadastre-se para acessar o chat</v-card-subtitle>
          <v-card-text>
            <v-form @submit.prevent="handleSubmit">
              <v-text-field
                v-model="name"
                label="Nome"
                prepend-inner-icon="mdi-account-outline"
                variant="outlined"
                autofocus
                required
                data-testid="name-input"
              />
              <v-text-field
                v-model="login"
                label="Login"
                prepend-inner-icon="mdi-account"
                variant="outlined"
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
              <v-alert v-if="errorMessage" type="error" density="compact" class="mb-4" data-testid="register-error">
                {{ errorMessage }}
              </v-alert>
              <v-alert v-if="successMessage" type="success" density="compact" class="mb-4" data-testid="register-success">
                {{ successMessage }}
              </v-alert>
              <v-btn
                type="submit"
                color="primary"
                block
                size="large"
                :loading="loading"
                data-testid="register-submit"
              >
                Cadastrar
              </v-btn>
            </v-form>
          </v-card-text>
          <v-card-actions class="justify-center pb-6">
            <span class="text-body-2">Já tem uma conta?</span>
            <v-btn variant="text" color="primary" :to="{ name: 'login' }">Entrar</v-btn>
          </v-card-actions>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>
