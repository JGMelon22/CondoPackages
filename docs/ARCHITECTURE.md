# Arquitetura

_Última atualização: Etapas 1, 2 e 3 concluídas (04/11/2026)._

> Este documento descreve somente o que **existe**. Itens planejados aparecem separados, como proposta.

## Visão geral

Aplicação web **monolítica** em ASP.NET Core MVC (Controllers + Views). Uma única aplicação cuida das páginas, da autenticação, do processamento das requisições e do acesso ao banco.

```text
Navegador ──HTTP(S)──▶ CondoPackages.Web (ASP.NET Core MVC)
                         ├── Controllers      → Home, Account
                         ├── Views (Razor)    → renderizam HTML (Bootstrap); Account/, Shared/ (_Layout, _LoginPartial)
                         ├── Models/Packages/ → Package, PackageStatus
                         ├── Models/Users/    → ApplicationUser, Roles
                         ├── Models/Account/  → LoginViewModel
                         ├── Models/          → ErrorViewModel (do template)
                         ├── Data/            → AppDbContext, IdentityBootstrap
                         ├── Migrations/      → InitialCreate, AddIdentity e snapshot do modelo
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
- **Camada de dados (Etapas 2 e 3):**
  - `Models/Packages/Package.cs` e `PackageStatus.cs`: entidade e enum (`Pending`, `Delivered`, `Cancelled`). Namespace: `CondoPackages.Web.Models.Packages`.
  - `Models/Users/ApplicationUser.cs`: `ApplicationUser : IdentityUser`, classe vazia. `Models/Users/Roles.cs`: constantes `Admin`, `Operator` e `OperatorOrAdmin`.
  - `Data/AppDbContext.cs`: `AppDbContext : IdentityDbContext<ApplicationUser>` com `DbSet<Package>`. O `OnModelCreating` chama `base.OnModelCreating` **primeiro** e depois configura `Package` inline (D-010).
  - `Program.cs`: registra o `AppDbContext` com `UseNpgsql(...)` e `UseSnakeCaseNamingConvention()` (contexto *scoped*), lê `ConnectionStrings:Default` com `GetConnectionString("Default")` (sem verificação explícita de ausência; ver D-012) e registra o Identity (ver "Autenticação e autorização").
  - `Migrations/`: `InitialCreate` e `AddIdentity` (aplicadas ao banco de desenvolvimento; modelo e migrações sincronizados).
- **Autenticação e autorização (Etapa 3):** ver a seção abaixo.
- Nenhuma regra de negócio nem tela de encomendas existe ainda. O `AppDbContext` ainda **não** é usado por nenhum controller de encomendas.

## Autenticação e autorização

Decisões: D-016 a D-019 em `DECISIONS.md`.

- **Identity pelo núcleo:** `AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<AppDbContext>()`. Sem o pacote `Microsoft.AspNetCore.Identity.UI` e **sem cadastro público**. `AddDefaultTokenProviders()` não está registrado.
- **Opções:** login por nome de usuário; senha de no mínimo 10 caracteres, com maiúscula, minúscula, dígito e símbolo; bloqueio após 5 tentativas por 5 minutos (só efetivo porque o login usa `lockoutOnFailure: true`) (D-018).
- **Cookie:** `LoginPath` `/Account/Login`, `AccessDeniedPath` `/Account/AccessDenied`, expiração de 12 horas com renovação deslizante, `SecurePolicy = Always` fora de `Development` e `SameAsRequest` em `Development`.
- **`AccountController`:** `Login` (GET e POST, `[AllowAnonymous]`, `[ValidateAntiForgeryToken]`, `returnUrl` validado com `Url.IsLocalUrl`, mensagem única para credencial inválida e conta bloqueada), `Logout` (POST, `[ValidateAntiForgeryToken]`) e `AccessDenied`. O formulário usa `LoginViewModel`. O menu (`_LoginPartial`) mostra o nome do usuário e o botão "Sair" (formulário POST).
- **Autorização por papéis, não por claims:** `HomeController` com `[Authorize(Roles = Roles.OperatorOrAdmin)]` e a action `Error` com `[AllowAnonymous]`. `Admin` **não** recebe também `Operator`. **Não há política global:** cada controller novo precisa do seu próprio `[Authorize]`.
- **Bootstrap (`Data/IdentityBootstrap.cs`):** chamado logo depois de `Build()`. Cria os papéis `Admin` e `Operator` se não existirem e, **somente se não houver nenhum `Admin`**, cria o administrador inicial com `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword`, lidos de configuração externa. A senha nunca vai para o log. Exige migrações já aplicadas (D-019).

## Fluxo atual de uma requisição

Na inicialização, depois de `Build()` e antes de atender requisições, o `IdentityBootstrap` garante os papéis e, se for o caso, o administrador inicial.

Pipeline configurado no `Program.cs`:

1. Fora de `Development`: página de erro (`/Home/Error`) e HSTS.
2. Redirecionamento para HTTPS.
3. Roteamento.
4. Autenticação (`UseAuthentication`): identifica o usuário pelo cookie.
5. Autorização (`UseAuthorization`): aplica `[Authorize]`. Anônimo vai para `/Account/Login`; usuário sem o papel exigido vai para `/Account/AccessDenied`.
6. Arquivos estáticos (`MapStaticAssets`).
7. Rota padrão `{controller=Home}/{action=Index}/{id?}`, que leva ao controller e à view.

## Modelo de dados atual

Tabela `packages` (nomes em snake_case, D-009):

| Coluna | Tipo no PostgreSQL | Observação |
| --- | --- | --- |
| `id` | `integer`, identity | Chave primária (`pk_packages`) |
| `apartment` | `varchar(20)`, obrigatório | Tamanho **provisório** |
| `recipient_name` | `varchar(200)`, obrigatório | Tamanho **provisório** |
| `received_at_utc` | `timestamptz`, obrigatório | Sempre em UTC (o Npgsql exige `DateTime` com `Kind=Utc`) |
| `status` | `varchar(20)`, obrigatório | Gravado como texto (`Pending`, `Delivered`, `Cancelled`) |

Tabelas do Identity (migração `AddIdentity`), com **nomes de tabela em PascalCase** e colunas e constraints em snake_case (D-017): `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens` e `AspNetRoleClaims`. Chaves do tipo `string`. Não há tabela de passkeys (esquema versão 3 não habilitado). Índices únicos em `normalized_user_name` (`UserNameIndex`) e em `normalized_name` de papéis (`RoleNameIndex`). Os campos `phone_number` e semelhantes existem por padrão e **não são usados**.

Ainda não há índices em `packages` além da chave primária.

O modelo de `Package` foi comparado com o `PROMPT.md` em 02/11/2026 e é um subconjunto coerente dos campos iniciais sugeridos (D-015). Os demais campos entram nas etapas seguintes, com novas migrações: `Carrier`, `TrackingCode`, `Description` e `ReceivedByUserId` (Etapa 4; a chave do usuário é `string`); `DeliveredAt`, `DeliveredByUserId`, `CollectedByName` e o token de concorrência (Etapa 6). Índices: Etapa 5.

## Dependências importantes

- .NET 10 SDK (LTS).
- Bootstrap, jQuery e jQuery Validation: arquivos estáticos incluídos pelo template em `wwwroot/lib`.
- `Npgsql.EntityFrameworkCore.PostgreSQL` `[10.0.3]` (traz o EF Core 10.0.4 como dependência).
- `Microsoft.EntityFrameworkCore.Design` `[10.0.3]` (apenas design-time).
- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` `[10.0.3]`.
- `EFCore.NamingConventions` 10.0.1 (plugin da comunidade, não oficial da Microsoft).
- Os pacotes `Npgsql`, `Design` e `Identity` estão com versão **exata** (colchetes) no `.csproj` e não recebem correções automaticamente; atualizá-los **juntos** para o patch atual antes da revisão de segurança (Etapa 9).
- Ferramenta `dotnet-ef` 10.0.14, instalada globalmente (D-013).
- NUnit 5.0.0 no projeto de testes.

