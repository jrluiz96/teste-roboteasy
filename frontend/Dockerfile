# Stage 1: Build do frontend Vue 3 com Node.js
FROM node:22-alpine AS builder
WORKDIR /app

# Copia os arquivos de dependências
COPY package.json package-lock.json ./

# Instala as dependências do projeto
RUN npm ci

# Copia o código-fonte do frontend
COPY . .

# Compila o projeto para produção (gera a pasta dist/)
RUN npm run build

# Stage 2: Servidor Web Nginx para servir a aplicação estática
FROM nginx:alpine

# Copia a configuração customizada do Nginx com suporte a SPA e WebSocket Proxy
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Copia os arquivos estáticos compilados do estágio anterior
COPY --from=builder /app/dist /usr/share/nginx/html

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]
