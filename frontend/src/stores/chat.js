import { defineStore } from 'pinia'
import http from '@/services/http'
import { getConnection } from '@/services/signalr'
import { useAuthStore } from '@/stores/auth'

export const useChatStore = defineStore('chat', {
  state: () => ({
    users: [],
    conversations: {},
    activeUserId: null,
    listenerAttached: false,
    unreadByUser: {},
  }),

  getters: {
    activeMessages(state) {
      return state.conversations[state.activeUserId] || []
    },
    activeUser(state) {
      return state.users.find((u) => u.id === state.activeUserId) || null
    },
    hasUnread(state) {
      return (userId) => !!state.unreadByUser[userId]
    },
  },

  actions: {
    async fetchUsers() {
      const response = await http.get('/users')
      this.users = response.data

      const unread = {}
      for (const user of response.data) {
        if (user.hasUnreadMessages) {
          unread[user.id] = true
        }
      }
      this.unreadByUser = unread
    },

    async openConversation(userId) {
      this.activeUserId = userId
      delete this.unreadByUser[userId]

      const response = await http.get(`/users/message/${userId}`)
      this.conversations[userId] = response.data
    },

    async sendMessage(text) {
      const recipientId = this.activeUserId
      const response = await http.post(`/users/message/${recipientId}`, {
        message: text,
      })

      this.receiveMessage(response.data)
    },

    receiveMessage(message) {
      const auth = useAuthStore()
      const isIncoming = message.senderUserId !== auth.user.id
      const otherUserId = isIncoming ? message.senderUserId : message.recipientUserId

      if (!this.conversations[otherUserId]) {
        this.conversations[otherUserId] = []
      }

      const alreadyExists = this.conversations[otherUserId].some((m) => m.id === message.id)
      if (!alreadyExists) {
        this.conversations[otherUserId].push(message)
      }

      if (isIncoming && this.activeUserId !== otherUserId) {
        this.unreadByUser = { ...this.unreadByUser, [otherUserId]: true }
      }
    },

    attachRealtimeListener() {
      if (this.listenerAttached) {
        return
      }
      const connection = getConnection()
      connection.on('ReceiveMessage', (message) => this.receiveMessage(message))
      connection.on('UsersChanged', () => this.fetchUsers())
      this.listenerAttached = true
    },

    reset() {
      this.users = []
      this.conversations = {}
      this.activeUserId = null
      this.listenerAttached = false
      this.unreadByUser = {}
    },
  },
})
