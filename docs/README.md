# CondoPackages — Controle de encomendas do condomínio

Sistema web simples para substituir o caderno físico de encomendas da portaria de um condomínio.

> **Estado atual:** Etapas 1 (Fundação do projeto) e 2 (PostgreSQL e EF Core) **concluídas**. A próxima é a Etapa 3 (Identity e autorização), ainda não iniciada. Veja [`docs/PROGRESS.md`](docs/PROGRESS.md).

## Objetivo

Permitir que porteiros e administradores registrem encomendas recebidas, consultem os registros e marquem encomendas como entregues, mantendo um histórico de auditoria das ações relevantes.

O foco é **exclusivamente o controle de encomendas**.

## Escopo atual

Existem a aplicação MVC padrão, o projeto de testes, a documentação e a **camada de dados inicial** (entidade `Package`, `AppDbContext` e a migração `InitialCreate`), com acesso ao banco validado. Nenhuma funcionalidade de negócio aparece na interface ainda.

O escopo completo do MVP (e o que está fora dele) está descrito em [`docs/ROADMAP.md`](docs/ROADMAP.md).

## Tecnologias

| Item | Escolha |
| --- | --- |
| Linguagem / plataforma | C# / .NET 10 (LTS) |
| Aplicação web | ASP.NET Core MVC (Controllers + Views) |
| Interface | Bootstrap do template padrão do MVC |
| Banco de dados | PostgreSQL (em Docker, no desenvolvimento) + Entity Framework Core |
| Provedor EF Core | Npgsql (`Npgsql.EntityFrameworkCore.PostgreSQL`, linha 10.x) |
| Nomes no banco | snake_case, via `EFCore.NamingConventions` |
| Autenticação *(Etapa 3)* | ASP.NET Core Identity com cookies |
| Testes | NUnit |
| Versionamento | Git |
| Hospedagem *(Etapa 10, a avaliar)* | Render |

## Pré-requisitos

- [.NET SDK 10.0](https://dotnet.microsoft.com/download/dotnet/10.0) (qualquer versão `10.0.x`).
- [Git](https://git-scm.com/downloads).
- [Docker](https://docs.docker.com/get-docker/), para o PostgreSQL local.
- Ferramenta `dotnet-ef` na linha 10.x (instalação abaixo).
- Um editor de código (VS Code com C# Dev Kit, Visual Studio 2026 ou JetBrains Rider).

Verificação:

```bash
dotnet --version        # deve começar com 10.0
dotnet --list-sdks      # deve listar um SDK 10.0.x
git --version
docker --version
dotnet ef --version     # deve começar com 10.
```

## Estrutura do repositório

Estrutura **no disco**:

```text
CondoPackages/                    # raiz do repositório
├── CondoPackages.slnx
├── .gitignore
├── LICENSE
├── README.md
├── docs/
│   ├── ROADMAP.md
│   ├── PROGRESS.md
│   ├── ARCHITECTURE.md
│   ├── DECISIONS.md
│   ├── HANDOFF.md
│   └── checkpoints/
│       ├── STEP-01.md
│       └── STEP-02.md
├── CondoPackages.Web/            # aplicação ASP.NET Core MVC
└── CondoPackages.Tests/          # testes NUnit
```

> **Sobre `src/` e `tests/`:** no `CondoPackages.slnx` (e no Solution Explorer do Rider), os projetos aparecem agrupados em pastas de solução chamadas `src/` e `tests/`. Elas são só um agrupamento lógico e **não existem como diretórios**. Por isso, os caminhos e comandos deste README usam os diretórios reais (`CondoPackages.Web`, `CondoPackages.Tests`). Ver D-003 em [`docs/DECISIONS.md`](docs/DECISIONS.md).

## Como executar a aplicação

Na raiz do repositório:

```bash
dotnet run --project CondoPackages.Web
```

O terminal mostrará as URLs (por exemplo, `https://localhost:<porta>`). Abra uma delas no navegador. Para parar, pressione `Ctrl+C`.

Se o navegador reclamar do certificado HTTPS de desenvolvimento, execute uma vez:

```bash
dotnet dev-certs https --trust
```

A aplicação precisa do banco configurado (próxima seção) e deve rodar no ambiente `Development`, que carrega o User Secrets.

## Como executar os testes

Na raiz do repositório:

```bash
dotnet test
```

## Como configurar o banco

Passos para o ambiente de **desenvolvimento**. Nenhuma senha é gravada no repositório.

**1. PostgreSQL em Docker.** Use um contêiner PostgreSQL existente ou crie um com a imagem oficial (a porta padrão `5432` deve estar publicada no `localhost`):

```bash
docker run --name condo-postgres -e POSTGRES_PASSWORD=<sua-senha> -p 5432:5432 -d postgres
```

Sem volume, os dados somem se o contêiner for removido; no desenvolvimento isso é aceitável, pois as migrações recriam o esquema.

**2. Criar o banco de desenvolvimento:**

```bash
docker exec -it <nome-do-contêiner> psql -U postgres -c "CREATE DATABASE condopackages_dev;"
```

**3. Guardar a string de conexão no User Secrets** (na pasta `CondoPackages.Web`). O valor fica fora do repositório:

```bash
cd CondoPackages.Web
dotnet user-secrets init
dotnet user-secrets set 'ConnectionStrings:Default' 'Host=localhost;Port=5432;Database=condopackages_dev;Username=postgres;Password=<sua-senha>'
```

O `UserSecretsId` já está no `CondoPackages.Web.csproj`; em um clone novo, o `init` só é necessário se esse identificador não existir. O User Secrets só é carregado no ambiente `Development` e **não é um cofre**: o arquivo fica em texto puro na sua máquina. Em produção, a configuração virá de variáveis de ambiente (Etapa 10).

**4. Instalar a ferramenta `dotnet-ef`** (uma vez):

```bash
dotnet tool install --global dotnet-ef --version "10.*"
```

**5. Aplicar as migrações** (na pasta `CondoPackages.Web`):

```bash
dotnet ef database update
```

Isso cria a tabela `packages` e a tabela de histórico de migrações do EF Core.

**6. Conferir que o modelo e a migração estão sincronizados** (opcional; na raiz do repositório):

```bash
dotnet ef migrations has-pending-model-changes --project CondoPackages.Web
```

O esperado é a mensagem de que nenhuma mudança foi feita no modelo desde a última migração.

Observações:
- O usuário `postgres` (superusuário) é aceitável **só no desenvolvimento local**. Produção deve usar um usuário limitado (ver D-011 em `docs/DECISIONS.md`).
- Os nomes de tabelas e colunas usam snake_case (D-009). Decidir isso antes da primeira migração evitou uma migração de renomeação.

## Documentação complementar

- [`docs/ROADMAP.md`](docs/ROADMAP.md) — etapas planejadas e critérios de conclusão.
- [`docs/PROGRESS.md`](docs/PROGRESS.md) — progresso real e confirmado.
- [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) — arquitetura atual.
- [`docs/DECISIONS.md`](docs/DECISIONS.md) — registro de decisões técnicas.
- [`docs/HANDOFF.md`](docs/HANDOFF.md) — resumo para retomar o trabalho em uma nova conversa.
- [`docs/checkpoints/`](docs/checkpoints/) — um registro por etapa.
