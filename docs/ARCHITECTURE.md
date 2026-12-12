# Arquitetura

_Última atualização: 12/12/2026 — estado ao fim da Etapa 10 (Etapas 1 a 10 concluídas)._

> Este documento descreve somente o que **existe**. O que é proposta aparece separado no fim. Em caso de dúvida entre este
> texto e o código, vale o código; me avise para corrigir o documento.

## Visão geral

Aplicação web **monolítica** em ASP.NET Core 11 MVC (Controllers + Views). Uma única aplicação cuida das páginas, da
autenticação, das regras e do acesso ao banco.

```text
Navegador ──HTTP(S)──▶ CondoPackages.Web (ASP.NET Core MVC)
                         ├── Controllers   → Home, Account, Deliveries, Audit, Users
                         ├── Filters       → RequirePasswordChangeFilter (global)
                         ├── Views (Razor) → Bootstrap (tema flatly)
                         ├── Models        → entidades, ViewModels, tipos de listagem
                         ├── Services      → UserAdministrationService e seus resultados
                         ├── Data          → AppDbContext, Configurations, IdentityBootstrap
                         ├── Migrations    → 7 migrações + snapshot
                         └── wwwroot       → css, js (site.js), lib
                                  │  EF Core + Npgsql
                                  ▼
                         PostgreSQL 18 (Docker, no desenvolvimento)
```

| Projeto | Responsabilidade |
| --- | --- |
| `CondoPackages.Web` | Aplicação MVC: controllers, filtros, views, serviços, dados, configuração, arquivos estáticos |
| `CondoPackages.Tests` | Testes unitários com NUnit; referencia o projeto Web |

`src/` e `tests/` são só pastas de solução do `.slnx`; os dois projetos ficam na raiz do repositório (D-003).

## Estrutura de pastas (`CondoPackages.Web`)

- `Controllers/`: `HomeController`, `AccountController`, `DeliveriesController`, `AuditController`, `UsersController`. O `HomeController` injeta o `AppDbContext` e mostra a busca de pendentes, a contagem e a pendente mais antiga (`Models/Home/HomeIndexViewModel`).
- `Filters/`: `RequirePasswordChangeFilter`.
- `Models/Deliveries/`: `Delivery` (entidade, com `TryMarkAsDelivered` e `TryCancel`), `DeliveryStatus`,
  `DeliveryStatusExtensions` (rótulos), ViewModels de entrada (`CreateDeliveryViewModel`, `DeliveryViewModel`,
  `CancelViewModel`), listagem (`DeliveryListFilter`, `DeliveryListItem`, `DeliveryListViewModel`), `ApartmentCatalog`,
  `ValidApartmentAttribute`, `CondominiumTime` (fuso `America/Sao_Paulo`).
- `Models/Audit/`: `AuditEvent` (fábricas estáticas), `AuditAction`, `AuditEntityTypes`, `AuditActionExtensions` (rótulos) e os
  tipos da consulta (`AuditListFilter`, `AuditListItem`, `AuditListViewModel`).
- `Models/Paging/`: `PagedResponseOffSet<T>`.
- `Models/Users/`: `ApplicationUser`, `Roles`, `UserStatus`, `UserStatusExtensions`, `UserLockout`, `UserListItem`, ViewModels
  (`CreateUserViewModel`, `UserCreatedViewModel`, `DeactivateUserConfirmationViewModel`, `ChangeRoleViewModel`,
  `ResetPasswordConfirmationViewModel`, `PasswordResetViewModel`) e, por enquanto, **10 tipos de resultado do serviço** que
  deveriam estar em `Services/Users` (ver "Pontos de atenção").
- `Models/Account/`: `LoginViewModel`, `ChangePasswordViewModel`.
- `Services/Users/`: `UserAdministrationService`, `LastAdministratorRule`, `TemporaryPasswordGenerator` e os demais resultados
  (unions e records, um tipo por arquivo).
- `Data/`: `AppDbContext`, `IdentityBootstrap`, `Configurations/` (`DeliveryConfiguration`, `AuditEventConfiguration`).
- `Views/`: `Home`, `Account`, `Deliveries`, `Audit`, `Users`, `Shared` (`_Layout`, `_LoginPartial`,
  `_ValidationScriptsPartial`, `Error`).

## Modelo de dados

Colunas e constraints em snake_case (`EFCore.NamingConventions`, D-009); as 7 tabelas do Identity mantêm os nomes em
PascalCase (`AspNetUsers`, `AspNetRoles` etc., D-017). Chaves de usuário são `string`.

