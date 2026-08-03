<script setup>
import { ref } from 'vue'
import axios from 'axios'

// Estados Reativos do Formulário
const name = ref('')
const email = ref('')
const password = ref('')

// Estados de Controle da Interface
const errorMessage = ref('')
const successMessage = ref('')
const isLoading = ref(false)

// Define emissor de eventos para navegar entre telas (se não estiver usando Vue Router)
const emit = defineEmits(['switch-to-login', 'registration-success'])

/**
 * Função responsável por enviar os dados de cadastro ao backend Spring Boot
 */
const handleRegister = async () => {
  // Limpa mensagens anteriores
  errorMessage.value = ''
  successMessage.value = ''
  isLoading.value = true

  try {
    // Requisição HTTP POST para o endpoint do AuthService (/api/auth/register)
    const response = await axios.post('http://localhost:8080/api/auth/register', {
      name: name.value,
      email: email.value,
      password: password.value
    })

    // Sucesso HTTP 201 Created (retorna AuthResponseDTO com token e user)
    successMessage.value = 'Cadastro realizado com sucesso! Redirecionando...'
    
    // Notifica o componente pai passando o Token e Usuário
    setTimeout(() => {
      emit('registration-success', response.data)
    }, 1500)

  } catch (error) {
    // Trata erros de validação ou exceções do backend (ex: DuplicateUserException)
    if (error.response && error.response.data && error.response.data.message) {
      errorMessage.value = error.response.data.message
    } else if (error.response && error.response.status === 409) {
      errorMessage.value = 'Este e-mail já está em uso por outro usuário.'
    } else {
      errorMessage.value = 'Falha ao conectar com o servidor. Verifique se o backend está rodando.'
    }
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <div class="register-container">
    <div class="register-card">
      <div class="header">
        <div class="logo-badge">💬</div>
        <h2>Criar nova conta</h2>
        <p>Preencha os dados abaixo para acessar o chat em tempo real</p>
      </div>

      <!-- Alerta de Erro -->
      <div v-if="errorMessage" class="alert alert-error">
        <span>⚠️ {{ errorMessage }}</span>
      </div>

      <!-- Alerta de Sucesso -->
      <div v-if="successMessage" class="alert alert-success">
        <span>✅ {{ successMessage }}</span>
      </div>

      <!-- Formulário de Cadastro -->
      <form @submit.prevent="handleRegister" class="register-form">
        <div class="form-group">
          <label for="name">Nome Completo</label>
          <input
            id="name"
            type="text"
            v-model="name"
            placeholder="Ex: João Silva"
            required
            :disabled="isLoading"
          />
        </div>

        <div class="form-group">
          <label for="email">E-mail</label>
          <input
            id="email"
            type="email"
            v-model="email"
            placeholder="seu.email@exemplo.com"
            required
            :disabled="isLoading"
          />
        </div>

        <div class="form-group">
          <label for="password">Senha</label>
          <input
            id="password"
            type="password"
            v-model="password"
            placeholder="Sua senha secreta"
            required
            minlength="6"
            :disabled="isLoading"
          />
        </div>

        <button type="submit" class="submit-btn" :disabled="isLoading">
          <span v-if="!isLoading">Cadastrar-se</span>
          <span v-else class="spinner-container">
            <span class="spinner"></span> Processando...
          </span>
        </button>
      </form>

      <div class="footer">
        <p>Já possui uma conta?</p>
        <button class="link-btn" @click="emit('switch-to-login')">Fazer Login</button>
      </div>
    </div>
  </div>
</template>

<style scoped>
/* Estilização Moderna Glassmorphism com CSS Puro */
.register-container {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  background: linear-gradient(135deg, #0f172a 0%, #1e1b4b 50%, #311042 100%);
  font-family: 'Inter', system-ui, -apple-system, sans-serif;
  padding: 1.5rem;
}

.register-card {
  width: 100%;
  max-width: 420px;
  background: rgba(30, 41, 59, 0.7);
  backdrop-filter: blur(16px);
  -webkit-backdrop-filter: blur(16px);
  border: 1px solid rgba(255, 255, 255, 0.1);
  border-radius: 20px;
  padding: 2.5rem;
  box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.5);
  color: #f8fafc;
}

.header {
  text-align: center;
  margin-bottom: 2rem;
}

.logo-badge {
  font-size: 2.5rem;
  margin-bottom: 0.5rem;
}

.header h2 {
  font-size: 1.75rem;
  font-weight: 700;
  color: #ffffff;
  margin-bottom: 0.5rem;
}

.header p {
  font-size: 0.875rem;
  color: #94a3b8;
}

.alert {
  padding: 0.875rem 1rem;
  border-radius: 10px;
  font-size: 0.875rem;
  margin-bottom: 1.5rem;
  display: flex;
  align-items: center;
}

.alert-error {
  background-color: rgba(239, 68, 68, 0.15);
  border: 1px solid rgba(239, 68, 68, 0.3);
  color: #fca5a5;
}

.alert-success {
  background-color: rgba(34, 197, 94, 0.15);
  border: 1px solid rgba(34, 197, 94, 0.3);
  color: #86efac;
}

.register-form {
  display: flex;
  flex-direction: column;
  gap: 1.25rem;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.form-group label {
  font-size: 0.875rem;
  font-weight: 500;
  color: #cbd5e1;
}

.form-group input {
  width: 100%;
  padding: 0.75rem 1rem;
  border-radius: 10px;
  background: rgba(15, 23, 42, 0.6);
  border: 1px solid rgba(255, 255, 255, 0.15);
  color: #ffffff;
  font-size: 0.95rem;
  transition: all 0.2s ease;
  box-sizing: border-box;
}

.form-group input:focus {
  outline: none;
  border-color: #6366f1;
  box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.2);
}

.form-group input::placeholder {
  color: #64748b;
}

.submit-btn {
  margin-top: 0.5rem;
  padding: 0.875rem;
  border-radius: 10px;
  border: none;
  background: linear-gradient(135deg, #6366f1 0%, #4f46e5 100%);
  color: #ffffff;
  font-size: 1rem;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s ease;
  box-shadow: 0 4px 14px 0 rgba(99, 102, 241, 0.4);
}

.submit-btn:hover:not(:disabled) {
  transform: translateY(-1px);
  box-shadow: 0 6px 20px 0 rgba(99, 102, 241, 0.6);
}

.submit-btn:disabled {
  opacity: 0.7;
  cursor: not-allowed;
}

.spinner-container {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
}

.spinner {
  width: 16px;
  height: 16px;
  border: 2px solid rgba(255, 255, 255, 0.3);
  border-radius: 50%;
  border-top-color: #ffffff;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}

.footer {
  margin-top: 2rem;
  text-align: center;
  font-size: 0.875rem;
  color: #94a3b8;
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 0.5rem;
}

.link-btn {
  background: none;
  border: none;
  color: #818cf8;
  font-weight: 600;
  cursor: pointer;
  font-size: 0.875rem;
  text-decoration: underline;
}

.link-btn:hover {
  color: #a5b4fc;
}
</style>