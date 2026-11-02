# Arquitetura

_Última atualização: Etapas 1 e 2 concluídas (02/11/2026)._

> Este documento descreve somente o que **existe**. Itens planejados aparecem separados, como proposta.

## Visão geral

Aplicação web **monolítica** em ASP.NET Core MVC (Controllers + Views). Uma única aplicação cuida das páginas, do processamento das requisições e do acesso ao banco.

```text
Navegador ──HTTP(S)──▶ CondoPackages.Web (ASP.NET Core MVC)
                         ├── Controllers      → recebem requisições
                         ├── Views (Razor)    → renderizam HTML (Bootstrap)
                         ├── Models/Packages/ → Package, PackageStatus
                         ├── Models/          → ErrorViewModel (do template)
                         ├── Data/            → AppDbContext
                         ├── Migrations/      → InitialCreate e snapshot do modelo
                         └── wwwroot          → CSS/JS estáticos
                                  │  EF Core + Npgsql
                                  ▼
                         PostgreSQL (contêiner Docker, no desenvolvimento)
```

## Projetos

| Projeto | Caminho no disco | Pasta de solução (`.slnx`) | Responsabilidade |
| --- | --- | --- | --- |
| `CondoPackages.Web` | `CondoPackages.Web/` | `src/` | Aplicação MVC: controllers, views, dados, configuração, arquivos estáticos. |
| `CondoPackages.Tests` | `CondoPackages.Tests/` | `tests/` | Testes automatizados com NUnit. Referencia o projeto Web. |

A solução (`CondoPackages.slnx`) agrupa os dois projetos. `src/` e `tests/` são **pastas de solução** (agrupamento lógico, visível no Rider) e **não existem como diretórios no disco**; os dois projetos ficam na raiz do repositório. Ver D-003 em `DECISIONS.md`.

## Estado atual do código

- Estrutura gerada pelo template `dotnet new mvc` (HomeController, views padrão, layout com Bootstrap).
- **Camada de dados inicial (Etapa 2):**
  - `Models/Packages/Package.cs`: entidade `Package`. `Models/Packages/PackageStatus.cs`: enum `PackageStatus` (`Pending`, `Delivered`, `Cancelled`). Namespace: `CondoPackages.Web.Models.Packages`.
  - `Data/AppDbContext.cs`: `DbContext` com `DbSet<Package>`; a configuração das propriedades fica **dentro do `OnModelCreating`** (D-010).
  - `Program.cs`: lê `ConnectionStrings:Default` com `GetConnectionString("Default")` (**sem** verificação explícita de ausência; ver D-012) e registra o `AppDbContext` com `UseNpgsql(...)` e `UseSnakeCaseNamingConvention()`. O contexto é *scoped* (um por requisição).
  - `Migrations/`: migração `InitialCreate` (aplicada ao banco de desenvolvimento; modelo e migração sincronizados, verificado com `dotnet ef migrations has-pending-model-changes`).
- A conexão da aplicação em execução com o banco foi validada no Passo 2.6.
- Nenhuma regra de negócio, autenticação ou tela de encomendas existe ainda. O `AppDbContext` ainda **não** é usado por nenhum controller.

## Fluxo atual de uma requisição

Pipeline configurado no `Program.cs`:

1. Fora de `Development`: página de erro (`/Home/Error`) e HSTS.
2. Redirecionamento para HTTPS.
3. Roteamento.
4. Middleware de autorização (`UseAuthorization`), do template; **ainda sem autenticação nem políticas definidas**.
5. Arquivos estáticos (`MapStaticAssets`).
6. Rota padrão `{controller=Home}/{action=Index}/{id?}`, que leva ao controller e à view.

O acesso a dados existe só como serviço registrado; nenhuma requisição o utiliza ainda.

## Modelo de dados atual

Tabela `packages` (nomes em snake_case, D-009):

| Coluna | Tipo no PostgreSQL | Observação |
| --- | --- | --- |
| `id` | `integer`, identity | Chave primária (`pk_packages`) |
| `apartment` | `varchar(20)`, obrigatório | Tamanho **provisório** |
| `recipient_name` | `varchar(200)`, obrigatório | Tamanho **provisório** |
| `received_at_utc` | `timestamptz`, obrigatório | Sempre em UTC (o Npgsql exige `DateTime` com `Kind=Utc`) |
| `status` | `varchar(20)`, obrigatório | Gravado como texto (`Pending`, `Delivered`, `Cancelled`) |

Ainda não há índices além da chave primária.

O modelo foi comparado com o `PROMPT.md` em 02/11/2026 e é um subconjunto coerente dos campos iniciais sugeridos (D-015). Os demais campos entram nas etapas seguintes, com novas migrações: `Carrier`, `TrackingCode` e `Description` (Etapa 4); `ReceivedByUserId` (Etapas 3 e 4); `DeliveredAt`, `DeliveredByUserId`, `CollectedByName` e o token de concorrência (Etapa 6). Índices: Etapa 5.

## Dependências importantes

- .NET 10 SDK (LTS).
- Bootstrap, jQuery e jQuery Validation: arquivos estáticos incluídos pelo template em `wwwroot/lib`.
- `Npgsql.EntityFrameworkCore.PostgreSQL` `[10.0.3]` (traz o EF Core 10.0.4 como dependência).
- `Microsoft.EntityFrameworkCore.Design` `[10.0.3]` (apenas design-time).
- `EFCore.NamingConventions` 10.0.1 (plugin da comunidade, não oficial da Microsoft).
- Os pacotes `Npgsql` e `Design` estão com versão **exata** (colchetes) no `.csproj`; atualizações são manuais. Alinhar as versões ao adicionar os pacotes do Identity (Etapa 3).
- Ferramenta `dotnet-ef` 10.0.14, instalada globalmente (D-013).
- NUnit 5.0.0 no projeto de testes.

## Configuração

- Chave da string de conexão: `ConnectionStrings:Default`.
- **Desenvolvimento:** valor no User Secrets (fora do repositório), carregado apenas no ambiente `Development`. O `UserSecretsId` está no `CondoPackages.Web.csproj`.
- **Produção:** será definida na Etapa 10 (variáveis de ambiente).

## Proposta para as próximas etapas (ainda NÃO implementado)

- **Etapa 3:** ASP.NET Core Identity com cookies. O `AppDbContext` passaria a herdar de `IdentityDbContext`, com uma nova migração. As tabelas do Identity também ficariam em snake_case.
- **Etapa 7:** entidade `AuditEvent`. Se o `OnModelCreating` crescer, migrar a configuração para classes `IEntityTypeConfiguration<T>` (gatilho registrado na D-010).
- Criar projetos adicionais somente com benefício claro; o plano é manter dois projetos.