**`deliveries`:** `id`, `apartment` (20), `recipient_name` (200), `carrier` (100, opcional), `tracking_code` (50, opcional),
`description` (200, opcional), `received_at_utc`, `received_by_user_id` (FK `Restrict`), `status` (texto, 20), e, desde a
Etapa 6: `delivered_at_utc`, `delivered_by_user_id` (FK `Restrict`), `collected_by_name` (200), `cancelled_at_utc`,
`cancelled_by_user_id` (FK `Restrict`), `cancellation_reason` (500), todas anuláveis. Token de concorrência: `Version`
(`uint` com `[Timestamp]`, mapeada para o `xmin` do PostgreSQL, **sem coluna própria**). As regras de transição ficam na
própria entidade; só `Pending` muda de estado (`Delivered` e `Cancelled` são finais, D-025).

**`audit_events`:** `id` (`long`), `occurred_at_utc`, `user_id` (FK `Restrict`, anulável), `action` (texto: `DeliveryCreated`,
`DeliveryDelivered`, `DeliveryCancelled`, `UserCreated`, `UserDeactivated`, `UserReactivated`, `UserRoleChanged`,
`UserPasswordReset`), `entity_type` (50: `Delivery` ou `User`), `entity_id` (texto, 50, sem FK), `old_values` e `new_values`
(`jsonb`, só o essencial; nunca dados pessoais, senha, hash ou stamp; `UserPasswordReset` sem valores), `reason` (500). Só
recebe `INSERT` pela aplicação.

**Identity:** `ApplicationUser : IdentityUser` com `MustChangePassword` (`must_change_password`, `bool NOT NULL DEFAULT false`).
Desativação = `lockout_end` em `UserLockout.DeactivatedUntil` (31/12/9999 00:00 UTC).

Migrações aplicadas: `InitialCreate`, `AddIdentity`, `AddPackageRegistrationFields`, `RenamePackagesTableToDeliveries`,
`AddDeliveryAndCancellationFields`, `AddAuditEvents`, `AddMustChangePassword`. O `AppDbContext` herda de
`IdentityDbContext<ApplicationUser>`, chama `base.OnModelCreating` primeiro e registra as configurações **uma a uma** com
`ApplyConfiguration` (D-010; **não** `ApplyConfigurationsFromAssembly`). `DbSet`s: `Deliveries` e `AuditEvents`.

## Pipeline e autenticação

`Program.cs`: `AddControllersWithViews` com os filtros globais `RequirePasswordChangeFilter` e `AutoValidateAntiforgeryToken`; `AddDbContext` com Npgsql e
snake_case; `AddIdentity<ApplicationUser, IdentityRole>` sem `AddDefaultTokenProviders()`; `AddAuthorization` com `FallbackPolicy` (usuário autenticado); `SecurityStampValidatorOptions`;
`UserAdministrationService` (`AddScoped`); cookie da aplicação. Depois de `Build()` roda o `IdentityBootstrap`. Ordem do
pipeline: fora de `Development`, `UseExceptionHandler` (`/Home/Error`) e HSTS; `UseHttpsRedirection`; `UseRouting`;
**`UseAuthentication`**; **`UseAuthorization`**; `MapStaticAssets().AllowAnonymous()`; rota padrão `{controller=Home}/{action=Index}/{id?}`.
Trocar a ordem de autenticação e autorização faz o login "funcionar" e toda página protegida redirecionar ao login.

- **Opções do Identity:** login por nome de usuário; senha de no mínimo 10 caracteres (`RequiredLength`) com maiúscula,
  minúscula, número e símbolo (padrões do Identity); bloqueio após 5 tentativas por 5 minutos (efetivo porque o login usa
  `lockoutOnFailure: true`), inclusive para contas novas.
- **Cookie:** `/Account/Login`, `/Account/AccessDenied`, 12 horas com renovação deslizante, `SecurePolicy = Always` fora de
  `Development`. O `SecurityStampValidator` revalida o cookie a cada **1 minuto**: desativar, trocar o papel, redefinir ou
  trocar a senha atualiza o `security_stamp`, e a sessão antiga cai na primeira requisição depois do intervalo.
- **Autorização por papéis** (`Admin`, `Operator`); `Admin` **não** recebe também `Operator`. Há uma política de *fallback* (D-030): endpoint sem regra de autorização exige usuário autenticado; os arquivos estáticos são liberados com `MapStaticAssets().AllowAnonymous()` (sem isso a tela de login ficava sem CSS; 11/12/2026). Cada controller tem o seu `[Authorize]` (`Home` e `Deliveries`: `Operator` ou `Admin`; `Audit` e `Users`: só `Admin`). O
  `AccountController` autoriza por action (`Login` e `AccessDenied` anônimos; `ChangePassword` para qualquer autenticado;
  `Logout` só por `POST` com antifalsificação).