## Configuração

- **String de conexão:** chave `ConnectionStrings:Default`, fora de qualquer arquivo versionado. Em desenvolvimento, pode vir do User Secrets ou de variável de ambiente (`ConnectionStrings__Default`); o meio usado hoje na máquina do responsável não está registrado (revisão do D-012). Produção: Etapa 10.
- **Administrador inicial:** chaves `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword`, lidas via `IConfiguration`. Em desenvolvimento, User Secrets (o `UserSecretsId` está ativo no `CondoPackages.Web.csproj`); em produção, variáveis de ambiente (`Bootstrap__AdminUserName`, `Bootstrap__AdminPassword`), removidas após o primeiro acesso. Nunca em `appsettings*.json`.
- O User Secrets só é carregado no ambiente `Development`.

## Pontos de atenção conhecidos

- O bootstrap consulta os papéis na inicialização: num banco sem as migrações aplicadas, a aplicação não sobe. Roda também em qualquer inicialização do host, inclusive em testes de integração.
- Sem política global de autorização nem `AutoValidateAntiforgeryToken`: avaliar na Etapa 9.
- Em produção, o cookie exige HTTPS; a hospedagem atrás de proxy (Render) precisará de forwarded headers (Etapa 10).

## Proposta para as próximas etapas (ainda NÃO implementado)

- **Etapa 4:** campos adiados de `Package`, formulário de cadastro e associação ao usuário autenticado (`ReceivedByUserId`, `string`, relacionado a `ApplicationUser`), com `[Authorize(Roles = Roles.OperatorOrAdmin)]`.
- **Etapa 7:** entidade `AuditEvent`. Se o `OnModelCreating` crescer, migrar a configuração para classes `IEntityTypeConfiguration<T>` (gatilho registrado na D-010).
- **Etapa 8:** gerenciamento de usuários (criar, ativar/desativar, restringir papéis); `AddDefaultTokenProviders()` se houver tokens.
- Criar projetos adicionais somente com benefício claro; o plano é manter dois projetos.
