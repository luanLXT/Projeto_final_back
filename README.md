# TaskFlow – Sistema de Gerenciamento de Tarefas

Aplicação web com API REST para organizar tarefas pessoais e de estudo. Cada pessoa cria a própria
conta, faz login e gerencia **somente as próprias** tarefas: com prioridade, prazo, status,
categorias e um painel que mostra o que está pendente, em andamento, concluído e atrasado.

Projeto Final da disciplina. Os requisitos de negócio (RB01–RB12) e as regras (RN01–RN15) estão em
[`docs/BRD – Sistema de Gerenciamento de Tarefas.md`](docs/).

---

## Sumário

- [Funcionalidades](#funcionalidades)
- [Tecnologias](#tecnologias)
- [Arquitetura](#arquitetura)
- [Pré-requisitos](#pré-requisitos)
- [Como rodar](#como-rodar)
- [Como rodar os testes](#como-rodar-os-testes)
- [Endpoints da API](#endpoints-da-api)
- [Tratamento de erros](#tratamento-de-erros)
- [Onde cada regra de negócio está no código](#onde-cada-regra-de-negócio-está-no-código)
- [Decisões de projeto](#decisões-de-projeto)

---

## Funcionalidades

- Cadastro e login com senha protegida por **hash BCrypt** e token **JWT** de 1 hora
- **Bloqueio da conta por 15 minutos** após 5 senhas erradas seguidas
- CRUD completo de **tarefas**: título, descrição, prioridade (Baixa/Média/Alta), vencimento e categoria
- **Status** Pendente → Em andamento → Concluída, com reabertura e registro da data de conclusão
- Identificação automática de tarefas **atrasadas**
- **Filtros** por status, prioridade, categoria e atrasadas; **ordenação** por vencimento, prioridade ou criação
- **Categorias** do usuário (Faculdade, Trabalho, Pessoal…)
- **Painel de resumo** com totais por status e atrasadas
- **Perfil**: consulta e edição de nome, e-mail e senha
- Telas em HTML, CSS e JavaScript puro, servidas pela própria API
- Documentação interativa no **Swagger**, com exemplos e botão **Authorize**

## Tecnologias

| Camada | Tecnologia |
| --- | --- |
| Linguagem e plataforma | C# 14 / **.NET 10 (LTS)** |
| API | ASP.NET Core Web API (controllers) |
| Banco de dados | **PostgreSQL 17** em container **Docker** |
| ORM | **Entity Framework Core 10** + Npgsql, com migrations |
| Autenticação | **JWT** (Microsoft.AspNetCore.Authentication.JwtBearer) + **BCrypt** (BCrypt.Net-Next) |
| Validação | **FluentValidation** |
| Documentação | **Swagger** (Swashbuckle) com comentários XML |
| Testes | **xUnit**, **NSubstitute**, **FluentAssertions** e SQLite em memória |
| Front-end | HTML, CSS e JavaScript puro (sem frameworks) |

## Arquitetura

O projeto segue a **Clean Architecture**: as regras de negócio ficam no centro e não dependem de
banco, framework web ou bibliotecas externas.

```
            ┌──────────────────────────────────────────┐
            │  TaskFlow.API                            │  Controllers, middleware de erros,
            │  (entrada HTTP + front-end em wwwroot)   │  Swagger, Program.cs
            └───────────────┬──────────────────────────┘
                            │ usa
            ┌───────────────▼──────────────────────────┐
            │  TaskFlow.Application                    │  Serviços (casos de uso), DTOs,
            │  (o que o sistema faz)                   │  interfaces, validações
            └───────────────┬──────────────────────────┘
                            │ usa
            ┌───────────────▼──────────────────────────┐
            │  TaskFlow.Domain                         │  Entidades, enums, regras
            │  (as regras do negócio)                  │  (IsAtrasada, AlterarStatus…), exceções
            └──────────────────────────────────────────┘
                            ▲
                            │ implementa as interfaces da Application
            ┌───────────────┴──────────────────────────┐
            │  TaskFlow.Infrastructure                 │  DbContext, migrations, repositórios,
            │  (detalhes técnicos)                     │  JWT, BCrypt, seed de demonstração
            └──────────────────────────────────────────┘
```

**Fluxo de uma requisição** (ex.: criar tarefa):
`TarefasController` → `TarefaService` (valida com FluentValidation e verifica a categoria) →
`Tarefa` (a entidade aplica RN07, RN08 e RN09) → `TarefaRepository` (EF Core) → PostgreSQL.
Se algo der errado, uma exceção de domínio sobe até o `ExceptionHandlingMiddleware`, que responde com
o código HTTP certo. Os controllers não têm lógica de negócio: só recebem a requisição e chamam o serviço.

### Estrutura de pastas

```
├── docs/                          BRD do projeto
├── src/
│   ├── TaskFlow.Domain/           Entities/, Enums/, Exceptions/
│   ├── TaskFlow.Application/      DTOs/, Interfaces/, Services/, Validators/
│   ├── TaskFlow.Infrastructure/   Persistence/ (DbContext, Configurations, Migrations, Seed),
│   │                              Repositories/, Security/ (JWT, BCrypt), Services/
│   └── TaskFlow.API/              Controllers/, Middleware/, Swagger/, Security/, wwwroot/
├── tests/TaskFlow.Tests/          Domain/, Application/, Integracao/, API/
├── docker-compose.yml             PostgreSQL (porta 5433) + API (porta 8080)
├── Dockerfile                     Imagem da API
├── .env.example                   Modelo das variáveis secretas
└── TaskFlow.slnx                  Solution
```

## Pré-requisitos

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (com Docker Compose)
- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0): só é necessário para rodar a API fora do Docker e para os testes
- Git

> O PostgreSQL do Docker usa a porta **5433** da máquina, para não conflitar com um PostgreSQL local na 5432.

## Como rodar

### 1. Clonar o repositório

```bash
git clone https://github.com/luanLXT/Projeto_final_back.git
cd Projeto_final_back
```

### 2. Criar o arquivo `.env` com as senhas

O `.env` guarda a senha do banco e a chave do JWT. Ele **não vai para o Git**.

```powershell
Copy-Item .env.example .env      # Windows (PowerShell)
```
```bash
cp .env.example .env             # Linux / macOS
```

Abra o `.env` e troque `POSTGRES_PASSWORD` e `JWT_KEY` (a chave precisa ter pelo menos 32 caracteres).

### Opção A: tudo no Docker (mais simples)

```bash
docker compose up -d --build
```

Pronto! Na primeira execução, a API cria as tabelas (migrations) e o usuário de demonstração.

| O quê | Endereço |
| --- | --- |
| Aplicação (telas) | http://localhost:8080 |
| Swagger | http://localhost:8080/swagger |

Para parar: `docker compose down` (os dados continuam no volume). Para apagar também os dados: `docker compose down -v`.

### Opção B: banco no Docker e API com `dotnet run` (para desenvolver)

1. Suba só o banco:
   ```bash
   docker compose up -d db
   ```
2. Crie a configuração local da API a partir do modelo e coloque **a mesma senha** do `.env` e uma chave JWT:
   ```powershell
   Copy-Item src/TaskFlow.API/appsettings.Development.example.json src/TaskFlow.API/appsettings.Development.json
   ```
3. Rode a API:
   ```bash
   dotnet run --project src/TaskFlow.API --launch-profile http
   ```

| O quê | Endereço |
| --- | --- |
| Aplicação (telas) | http://localhost:5080 |
| Swagger | http://localhost:5080/swagger |

### Usuário de demonstração

| E-mail | Senha |
| --- | --- |
| `demo@taskflow.com` | `Demo1234` |

Ele já vem com 3 categorias e 6 tarefas em status variados, incluindo **uma atrasada**.

### Testando pelo Swagger

1. Abra o Swagger e execute `POST /api/auth/login` (o exemplo já vem com o usuário demo).
2. Copie o valor de `token` da resposta.
3. Clique em **Authorize**, cole o token e confirme.
4. Agora os endpoints com cadeado funcionam.

### Migrations (para quem for alterar o banco)

```bash
dotnet tool restore
dotnet ef migrations add NomeDaMigration -p src/TaskFlow.Infrastructure -s src/TaskFlow.API -o Persistence/Migrations
```

As migrations são aplicadas automaticamente quando a API inicia.

## Como rodar os testes

```bash
dotnet test
```

Os testes **não precisam do Docker**: os testes de integração usam SQLite em memória, com o mesmo
DbContext e os mesmos repositórios da aplicação. São **50 testes**, entre eles:

| Regra | Teste |
| --- | --- |
| RN03 | A senha é salva como hash BCrypt, nunca em texto puro |
| RN01 | E-mail já cadastrado é rejeitado com conflito |
| RN02 | Senha precisa de 8+ caracteres, com letra e número |
| RN04 | Após 5 logins errados a conta fica bloqueada, mesmo com a senha certa, e libera depois de 15 min |
| RN08 | Nova tarefa começa Pendente e, sem prioridade, é Média |
| RN09 | Vencimento anterior a hoje é rejeitado na criação |
| RN10/RN11 | Transições de status válidas e inválidas; data de conclusão registrada |
| RN12 | Cálculo de atrasada; filtro de atrasadas e resumo do painel |
| RN13 | Tarefa concluída não pode ser editada (e pode depois de reaberta) |
| RN06 | Um usuário não vê, edita, muda status nem exclui a tarefa de outro; nem usa a categoria de outro |
| RN15 | Categoria com tarefas não pode ser excluída; nome duplicado é rejeitado |
| Erros | Cada exceção vira o código HTTP certo e o 500 não expõe detalhes internos |

Para ver o nome de cada teste: `dotnet test --logger "console;verbosity=normal"`.

## Endpoints da API

Todos, exceto `register` e `login`, exigem o cabeçalho `Authorization: Bearer <token>`.

### Autenticação

| Método | Rota | Descrição |
| --- | --- | --- |
| POST | `/api/auth/register` | Cria uma conta (RN01–RN03) |
| POST | `/api/auth/login` | Faz login e devolve o token JWT (RN04, RN05) |

### Perfil

| Método | Rota | Descrição |
| --- | --- | --- |
| GET | `/api/usuarios/me` | Dados do usuário logado |
| PUT | `/api/usuarios/me` | Atualiza nome, e-mail e, opcionalmente, a senha |

### Tarefas

| Método | Rota | Descrição |
| --- | --- | --- |
| GET | `/api/tarefas` | Lista com filtros e ordenação (veja abaixo) |
| GET | `/api/tarefas/{id}` | Detalhe de uma tarefa |
| POST | `/api/tarefas` | Cria uma tarefa |
| PUT | `/api/tarefas/{id}` | Edita uma tarefa (não concluída) |
| PATCH | `/api/tarefas/{id}/status` | Muda o status (`{ "status": "EmAndamento" }`) |
| DELETE | `/api/tarefas/{id}` | Exclui definitivamente |

Parâmetros de `GET /api/tarefas` (todos opcionais):

| Parâmetro | Valores |
| --- | --- |
| `status` | `Pendente`, `EmAndamento`, `Concluida` |
| `prioridade` | `Baixa`, `Media`, `Alta` |
| `categoriaId` | id da categoria |
| `atrasadas` | `true` ou `false` |
| `ordenarPor` | `Vencimento` (padrão), `Prioridade`, `Criacao` |
| `direcao` | `Asc` (padrão), `Desc` |

Exemplo: `GET /api/tarefas?status=Pendente&ordenarPor=Prioridade&direcao=Desc`

### Categorias

| Método | Rota | Descrição |
| --- | --- | --- |
| GET | `/api/categorias` | Lista com a quantidade de tarefas de cada uma |
| GET | `/api/categorias/{id}` | Detalhe de uma categoria |
| POST | `/api/categorias` | Cria uma categoria |
| PUT | `/api/categorias/{id}` | Renomeia |
| DELETE | `/api/categorias/{id}` | Exclui (somente se não tiver tarefas) |

### Painel

| Método | Rota | Descrição |
| --- | --- | --- |
| GET | `/api/dashboard/resumo` | `{ total, pendentes, emAndamento, concluidas, atrasadas }` |

## Tratamento de erros

Todos os erros seguem o padrão **ProblemDetails** (RFC 9457), com `status`, `title`, `detail` e `traceId`:

```json
{
  "title": "Dados inválidos",
  "status": 400,
  "detail": "Um ou mais campos não passaram na validação.",
  "errors": { "titulo": ["O título deve ter entre 3 e 100 caracteres."] },
  "traceId": "0HNQIE8ALPOVS:00000001"
}
```

| Código | Quando |
| --- | --- |
| 400 | Dados inválidos (FluentValidation, JSON malformado) ou regra de negócio violada (RN09, RN10, RN13) |
| 401 | Token ausente, inválido ou expirado; e-mail ou senha incorretos |
| 403 | Reservado para negação de autorização (também em ProblemDetails). Nenhuma rota atual o usa, porque dados de outro usuário respondem 404 |
| 404 | Recurso inexistente **ou de outro usuário** (RN06) |
| 409 | E-mail já cadastrado, categoria com nome repetido ou categoria com tarefas |
| 423 | Conta bloqueada por 15 minutos (RN04), com o campo `bloqueadoAteUtc` |
| 500 | Erro inesperado: a mensagem é genérica e o detalhe fica só no log |

## Onde cada regra de negócio está no código

| Regra | Onde |
| --- | --- |
| RN01 E-mail único | `AuthService.RegistrarAsync`, `UsuarioService` e índice único em `UsuarioConfiguration` |
| RN02 Senha forte | `RegrasComuns.SenhaForte` (Validators) |
| RN03 Hash da senha | `BCryptPasswordHasher` |
| RN04 Bloqueio após 5 erros | `Usuario.RegistrarFalhaLogin` e `AuthService.LoginAsync` |
| RN05 Token de 1 hora | `JwtTokenService` e `ClockSkew = 0` em `Infrastructure/DependencyInjection.cs` |
| RN06 Só os próprios dados | Repositórios sempre filtram por `UsuarioId`; serviços usam `IUsuarioAtual` |
| RN07 Título e descrição | `Tarefa.DefinirDados` e `TarefaRequestValidators` |
| RN08 Pendente e Média por padrão | Construtor de `Tarefa` |
| RN09 Vencimento não no passado | Construtor de `Tarefa` e `CriarTarefaRequestValidator` |
| RN10 Ordem dos status | `Tarefa.AlterarStatus` |
| RN11 Data de conclusão | `Tarefa.Concluir` |
| RN12 Atrasada | `Tarefa.IsAtrasada` e `TarefaRepository.EstaAtrasada` (versão em SQL) |
| RN13 Concluída não edita | `Tarefa.Editar` |
| RN14 Confirmação ao excluir | Janela de confirmação em `wwwroot/js/app.js` |
| RN15 Categoria única e protegida | `CategoriaService` e `DeleteBehavior.Restrict` em `TarefaConfiguration` |

## Decisões de projeto

- **RN10:** as únicas mudanças de status aceitas são Pendente → Em andamento, Em andamento → Concluída
  e Concluída → Pendente (reabrir). Pular etapas ou voltar de outra forma responde 400.
- **"Hoje" no fuso do Brasil:** a data de hoje (usada em RN09 e RN12) é calculada no fuso
  `America/Sao_Paulo` (configurável em `App:FusoHorario`), e não em UTC. Assim, uma tarefa criada às
  22h não é rejeitada como se já fosse o dia seguinte.
- **Vencimento sem horário:** é guardado como data (`DateOnly`). A tarefa fica atrasada a partir do dia seguinte ao vencimento.
- **Tarefa de outro usuário responde 404, e não 403:** assim a API nem confirma que o id existe.
- **Segredos fora do Git:** a senha do banco e a chave do JWT ficam em `.env` e
  `appsettings.Development.json`, ambos ignorados. O repositório guarda apenas os modelos `.example`.
- **Enums como texto:** no JSON e no banco aparecem `"Pendente"` e `"Alta"`, e não números. Fica mais fácil de ler e depurar.
