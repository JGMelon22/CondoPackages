# CondoPackages — Controle de encomendas do condomínio

Sistema web simples para substituir o caderno físico de encomendas da portaria de um condomínio.

> **Estado atual:** Etapa 1 (Fundação do projeto) **concluída**; próxima: Etapa 2 (PostgreSQL e EF Core). Veja [`docs/PROGRESS.md`](docs/PROGRESS.md).

## Objetivo

Permitir que porteiros e administradores registrem encomendas recebidas, consultem os registros e marquem encomendas como entregues, mantendo um histórico de auditoria das ações relevantes.

O foco é **exclusivamente o controle de encomendas**.

## Escopo atual

Nesta fase existe apenas a estrutura inicial (aplicação MVC padrão + projeto de testes + documentação). Nenhuma funcionalidade de negócio foi implementada ainda.

O escopo completo do MVP (e o que está fora dele) está descrito em [`docs/ROADMAP.md`](docs/ROADMAP.md).

## Tecnologias

| Item | Escolha |
| --- | --- |
| Linguagem / plataforma | C# / .NET 10 (LTS) |
| Aplicação web | ASP.NET Core MVC (Controllers + Views) |
| Interface | Bootstrap do template padrão do MVC |
| Banco de dados *(Etapa 2)* | PostgreSQL + Entity Framework Core |
| Autenticação *(Etapa 3)* | ASP.NET Core Identity com cookies |
| Testes | NUnit |
| Versionamento | Git |
| Hospedagem *(Etapa 10, a avaliar)* | Render |

## Pré-requisitos

- [.NET SDK 10.0](https://dotnet.microsoft.com/download/dotnet/10.0) (qualquer versão `10.0.x`).
- [Git](https://git-scm.com/downloads).
- Um editor de código (VS Code com C# Dev Kit, Visual Studio 2026 ou JetBrains Rider).
- PostgreSQL local — **somente a partir da Etapa 2**; ainda não é necessário.

Verificação:

```bash
dotnet --version        # deve começar com 10.0
dotnet --list-sdks      # deve listar um SDK 10.0.x
git --version
```

## Estrutura do repositório

```text
condo-packages/
├── CondoPackages.slnx
├── README.md
├── docs/
│   ├── ROADMAP.md
│   ├── PROGRESS.md
│   ├── ARCHITECTURE.md
│   ├── DECISIONS.md
│   ├── HANDOFF.md
│   └── checkpoints/
│       └── STEP-01.md
├── src/
│   └── CondoPackages.Web/        # aplicação ASP.NET Core MVC
└── tests/
    └── CondoPackages.Tests/      # testes NUnit
```

## Como executar a aplicação

Na raiz do repositório:

```bash
dotnet run --project src/CondoPackages.Web
```

O terminal mostrará as URLs (por exemplo, `https://localhost:<porta>`). Abra uma delas no navegador. Para parar, pressione `Ctrl+C`.

Se o navegador reclamar do certificado HTTPS de desenvolvimento, execute uma vez:

```bash
dotnet dev-certs https --trust
```

## Como executar os testes

Na raiz do repositório:

```bash
dotnet test
```

## Como configurar o banco

*Será documentado na Etapa 2.*

## Documentação complementar

- [`docs/ROADMAP.md`](docs/ROADMAP.md) — etapas planejadas e critérios de conclusão.
- [`docs/PROGRESS.md`](docs/PROGRESS.md) — progresso real e confirmado.
- [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) — arquitetura atual.
- [`docs/DECISIONS.md`](docs/DECISIONS.md) — registro de decisões técnicas.
- [`docs/HANDOFF.md`](docs/HANDOFF.md) — resumo para retomar o trabalho em uma nova conversa.
- [`docs/checkpoints/`](docs/checkpoints/) — um registro por etapa.
