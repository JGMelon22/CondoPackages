# Arquitetura

_Última atualização: Etapa 2 em andamento, Passos 2.1 a 2.5 feitos (02/11/2026)._

> Este documento descreve somente o que **existe**. Itens planejados aparecem separados, como proposta.

## Visão geral

Aplicação web **monolítica** em ASP.NET Core MVC (Controllers + Views). Uma única aplicação cuida das páginas, do processamento das requisições e do acesso ao banco.

```text
Navegador ──HTTP(S)──▶ CondoPackages.Web (ASP.NET Core MVC)
                         ├── Controllers   → recebem requisições
                         ├── Views (Razor) → renderizam HTML (Bootstrap)
                         ├── Models/       → Package, PackageStatus (e ErrorViewModel do template)
                         ├── Data/         → AppDbContext
                         ├── Migrations/   → InitialCreate e snapshot do modelo
                         └── wwwroot       → CSS/JS estáticos
                                  │  EF Core + Npgsql
                                  ▼
                         PostgreSQL (contêiner Docker, no desenvolvimento)
```

## Projetos

| Projeto | Caminho (segundo a decisão D-003) | Responsabilidade |
| --- | --- | --- |
| `CondoPackages.Web` | `src/CondoPackages.Web` | Aplicação MVC: controllers, views, dados, configuração, arquivos estáticos. |
| `CondoPackages.Tests` | `tests/CondoPackages.Tests` | Testes automatizados com NUnit. Referencia o projeto Web. |

A solução (`CondoPackages.slnx`) agrupa os dois projetos.

> **Divergência não resolvida:** o log de build da Etapa 2 mostrou os dois projetos em `CondoPackages.Web/` e `CondoPackages.Tests/` **na raiz** do repositório local, não em `src/` e `tests/`. Confirmar com `ls` e corrigir este documento ou mover os projetos (ver `PROGRESS.md`).

## Estado atual do código

- Estrutura gerada pelo template `dotnet new mvc` (HomeController, views padrão, layout com Bootstrap).
- **Camada de dados inicial (Etapa 2):**
  - `Models/Package.cs`: entidade `Package` e enum `PackageStatus` (`Pending`, `Delivered`, `Cancelled`).
  - `Data/AppDbContext.cs`: `DbContext` com `DbSet<Package>`; a configuração das propriedades fica **dentro do `OnModelCreating`** (D-010).
  - `Program.cs`: lê `ConnectionStrings:Default` (falha com mensagem clara se ausente) e registra o `AppDbContext` com `UseNpgsql(...)` e `UseSnakeCaseNamingConvention()`. O contexto é *scoped* (um por requisição).
  - `Migrations/`: migração `InitialCreate` (aplicada ao banco de desenvolvimento).
- Nenhuma regra de negócio, autenticação ou tela de encomendas existe ainda. O `AppDbContext` ainda **não** é usado por nenhum controller.

## Modelo de dados atual

Tabela `packages` (nomes em snake_case, D-009):

| Coluna | Tipo no PostgreSQL | Observação |
| --- | --- | --- |
| `id` | `integer`, identity | Chave primária (`pk_packages`) |
| `apartment` | `varchar(20)`, obrigatório | Tamanho **provisório** |
| `recipient_name` | `varchar(200)`, obrigatório | Tamanho **provisório** |
| `received_at_utc` | `timestamptz`, obrigatório | Sempre em UTC (o Npgsql exige `DateTime` com `Kind=Utc`) |
| `status` | `varchar(20)`, obrigatório | Gravado como texto (`Pending`, `Delivered`, `Cancelled`) |

Ainda não há índices além da chave primária. O modelo **não foi comparado** com o `PROMPT.md` (ver `PROGRESS.md`).

## Dependências importantes

- .NET 10 SDK (LTS).
- Bootstrap, jQuery e jQuery Validation: arquivos estáticos incluídos pelo template em `wwwroot/lib`.
- `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 (traz o EF Core 10.0.4 como dependência).
- `Microsoft.EntityFrameworkCore.Design` (apenas design-time; versão não registrada).
- `EFCore.NamingConventions` (plugin da comunidade, não oficial da Microsoft; versão não registrada).
- Ferramenta `dotnet-ef` 10.0.14, instalada globalmente (D-013).
- NUnit 5.0.0 no projeto de testes.

## Configuração

- Chave da string de conexão: `ConnectionStrings:Default`.
- **Desenvolvimento:** valor no User Secrets (fora do repositório), carregado apenas no ambiente `Development`.
- **Produção:** será definida na Etapa 10 (variáveis de ambiente).

## Proposta para as próximas etapas (ainda NÃO implementado)

- **Etapa 3:** ASP.NET Core Identity com cookies. O `AppDbContext` passaria a herdar de `IdentityDbContext`, com uma nova migração. As tabelas do Identity também ficariam em snake_case.
- **Etapa 7:** entidade `AuditEvent`. Se o `OnModelCreating` crescer, migrar a configuração para classes `IEntityTypeConfiguration<T>` (gatilho registrado na D-010).
- Criar projetos adicionais somente com benefício claro; o plano é manter dois projetos.
