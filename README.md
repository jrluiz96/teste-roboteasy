# 💬 Real-Time Chat App – Desafio Técnico Full Stack

Aplicação de **Chat em Tempo Real** desenvolvida com **Java 21 / Spring Boot 3** no backend, **Vue.js 3 / Vite** no frontend e **PostgreSQL** como banco de dados relational, totalmente containerizada com **Docker** e **Docker Compose**.

---

## 🚀 Como Rodar a Aplicação Rápidamente (Docker Compose)

### Pré-requisitos:
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) instalado e rodando.

### Passo Único:
Na raiz do projeto, execute o comando:

```bash
docker-compose up --build
```

O Docker irá compilar o backend Java 21, compilar o frontend Vue 3, subir o banco de dados PostgreSQL e conectar todos os serviços automaticamente:

- **Frontend (Vue.js + Nginx)**: `http://localhost:5173` ou `http://localhost`
- **Backend (Spring Boot API)**: `http://localhost:8080/api`
- **WebSocket Endpoint**: `ws://localhost:8080/ws`
- **Banco de Dados PostgreSQL**: `localhost:5432`

---

## 🛠️ Tecnologias Utilizadas

### Backend (Java / Spring Boot)
- **Java 21** & **Spring Boot 3**
- **Spring Security** (Autenticação JWT Stateless)
- **JJWT 0.12.6** (Geração e validação de tokens JWT)
- **Spring WebSocket & STOMP (over SockJS)** (Comunicação em tempo real 1x1 e controle de presença)
- **Spring Data JPA & PostgreSQL** (Persistência de mensagens e usuários)
- **Lombok** & **Jakarta Validation**

### Frontend (Vue.js)
- **Vue.js 3** (Composition API `<script setup>`) & **Vite**
- **Axios** (Consumo da API REST com gerenciamento de token JWT 100% em memória)
- **@stomp/stompjs & SockJS-Client** (Subscrições de presença e mensagens em tempo real)
- **CSS3 Puro (Glassmorphism & Flexbox)**

---

## 📐 Arquitetura & Funcionalidades

### 1. Autenticação & Segurança (JWT)
- **Registro de Usuários** (`POST /api/auth/register`): Cadastra nome, e-mail único e senha (hashing com **BCrypt**). Retorna o token JWT e faz login automático.
- **Login** (`POST /api/auth/login`): Autentica o e-mail e a senha, gerando um token JWT assinado.
- **Segurança em Memória**: O token JWT **não** é armazenado no `localStorage` por segurança (prevenção contra XSS). O estado é mantido em memória e sincronizado via `sessionStorage` durante a navegação.

### 2. Controle de Presença em Tempo Real (WebSocket)
- O backend intercepta conexões e desconexões WebSocket via `SessionConnectedEvent` e `SessionDisconnectEvent`.
- Transmite notificações em tempo real no tópico `/topic/presence`.
- O frontend atualiza dinamicamente as bolinhas de status (**Verde = Online**, **Cinza = Offline**) sem necessidade de recarregar a página.

### 3. Mensagens Privadas (Chat 1x1)
- **Histórico**: Carregado via REST (`GET /api/messages/{contactId}`) ao clicar em um contato.
- **Tempo Real**: Enviadas para `@MessageMapping("/chat.sendMessage")` e entregues na fila privada do destinatário (`/user/queue/messages`).

---

## 🧪 Como Rodar Localmente sem Docker (Desenvolvimento)

### 1. Banco de Dados (PostgreSQL):
Certifique-se de ter um banco PostgreSQL rodando na porta `5432` com as credenciais:
- **Database**: `real-time-chat`
- **Username**: `postgres`
- **Password**: `root`

### 2. Rodar o Backend:
```bash
./mvnw spring-boot:run
```

### 3. Rodar o Frontend:
```bash
cd frontend
npm install
npm run dev
```

Abra o navegador em `http://localhost:5173`.