- **Troca forçada (`RequirePasswordChangeFilter`):** filtro de ação global (`IAsyncActionFilter`, criado por requisição com o
  `AppDbContext` injetado). Para usuário autenticado, consulta `MustChangePassword` no banco (um `SELECT` com `AsNoTracking`
  por requisição a uma action) e, se for verdadeiro, redireciona para `Account/ChangePassword`. Libera, por **nome de
  controller e action**: `Account/ChangePassword`, `Account/Logout` e `Home/Error`. Roda depois dos filtros de autorização
  (o `[Authorize]` e o `[ValidateAntiForgeryToken]` decidem antes). É filtro, e não middleware, porque um middleware depois de
  `UseAuthorization` também pegaria os arquivos estáticos.
- **Bootstrap:** cria os papéis e, **somente se não houver nenhum `Admin`** (desativados contam), o administrador inicial a
  partir de `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword`. Esse administrador **não** recebe `MustChangePassword`
  (decisão de 09/12/2026). Se a atribuição do papel falhar, a conta é removida. Exige migrações já aplicadas.

## Funcionalidades

- **Encomendas (`DeliveriesController`):** `Create` (ViewModel de entrada só com os campos do formulário; servidor define
  recebimento, status e usuário; Post/Redirect/Get); `Index` (todos os status, 20 por página, ordem por `ReceivedAtUtc` e `Id`
  decrescentes, filtros por GET `search`, `status`, `from`, `to`, `page`, busca `ILIKE` em apartamento ou destinatário,
  período em dias de Brasília, projeção sem `Description`); `Deliver` e `Cancel` (GET de confirmação, POST com `Try...`,
  `xmin` e mensagem única de conflito). Formulários que alteram dados levam `data-prevent-double-submit` (jQuery em `site.js`).
- **Auditoria:** eventos montados por fábricas estáticas em `AuditEvent` (sem interceptor). `Create` usa transação explícita
  com **dois** `SaveChanges` (o `Id` nasce no `INSERT`); `Deliver`, `Cancel` e as operações administrativas de usuário gravam a
  mudança e o evento na mesma transação. Uma variável `nowUtc` por operação. `AuditController` (só `Admin`, só `GET`) lista com
  filtros por ação e período e mostra quem agiu e o alvo.
- **Usuários (`UsersController`, só `Admin`; D-029):** lista (uma consulta, papel por subconsulta), criar, desativar e
  reativar, trocar papel e **redefinir senha**. Toda a lógica está no `UserAdministrationService` (classe concreta, sem
  interface): cada operação administrativa usa transação explícita, devolve uma **union** de resultados (`CreateUserOutcome`,
  `DeactivateUserOutcome`, `ReactivateUserOutcome`, `ChangeRoleOutcome`, `ResetPasswordOutcome`, `ChangeOwnPasswordOutcome`)
  e traduz o vocabulário do Identity (a fronteira é o serviço). Os controllers consomem a union com `switch` e braço final
  `_ => throw new UnreachableException(...)`. Ninguém desativa, reativa, rebaixa ou redefine a própria conta; a regra do último
  administrador funcional (`LastAdministratorRule`, função pura) vale para desativar e rebaixar.
  - **Senha temporária** (16 caracteres, `TemporaryPasswordGenerator`): na criação e na redefinição, só aparece na resposta
    do `POST` que a gerou, sem redirecionar, sem `TempData` e com `[ResponseCache(NoStore = true, ...)]`. F5 nessa página
    reenvia o `POST` e gera outra senha (a tela avisa).
  - **Desativar:** `LockoutEnd = UserLockout.DeactivatedUntil` e troca do stamp. **Reativar:** limpa o bloqueio e zera as
    tentativas. **Trocar papel:** remove o antigo, adiciona o novo e troca o stamp.
  - **Redefinir senha:** tela de confirmação (`GET`, que já recusa a própria conta) e `POST`; `RemovePasswordAsync` +
    `AddPasswordAsync`, `MustChangePassword = true`, troca do stamp e evento `UserPasswordReset`. Funciona também em conta
    desativada e **não mexe no bloqueio**.
- **Alterar a própria senha (`AccountController.ChangePassword`):** pede senha atual, nova e confirmação; recusa nova igual à
  atual; usa `ChangePasswordAsync`; só depois do sucesso apaga `MustChangePassword`; reemite o cookie com
  `RefreshSignInAsync` e redireciona ao `GET` com a mensagem no `TempData`. Sem transação (senha e flag em duas gravações) e
  sem evento de auditoria.
