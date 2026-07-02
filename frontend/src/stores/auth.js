import { defineStore } from 'pinia'
import http from '@/services/http'
import { decodeJwt } from '@/services/jwt'
import { startConnection, stopConnection } from '@/services/signalr'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: localStorage.getItem('access_token') || null,
    user: JSON.parse(localStorage.getItem('user') || 'null'),
  }),

  getters: {
    isAuthenticated: (state) => !!state.token,
  },

  actions: {
    async register({ name, login, password }) {
      const response = await http.post('/users', {
        name,
        login,
        password,
        logged: false,
      })
      return response.data
    },

    async login({ login, password }) {
      const response = await http.post('/login', { login, password })
      this.token = response.data.access_token
      localStorage.setItem('access_token', this.token)

      const claims = decodeJwt(this.token)
      this.user = {
        id: claims.sub,
        login: claims.unique_name || login,
        name: claims.name || login,
      }
      localStorage.setItem('user', JSON.stringify(this.user))

      await startConnection()

      return response.data
    },

    async logout() {
      try {
        await http.post('/logout')
      } finally {
        await stopConnection()
        this.token = null
        this.user = null
        localStorage.removeItem('access_token')
        localStorage.removeItem('user')
      }
    },
  },
})
