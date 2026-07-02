import { defineStore } from 'pinia'
import http from '@/services/http'
import { getConnection } from '@/services/signalr'
import { useAuthStore } from '@/stores/auth'

const TYPING_TIMEOUT_MS = 3000

export const useChatStore = defineStore('chat', {
  state: () => ({
    users: [],
    conversations: {},
    activeUserId: null,
    listenerAttached: false,
    unreadByUser: {},
    typingUsers: {},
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
    isTyping(state) {
      return (userId) => !!state.typingUsers[userId]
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

      if (isIncoming) {
        if (this.activeUserId === otherUserId) {
          // Already looking at this conversation — tell the server (and, through
          // it, the sender) that the message was seen immediately, instead of
          // waiting for the reader to leave and reopen the conversation.
          this.markAsReadRealtime(otherUserId)
        } else {
          this.unreadByUser = { ...this.unreadByUser, [otherUserId]: true }
        }

        this.clearTyping(otherUserId)
      }
    },

    async markAsReadRealtime(senderUserId) {
      try {
        await getConnection().invoke('MarkAsRead', senderUserId)
      } catch {
        // Best-effort only; worst case the messages get marked read next time the
        // conversation is (re)opened.
      }
    },

    markMessagesRead(readByUserId, readAt) {
      const auth = useAuthStore()
      const conversation = this.conversations[readByUserId]
      if (!conversation) {
        return
      }

      for (const message of conversation) {
        if (message.senderUserId === auth.user.id && !message.readAt) {
          message.readAt = readAt
        }
      }
    },

    async notifyTyping(recipientUserId) {
      try {
        await getConnection().invoke('Typing', recipientUserId)
      } catch {
        // Best-effort only; a missed "typing" ping isn't worth surfacing to the user.
      }
    },

    receiveTyping(fromUserId) {
      if (this.typingUsers[fromUserId]) {
        clearTimeout(this.typingUsers[fromUserId])
      }

      const timeoutId = setTimeout(() => this.clearTyping(fromUserId), TYPING_TIMEOUT_MS)
      this.typingUsers = { ...this.typingUsers, [fromUserId]: timeoutId }
    },

    clearTyping(fromUserId) {
      if (this.typingUsers[fromUserId]) {
        clearTimeout(this.typingUsers[fromUserId])
        const { [fromUserId]: _removed, ...rest } = this.typingUsers
        this.typingUsers = rest
      }
    },

    attachRealtimeListener() {
      if (this.listenerAttached) {
        return
      }
      const connection = getConnection()
      connection.on('ReceiveMessage', (message) => this.receiveMessage(message))
      connection.on('UsersChanged', () => this.fetchUsers())
      connection.on('MessagesRead', ({ readByUserId, readAt }) => this.markMessagesRead(readByUserId, readAt))
      connection.on('UserTyping', (fromUserId) => this.receiveTyping(fromUserId))
      this.listenerAttached = true
    },

    reset() {
      this.users = []
      this.conversations = {}
      this.activeUserId = null
      this.listenerAttached = false
      this.unreadByUser = {}
      for (const timeoutId of Object.values(this.typingUsers)) {
        clearTimeout(timeoutId)
      }
      this.typingUsers = {}
    },
  },
})