- **Modelos com senha:** `LoginViewModel`, `ChangePasswordViewModel`, `UserCreated`, `UserCreatedViewModel`, `PasswordReset` e
  `PasswordResetViewModel` sobrescrevem o `ToString` para não imprimir a senha.
- **Mensagem de login:** única para credencial inválida, bloqueio temporário e conta desativada.

## Configuração, ambiente e dependências

- **.NET 11 SDK**; pacotes em `11.0.0` (`Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`,
  `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `EFCore.NamingConventions`); `dotnet-ef` 11.0.0 global (D-013).
  Testes: NUnit 5.0.0, NUnit3TestAdapter 6.3.1, `Microsoft.NET.Test.Sdk` 18.12.0, `NUnit.Analyzers` 4.15.0 e
  `coverlet.collector` 10.1.1 (os dois últimos vieram do template).
- **Segredos:** `ConnectionStrings:Default`, `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword` em User Secrets no
  desenvolvimento (só carregados em `Development`) e em variáveis de ambiente em produção; nunca em `appsettings*.json`.
- **Banco de desenvolvimento:** PostgreSQL 18.6 em Docker, banco `condopackages_dev`, usuário `postgres` (só desenvolvimento).
- **Interface:** tema `flatly.min.css` no lugar do `bootstrap.min.css`, carregado antes do `site.css` (D-030, item 7; layout abriu normal, por relato), com o JS do Bootstrap do template; jQuery para validação
  e bloqueio de duplo envio. Menu por papel no `_Layout` (links "Auditoria" e "Usuários" só para `Admin`).
- **Testes** (31 execuções + 3 do 9.4, **sem relato** do `dotnet test`): `DeliveryTransitionsTests` (7, incluindo a guarda `RequiredId`), `AuditEventsTest` (10),
  `LastAdministratorRuleTests` (6), `UserStatusExtensionsTests` (5), `TemporaryPasswordGeneratorTests` (2) e `RolesTests` (1) e `AuthorizationRulesTests` (3: `UsersController` e `AuditController` exigem `Admin`; conjunto exato de actions anônimas).
  Só lógica pura; sem testes de integração (D-028).

## Implantação (Render, PoC)

Um Web Service com Docker (`Dockerfile` e `.dockerignore` na raiz; imagens `sdk:11.0` e `aspnet:11.0`) e um PostgreSQL do
Render. O Render encerra o TLS e repassa HTTP; `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` recupera o esquema original.
Porta 10000 (`ASPNETCORE_HTTP_PORTS`). Configuração só por variáveis de ambiente; migrações aplicadas da máquina local.
As chaves do Data Protection **não** são persistidas. Procedimento em `checkpoints/STEP-10.md`.

## Pontos de atenção conhecidos

- **Tipos de resultado no lugar errado:** 10 tipos (`ChangeRoleOutcome`, `UserNotFound`, `CannotActOnOwnAccount`,
  `LastFunctionalAdmin`, `AlreadyDeactivated`, `NotDeactivated`, `UserDeactivated`, `UserReactivated`, `UserRoleChanged`,
  `RoleUnchanged`) estão em `Models/Users` e o resto da família em `Services/Users`, com dependência circular entre os
  namespaces. Movê-los é parte da reorganização de pastas (nove travas no `DECISIONS.md`).
- Página de auditoria: os eventos de usuário mostram só "Usuário" como alvo (o `EntityId` não aparece); decisão do responsável.
- Sem rate limiter por IP (só o bloqueio por conta) e sem CSP; a medição do `X-Frame-Options` não foi informada. Reavaliar antes de dados reais.
- Sem página de privacidade (a `Privacy` do template foi removida); o texto (LGPD) é do condomínio.
- O bootstrap consulta os papéis na inicialização: sem migrações aplicadas, a aplicação não sobe.
- Sem teste automatizado: a atomicidade da auditoria, a contagem de administradores do serviço, o `>=` do `ToUserStatus` e os
  `ToString` dos modelos com senha (riscos aceitos, D-028 e D-029).
- O administrador do bootstrap não é obrigado a trocar a senha (procedimento no `STEP-10.md`).
- Publicação é PoC: sem persistência das chaves do Data Protection e sem backup (D-031).
- Existem arquivos que parecem lixo e estão para conferência: `Views/Account/Login.cshtml.cs`, `Views/Users/Created.cshtml.cs`
  e `Views/Shared/_Layout.cshtml.css`.

## Ainda NÃO implementado (propostas)

Relatório mensal `.xlsx` (D-027); módulo de chaves das áreas comuns; `TimeProvider` injetado e `DeliveryService` (D-026, não
aprovados); reorganização de pastas (depois do MVP); persistência das chaves do Data Protection.
