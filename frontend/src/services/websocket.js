import { Client } from '@stomp/stompjs'
import SockJS from 'sockjs-client'

class WebSocketService {
  constructor() {
    this.stompClient = null
    this.isConnected = false
  }

  /**
   * Conecta ao servidor WebSocket Spring Boot via STOMP e SockJS
   * @param {string} token - Token JWT autenticado
   * @param {function} onConnectCallback - Callback executado ao conectar
   * @param {function} onErrorCallback - Callback em caso de erro
   */
  connect(token, onConnectCallback, onErrorCallback) {
    if (this.stompClient && this.stompClient.active) {
      return
    }

    this.stompClient = new Client({
      // Conecta ao endpoint /ws registrado no Spring WebSocketConfig
      webSocketFactory: () => new SockJS('http://localhost:8080/ws'),
      connectHeaders: {
        Authorization: `Bearer ${token}`
      },
      debug: function (str) {
        console.log('[STOMP Debug]:', str)
      },
      reconnectDelay: 5000, // Tenta reconectar a cada 5s se cair
      heartbeatIncoming: 4000,
      heartbeatOutgoing: 4000
    })

    this.stompClient.onConnect = (frame) => {
      this.isConnected = true
      console.log('✅ STOMP Conectado com Sucesso:', frame)
      if (onConnectCallback) onConnectCallback(frame)
    }

    this.stompClient.onStompError = (frame) => {
      console.error('❌ Erro STOMP:', frame.headers['message'])
      if (onErrorCallback) onErrorCallback(frame)
    }

    this.stompClient.activate()
  }

  /**
   * Inscreve-se em um tópico ou fila (ex: /topic/presence ou /user/queue/messages)
   */
  subscribe(destination, callback) {
    if (!this.stompClient || !this.isConnected) {
      console.warn('Tentativa de subscrição sem conexão STOMP ativa')
      return null
    }

    return this.stompClient.subscribe(destination, (message) => {
      try {
        const payload = JSON.parse(message.body)
        callback(payload)
      } catch (e) {
        callback(message.body)
      }
    })
  }

  /**
   * Envia uma mensagem para um destino STOMP (/app/chat.sendMessage)
   */
  sendMessage(destination, body) {
    if (!this.stompClient || !this.isConnected) {
      console.error('Não é possível enviar mensagem: STOMP não conectado')
      return
    }

    this.stompClient.publish({
      destination: destination,
      body: JSON.stringify(body)
    })
  }

  /**
   * Desconecta o cliente STOMP
   */
  disconnect() {
    if (this.stompClient) {
      this.stompClient.deactivate()
      this.isConnected = false
      console.log('🔌 STOMP Desconectado')
    }
  }
}

export default new WebSocketService()
