# RoboteasyChat

![CI](https://github.com/jrluiz96/teste-roboteasy/actions/workflows/ci.yml/badge.svg)

Chat em tempo real com autenticação de usuários, listagem de usuários disponíveis e troca de mensagens, desenvolvido para o desafio técnico de Desenvolvedor Full Stack.

## Stack

| Camada | Tecnologia |
| --- | --- |
| Backend | C# / .NET 10 (ASP.NET Core Web API + SignalR) |
| Padrões | CQRS (MediatR), FluentValidation, EF Core |
| Banco de dados | SQL Server |
| Autenticação | JWT (Bearer) |
| Tempo real | SignalR (WebSockets) |
| Frontend | Vue 3 + Vuetify 3, Pinia, Vue Router, Axios |
| Containerização | Docker / docker-compose |

## Arquitetura do backend

O backend segue Clean Architecture em 4 projetos, no mesmo espírito do projeto de referência usado como base (separação Domain / Application / Infrastructure / Api, CQRS com MediatR e pipeline de validação com FluentValidation), porém dimensionado para o escopo deste desafio (um único `DbContext`, sem barramento de eventos externo):

```
backend/
├── src/
│   ├── RoboteasyChat.Domain          # Entidades (User, Message)
│   ├── RoboteasyChat.Application     # Commands/Queries (MediatR), Validators, DTOs, interfaces
│   ├── RoboteasyChat.Infrastructure  # EF Core (DbContext, migrations), JWT, hashing, SignalR
│   └── RoboteasyChat.Api             # Controllers, ChatHub, Program.cs (composition root)
└── tests/
    ├── RoboteasyChat.Domain.UnitTests           # Regras da entidade (User, Message), sem infra
    ├── RoboteasyChat.Application.UnitTests      # Validators (FluentValidation) + pipeline de validação, sem banco
    ├── RoboteasyChat.Application.IntegrationTests  # Testes ponta a ponta via HTTP real
    └── RoboteasyChat.Tests.Utils                # WebApplicationFactory + Testcontainers + cliente Refit compartilhados
```

- **CQRS com MediatR**: cada caso de uso é um `IRequest<ResponseBase>` com seu `Handler`. Um `ValidationBehavior` (pipeline behavior do MediatR) executa os validadores do FluentValidation antes do handler e retorna `422 Unprocessable Entity` automaticamente quando a validação falha — os handlers nunca precisam validar entrada manualmente.
- **Envelope de resposta**: `ResponseBase` (e subtipos `CreatedResponse<T>`, `OkResponse<T>`, `UnauthorizedResponse`, `UnprocessableResponse`) desacopla o resultado de negócio do código HTTP. O `BaseController.CustomResponse` mapeia cada tipo para o status HTTP correspondente.
- **EF Core**: `ChatDbContext` com `IEntityTypeConfiguration<T>` por entidade; migrations aplicadas automaticamente na subida da aplicação (`Database.MigrateAsync()`), seguidas de um seed de usuários de teste.
- **Tempo real**: em vez de expor WebSockets "puros", foi usado **SignalR** (que roda sobre WebSockets quando disponível) — é a forma idiomática do ecossistema .NET de implementar o requisito, com reconexão automática já resolvida no cliente. Ao enviar uma mensagem (`SendMessageCommandHandler`), o evento de integração é publicado via `IChatNotifier` → `SignalRChatNotifier`, que notifica o grupo (por `userId`) do remetente e do destinatário no hub `/hubs/chat`.
- **Listagem de usuários sempre atualizada**: cadastro, login e logout (`RegisterUserCommandHandler`, `LoginCommandHandler`, `LogoutCommandHandler`) disparam `IChatNotifier.NotifyUsersChangedAsync`, que faz um broadcast `UsersChanged` para todos os clientes conectados no hub. O frontend escuta esse evento e revalida `GET /api/users` automaticamente — sem polling e sem precisar que o usuário aperte "atualizar" para ver alguém novo online/offline.
- **Identidade sempre vem do token**: os endpoints de mensagem não recebem mais `senderUserId` — nem no comando, nem na rota. O remetente é sempre o usuário autenticado, resolvido a partir do JWT via `ICurrentUserService` dentro do handler (`SendMessageCommand`/`GetConversationQuery`). A rota original do desafio (`api/users/{senderUserId}/message/{recipientUserId}`) foi simplificada para `api/users/message/{recipientUserId}`, já que aquele segmento nunca era usado para nada — mantê-lo na URL só criava a falsa impressão de que o cliente poderia "escolher" o remetente.
- **`GlobalUsings.cs`**: cada projeto tem os `using` mais recorrentes centralizados em um único arquivo (ex.: `MediatR`, `Microsoft.EntityFrameworkCore`, `RoboteasyChat.Application.Common.*`), evitando repetição em cada arquivo. As migrations do EF Core ficam de fora dessa limpeza (são geradas automaticamente e seriam reescritas a cada `dotnet ef migrations add`).

## Contrato da API

| Método | Rota | Auth | Descrição |
| --- | --- | --- | --- |
| POST | `/api/users` | não | Cadastro de usuário. Body: `{ name, login, password, logged }` → `201` / `422` |
| POST | `/api/login` | não | Login. Body: `{ login, password }` → `200 { expires_in, token_type, access_token }` / `401` |
| POST | `/api/logout` | sim | Desloga o usuário autenticado → `200` / `401` |
| GET | `/api/users` | sim | Lista os demais usuários cadastrados (com status online/offline) |
| POST | `/api/users/message/{recipientUserId}` | sim | Envia mensagem para `recipientUserId`. O remetente é sempre o usuário autenticado. Body: `{ message }` → `201` / `401` / `422` |
| GET | `/api/users/message/{recipientUserId}` | sim | Histórico de mensagens entre o usuário autenticado e `recipientUserId` |

WebSocket (SignalR): conecte em `/hubs/chat?access_token={jwt}` e escute o evento `ReceiveMessage`.

> O Swagger fica disponível em `/swagger` quando a API está no ar.

### Decisões de contrato

- `POST /api/users` aceita o campo `logged` do contrato, mas por regra de negócio um usuário recém-cadastrado só é marcado como logado de fato através do `/api/login`.
- Os endpoints de mensagem não recebem `senderUserId` (nem na URL, nem no body) — o remetente é sempre o usuário autenticado pelo token, então não existe a possibilidade de um usuário enviar mensagens em nome de outro.
- Nenhum campo de nome/login/senha aceita `null` ou string vazia (validado via FluentValidation, retornando `422` com a lista de erros).

## Como rodar com Docker (recomendado)

Pré-requisitos: Docker Desktop instalado e em execução.

```bash
docker-compose up --build
```

Isso sobe 3 serviços:

- `sqlserver` — SQL Server 2022, porta `1433`
- `backend` — API .NET, porta `5017` (aplica as migrations e faz o seed do banco automaticamente ao iniciar)
- `frontend` — Vue.js servido via Nginx, porta `8080` (o Nginx faz proxy de `/api` e `/hubs` para o backend, evitando problemas de CORS)

Acesse **http://localhost:8080**.

Para derrubar os containers e remover o volume do banco:

```bash
docker-compose down -v
```

### Usuários de teste (seed)

Todos com senha `1234`:

| Login | Nome |
| --- | --- |
| `admin` | Administrador |
| `maria` | Maria Silva |
| `joao` | Joao Souza |

## Como rodar localmente sem Docker

### Backend

Pré-requisitos: .NET 10 SDK e um SQL Server acessível (pode subir só o banco via `docker-compose up sqlserver`).

```bash
cd backend
dotnet restore
dotnet run --project src/RoboteasyChat.Api
```

A API sobe em `http://localhost:5017` (ver `appsettings.json` para a connection string usada em desenvolvimento).

### Frontend

Pré-requisitos: Node.js 20+.

```bash
cd frontend
npm install
npm run dev
```

A aplicação sobe em `http://localhost:5173` e o Vite já está configurado para fazer proxy de `/api` e `/hubs` para `http://localhost:5017` (veja `vite.config.js`).

## Testes

```bash
cd backend
dotnet test
```

Pré-requisito: Docker em execução (os testes de integração sobem um container real de SQL Server via **Testcontainers**).

- **`RoboteasyChat.Domain.UnitTests`**: regras da entidade (`User.MarkAsLogged`, `Message.MarkAsRead`, etc.), sem nenhuma dependência de infraestrutura.
- **`RoboteasyChat.Application.UnitTests`**: validadores do FluentValidation e o `ValidationBehavior` do pipeline do MediatR — testes puros, sem banco de dados.
- **`RoboteasyChat.Application.IntegrationTests`**: testes ponta a ponta contra a API real. Uma `RoboteasyChatApiFactory` (`WebApplicationFactory<Program>`) sobe a aplicação inteira (incluindo migrations e seed) apontando para um SQL Server descartável criado pelo Testcontainers a cada execução; as chamadas são feitas por um cliente tipado gerado com **Refit** (`IRoboteasyChatApiClient`), batendo nos endpoints HTTP de verdade — sem mockar `DbContext` nem handlers.
- **`RoboteasyChat.Tests.Utils`**: infraestrutura compartilhada pelos testes de integração (a fábrica acima, os DTOs/contratos do Refit, um `TestUserFactory` para registrar+logar um usuário de teste em uma chamada).

O container do SQL Server é compartilhado entre todas as classes de teste da mesma coleção (`ICollectionFixture`), então ele sobe uma única vez por execução — cada teste usa logins aleatórios para não colidir com dados de outros testes.

### E2E (Playwright)

```bash
docker-compose up --build -d --wait   # sobe a stack inteira e espera os 3 serviços ficarem saudáveis
cd e2e
npm install
npx playwright install chromium       # só na primeira vez
npm test
```

`e2e/` é um projeto Playwright independente (não faz parte do `frontend/`, já que testa o sistema como um todo — front, back e banco juntos) usando o test runner oficial (`@playwright/test`), com seletores estáveis via atributos `data-testid` no frontend em vez de texto/CSS frágil. Os cenários cobrem exatamente os fluxos validados manualmente durante o desenvolvimento: cadastro/login/logout, guarda de rotas, listagem de usuários atualizando ao vivo, mensagens em tempo real, indicador de mensagem não lida, confirmação de leitura (✓✓) e indicador de "digitando..." — sempre com dois navegadores/usuários simultâneos de verdade, não simulados.

## Estrutura do frontend

```
frontend/src/
├── views/         # LoginView, RegisterView, ChatView (usuários + conversa em um layout só)
├── components/    # TopBar, ConversationPanel, MessageBubble, MessageInput
├── stores/        # auth (Pinia) e chat (Pinia)
├── services/      # http (Axios + interceptor JWT), signalr, jwt (decode)
└── router/        # rotas + guarda de autenticação
```

- `ChatView` implementa um layout dividido (estilo WhatsApp Web): painel esquerdo com a listagem de usuários disponíveis, painel direito com a conversa ativa (`ConversationPanel`). A rota é `/chat/:userId?` — o parâmetro é opcional, então `/chat` mostra só a lista com um estado vazio à direita, e `/chat/:userId` abre a conversa correspondente sem navegar para outra tela.
- O token JWT é decodificado no cliente para extrair `id`/`login`/`name` do usuário autenticado (o endpoint de login retorna apenas o token, conforme o contrato).
- Ao efetuar login, a store de autenticação abre a conexão SignalR; mensagens recebidas em tempo real são adicionadas à conversa correspondente sem precisar recarregar a tela.
- **Indicador de mensagens não lidas**: o nome do usuário fica em negrito na lista quando há mensagens pendentes de leitura. O estado é persistido no backend (`Message.ReadAt`, marcado como lido quando a conversa é aberta via `GET /api/users/message/{recipientUserId}`) e devolvido em `GET /api/users` (`hasUnreadMessages`) — por isso mensagens recebidas enquanto o usuário estava offline também aparecem em negrito assim que ele loga, e não só as que chegam via WebSocket durante a sessão atual.

## Funcionalidades extras

Além do escopo original do desafio:

- **Confirmação de leitura por mensagem (✓✓)**: cada mensagem enviada mostra um único check (enviada) ou check duplo azul (lida), no estilo WhatsApp. As mensagens são marcadas como lidas em dois momentos — ao abrir a conversa (`GET /api/users/message/{recipientUserId}`) e, se a conversa já estiver aberta quando a mensagem chega, imediatamente via o método `MarkAsRead` do hub do SignalR (sem precisar sair e voltar da tela). Os dois caminhos usam o mesmo `MarkMessagesAsReadCommand` e notificam o remetente em tempo real (evento `MessagesRead`) — o check muda sozinho, sem o remetente precisar recarregar a tela.
- **Indicador de "digitando..."**: ao digitar, o cliente invoca o método `Typing` diretamente no hub do SignalR (`ChatHub.Typing`), que repassa o evento `UserTyping` só para o destinatário. O indicador some sozinho depois de alguns segundos sem digitação.
- **Emojis no chat**: seletor de emojis embutido no campo de mensagem (`EmojiPicker.vue`), sem depender de bibliotecas externas pesadas.
- **Healthcheck**: `GET /health` (via `Microsoft.Extensions.Diagnostics.HealthChecks`, checando a conexão com o `ChatDbContext`) é usado pelo `docker-compose` para só subir o frontend depois que o backend estiver realmente pronto para receber requisições. O frontend também tem healthcheck próprio (`wget` no Nginx), então `docker compose up --wait` só libera quando a stack inteira está de pé — é o que o CI usa antes de rodar os testes E2E.
- **Logging estruturado**: Serilog no lugar do logger padrão do ASP.NET Core, com `UseSerilogRequestLogging()` registrando cada requisição HTTP (método, rota, status, tempo de resposta) de forma consistente.
- **Testes E2E com Playwright**: suíte independente em `e2e/` cobrindo os fluxos completos (auth, mensagens em tempo real, confirmação de leitura, "digitando...") com múltiplos navegadores reais — veja a seção [Testes](#testes).
- **CI**: workflow do GitHub Actions (`.github/workflows/ci.yml`) com 3 jobs — build+teste do backend (incluindo os testes de integração com Testcontainers), build do frontend, e a suíte E2E completa (sobe a stack via `docker-compose` e roda o Playwright contra ela) — tudo a cada push/PR.
