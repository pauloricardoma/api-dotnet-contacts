# MedGroup Contacts API — .NET

API REST para CRUD de contatos, construida com Clean Architecture.

## Stack

- .NET 10 / C#
- Entity Framework Core
- SQL Server
- Swagger (OpenAPI)
- xUnit + Moq (testes)

## Arquitetura

Clean Architecture com 4 camadas:

```
API → Application → Domain
                 → Infrastructure → Domain
```

| Camada           | Responsabilidade                                  |
|------------------|---------------------------------------------------|
| **Domain**       | Entidades, enums e interfaces (sem dependencias)  |
| **Application**  | DTOs, services e validacoes de input               |
| **Infrastructure** | DbContext, migrations e repositorios (EF Core)  |
| **Api**          | Controllers e configuracao da aplicacao            |

```
api-dotnet/
├── Api/
│   ├── Controllers/
│   ├── Middlewares/
│   └── Program.cs
├── Application/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   └── Validators/
├── Domain/
│   ├── Entities/
│   ├── Enums/
│   └── Interfaces/
├── Infrastructure/
│   ├── Data/
│   └── Repositories/
├── Migrations/
└── Tests/
```

### Patterns

- **Repository Pattern** — interface no Domain, implementacao no Infrastructure
- **Dependency Injection** — registrado no `Program.cs` via `AddScoped`
- **DTOs** — request/response separados na camada Application
- **Migrations automaticas** — aplicadas no startup

## Endpoints

| Metodo | Rota                        | Descricao              |
|--------|-----------------------------|------------------------|
| POST   | `/api/contacts`             | Criar contato          |
| GET    | `/api/contacts`             | Listar contatos ativos |
| GET    | `/api/contacts/:id`         | Detalhes do contato    |
| PATCH  | `/api/contacts/:id`         | Editar contato         |
| PATCH  | `/api/contacts/:id/status`  | Ativar/desativar       |
| DELETE | `/api/contacts/:id`         | Excluir contato        |

## Como rodar

### Com Docker (recomendado)

```bash
docker compose up --build
```

A API sobe em `http://localhost:5000` (ou a porta configurada) e o SQL Server em `localhost:1433`.

### Local

1. Suba o SQL Server (ou use o container isolado):

```bash
docker compose up sqlserver -d
```

2. Configure o `.env` (use o `.env.example` como base):

```
DATABASE_URL=Server=localhost,1433;Database=MedGroupDb;User Id=sa;Password=MedGroup@123;TrustServerCertificate=true
```

3. Rode a aplicacao:

```bash
dotnet run
```

A API sobe em `http://localhost:5000` (ou a porta configurada).

### Swagger

Disponivel em `/swagger` quando a aplicacao esta rodando.

## Testes

```bash
cd Tests/api-dotnet.Tests
dotnet test
```

## Variaveis de ambiente

| Variavel       | Descricao                       | Exemplo                                                                                  |
|----------------|---------------------------------|------------------------------------------------------------------------------------------|
| `DATABASE_URL` | Connection string do SQL Server | `Server=localhost,1433;Database=MedGroupDb;User Id=sa;Password=MedGroup@123;TrustServerCertificate=true` |
| `PORT`         | Porta da aplicacao (default: 5000) | `5000`                                                                                |

> O arquivo `.env` esta versionado no repositorio por se tratar de um projeto de teste/desafio tecnico. Em um projeto real, ele deve ser adicionado ao `.gitignore`.
