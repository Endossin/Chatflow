# 💬 ChatFlow

API de chat em tempo real construída com **ASP.NET Core**, **SignalR** e autenticação via **JWT**.

---

## 🚀 Tecnologias

- **Backend:** ASP.NET Core (.NET 10), C#
- **Real-time:** SignalR
- **Autenticação:** JWT Bearer
- **Banco de dados:** SQL Server + Entity Framework Core
- **Segurança:** BCrypt para hash de senhas
- **Frontend:** HTML, CSS e JavaScript puro

---

## ✨ Funcionalidades

- Registro e login de usuários com autenticação JWT
- Chat em tempo real com WebSockets via SignalR
- Suporte a múltiplas salas de chat
- Histórico das últimas 50 mensagens por sala
- Notificação de entrada e saída de usuários
- Senhas protegidas com BCrypt
- Frontend responsivo integrado

---

## 🏗️ Arquitetura

```
ChatFlow/
├── Controllers/        # Endpoints REST (Auth)
├── Hubs/               # ChatHub - SignalR
├── Models/             # Entidades do banco (User, Room, Message)
├── Data/               # AppDbContext - Entity Framework
├── DTOs/               # Objetos de transferência de dados
├── Migrations/         # Migrações do banco de dados
└── wwwroot/            # Frontend estático (index.html)
```

---

## ⚙️ Como rodar localmente

### Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- SQL Server

### Passo a passo

```bash
# Clone o repositório
git clone https://github.com/Endossin/Chatflow.git
cd Chatflow
```

Configure a connection string no `appsettings.json`:
```json
"ConnectionStrings": {
  "Default": "Server=localhost;Database=ChatFlowDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

```bash
# Aplique as migrations
dotnet ef database update

# Rode o projeto
dotnet run
```

Acesse `https://localhost:7244` no navegador.

---

## 🔐 Endpoints da API

| Método | Rota | Descrição |
|--------|------|-----------|
| POST | `/api/auth/register` | Registra um novo usuário |
| POST | `/api/auth/login` | Autentica e retorna o JWT |

### SignalR Hub — `/hubs/chat`

| Método | Parâmetros | Descrição |
|--------|-----------|-----------|
| `JoinRoom` | `roomName` | Entra em uma sala e recebe o histórico |
| `SendMessage` | `roomName, content` | Envia mensagem para a sala |

---

## 📸 Preview

> Registro → Login → Sala de chat em tempo real com histórico de mensagens.

---

## 👨‍💻 Autor

**João Victor Costa Batista**  
[LinkedIn](https://linkedin.com/in/joão-victor) • [GitHub](https://github.com/Endossin)
