# Arquitetura

_Última atualização: 08/12/2026 — estado até o passo 8.7b (Etapas 1 a 7 concluídas; Etapa 8 em andamento)._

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
| `CondoPackages.Web` | Aplicação MVC: controllers, views, dados, configuração, arquivos estáticos |
| `CondoPackages.Tests` | Testes unitários com NUnit; referencia o projeto Web |

`src/` e `tests/` são só pastas de solução do `.slnx`; os dois projetos ficam na raiz do repositório (D-003).

## Estrutura de pastas (`CondoPackages.Web`)

- `Controllers/`: `HomeController`, `AccountController`, `DeliveriesController`, `AuditController`, `UsersController`.
- `Filters/`: `RequirePasswordChangeFilter`.
- `Models/Deliveries/`: `Delivery` (entidade, com `TryMarkAsDelivered` e `TryCancel`), `DeliveryStatus`, `DeliveryStatusExtensions`
  (rótulos), ViewModels de entrada (`CreateDeliveryViewModel`, `DeliveryViewModel`, `CancelViewModel`), listagem
  (`DeliveryListFilter`, `DeliveryListItem`, `DeliveryListViewModel`), `ApartmentCatalog`, `ValidApartmentAttribute`,
  `CondominiumTime` (fuso `America/Sao_Paulo`).
- `Models/Audit/`: `AuditEvent` (fábricas estáticas), `AuditAction`, `AuditEntityTypes`, `AuditActionExtensions` (rótulos) e os
  tipos da consulta (`AuditListFilter`, `AuditListItem`, `AuditListViewModel`).
- `Models/Paging/`: `PagedResponseOffSet<T>`.
- `Models/Users/`: `ApplicationUser`, `Roles`, `UserStatus`, `UserStatusExtensions`, `UserLockout`, `UserListItem`, ViewModels
  (`CreateUserViewModel`, `UserCreatedViewModel`, `DeactivateUserConfirmationViewModel`, `ChangeRoleViewModel`) e, por
  enquanto, **10 tipos de resultado do serviço** que deveriam estar em `Services/Users` (ver "Pontos de atenção").
- `Models/Account/`: `LoginViewModel`, `ChangePasswordViewModel`.
- `Services/Users/`: `UserAdministrationService`, `LastAdministratorRule`, `TemporaryPasswordGenerator` e os resultados (unions
  e records, um tipo por arquivo).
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
(`jsonb`, só o essencial; nunca dados pessoais, senha, hash ou stamp), `reason` (500). Só recebe `INSERT`.

**Identity:** `ApplicationUser : IdentityUser` com `MustChangePassword` (`must_change_password`, `bool NOT NULL DEFAULT false`).

Migrações aplicadas: `InitialCreate`, `AddIdentity`, `AddPackageRegistrationFields`, `RenamePackagesTableToDeliveries`,
`AddDeliveryAndCancellationFields`, `AddAuditEvents`, `AddMustChangePassword`. O `AppDbContext` herda de
`IdentityDbContext<ApplicationUser>`, chama `base.OnModelCreating` primeiro e registra as configurações **uma a uma** com
`ApplyConfiguration` (D-010; **não** `ApplyConfigurationsFromAssembly`). `DbSet`s: `Deliveries` e `AuditEvents`.

## Pipeline e autenticação

`Program.cs`: `AddControllersWithViews` com o filtro global `RequirePasswordChangeFilter`; `AddDbContext` com Npgsql e
snake_case; `AddIdentity<ApplicationUser, IdentityRole>` sem `AddDefaultTokenProviders()`; `UserAdministrationService`
(`AddScoped`). Depois de `Build()` roda o `IdentityBootstrap`. Ordem do pipeline: fora de `Development`, `UseExceptionHandler`
(`/Home/Error`) e HSTS; `UseHttpsRedirection`; `UseRouting`; **`UseAuthentication`**; **`UseAuthorization`**;
`MapStaticAssets`; rota padrão `{controller=Home}/{action=Index}/{id?}`. Trocar a ordem de autenticação e autorização faz o
login "funcionar" e toda página protegida redirecionar ao login.

- **Opções do Identity:** login por nome de usuário; senha de no mínimo 10 caracteres com maiúscula, minúscula, número e
  símbolo; bloqueio após 5 tentativas por 5 minutos (efetivo porque o login usa `lockoutOnFailure: true`), inclusive para
  contas novas.
- **Cookie:** `/Account/Login`, `/Account/AccessDenied`, 12 horas com renovação deslizante, `SecurePolicy = Always` fora de
  `Development`. O `SecurityStampValidator` revalida o cookie a cada **1 minuto**: desativar, trocar o papel ou trocar a senha
  atualiza o `security_stamp`, e a sessão antiga cai na primeira requisição depois do intervalo.
- **Autorização por papéis** (`Admin`, `Operator`); `Admin` **não** recebe também `Operator`. Não há política global: cada
  controller tem o seu `[Authorize]` (`Home` e `Deliveries`: `Operator` ou `Admin`; `Audit` e `Users`: só `Admin`). O
  `AccountController` autoriza por action (`Login` e `AccessDenied` anônimos; `ChangePassword` para qualquer autenticado).
- **Troca forçada (8.7b):** o `RequirePasswordChangeFilter` é um filtro de ação global. Para qualquer usuário autenticado
  consulta `MustChangePassword` no banco (um `SELECT` por requisição a uma action) e, se for verdadeiro, redireciona para
  `Account/ChangePassword`. Libera, por **nome de action**: `Account/ChangePassword`, `Account/Logout` e `Home/Error`. É filtro
  (e não middleware) porque um middleware depois de `UseAuthorization` também pegaria os arquivos estáticos.
- **Bootstrap:** cria os papéis e, **somente se não houver nenhum `Admin`**, o administrador inicial a partir de
  `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword`. Exige migrações já aplicadas. Conta administradores desativados.

## Funcionalidades

- **Encomendas (`DeliveriesController`):** `Create` (ViewModel de entrada só com os campos do formulário; servidor define
  recebimento, status e usuário; Post/Redirect/Get); `Index` (todos os status, 20 por página, ordem por `ReceivedAtUtc` e `Id`
  decrescentes, filtros por GET `search`, `status`, `from`, `to`, `page`, busca `ILIKE` em apartamento ou destinatário,
  período em dias de Brasília, projeção sem `Description`); `Deliver` e `Cancel` (GET de confirmação, POST com `Try...`,
  `xmin` e mensagem única de conflito). Formulários que alteram dados levam `data-prevent-double-submit` (jQuery em `site.js`).
- **Auditoria:** eventos montados por fábricas estáticas em `AuditEvent` (sem interceptor). `Create` usa transação explícita
  com **dois** `SaveChanges` (o `Id` nasce no `INSERT`); `Deliver`, `Cancel` e as operações de usuário gravam a mudança e o
  evento na mesma transação. Uma variável `nowUtc` por operação. `AuditController` (só `Admin`, só `GET`) lista com filtros por
  ação e período e mostra quem agiu e o alvo.
- **Usuários (`UsersController`, só `Admin`; D-029):** lista (uma consulta, papel por subconsulta), criar (senha temporária
  de 16 caracteres mostrada uma vez, sem `TempData` e com `NoStore`), desativar e reativar, trocar papel. Toda a lógica está no
  `UserAdministrationService` (classe concreta, sem interface): cada operação usa transação explícita, devolve uma **union**
  de resultados (`CreateUserOutcome`, `DeactivateUserOutcome`, `ReactivateUserOutcome`, `ChangeRoleOutcome`,
  `ChangeOwnPasswordOutcome`) e traduz o vocabulário do Identity (a fronteira é o serviço). Os controllers consomem a union com
  `switch` e braço final `_ => throw`. Desativar grava `LockoutEnd = UserLockout.DeactivatedUntil` e atualiza o stamp.
  `LastAdministratorRule` é função pura.
- **Alterar a própria senha (8.7a, `AccountController.ChangePassword`):** pede senha atual, nova e confirmação; recusa nova
  igual à atual; usa `ChangePasswordAsync`; só depois do sucesso apaga `MustChangePassword`; reemite o cookie com
  `RefreshSignInAsync`. Não gera evento de auditoria.
- **Mensagem de login:** única para credencial inválida, bloqueio temporário e conta desativada.

## Configuração, ambiente e dependências

- **.NET 11 SDK**; pacotes em `11.0.0` (`Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`,
  `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `EFCore.NamingConventions`); `dotnet-ef` 11.0.0 global (D-013).
  Testes: NUnit 5.0.0, NUnit3TestAdapter 6.3.1, `Microsoft.NET.Test.Sdk` 18.12.0.
- **Segredos:** `ConnectionStrings:Default`, `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword` em User Secrets no
  desenvolvimento (só carregados em `Development`) e em variáveis de ambiente em produção; nunca em `appsettings*.json`.
- **Banco de desenvolvimento:** PostgreSQL 18.6 em Docker, banco `condopackages_dev`, usuário `postgres` (só desenvolvimento).
- **Interface:** Bootstrap do template com o tema `flatly.min.css` (ainda sem registro no `DECISIONS.md`) e jQuery para
  validação e bloqueio de duplo envio.
- **Testes** (31 execuções em 06/12/2026): `DeliveryTransitionsTests`, `AuditEventsTest`, `TemporaryPasswordGeneratorTests`,
  `RolesTests`, `UserStatusExtensionsTests`, `LastAdministratorRuleTests`. Só lógica pura; sem testes de integração (D-028).

## Pontos de atenção conhecidos

- **Tipos de resultado no lugar errado:** 10 tipos (`ChangeRoleOutcome`, `UserNotFound`, `CannotActOnOwnAccount`,
  `LastFunctionalAdmin`, `AlreadyDeactivated`, `NotDeactivated`, `UserDeactivated`, `UserReactivated`, `UserRoleChanged`,
  `RoleUnchanged`) estão em `Models/Users` e o resto da família em `Services/Users`, com dependência circular entre os
  namespaces. A mudança planejada é movê-los (commit próprio, depois do 8.7c).
- Sem política global de autorização nem `AutoValidateAntiforgeryToken` (Etapa 9).
- O bootstrap consulta os papéis na inicialização: sem migrações aplicadas, a aplicação não sobe.
- A atomicidade da auditoria não tem teste automatizado (declinado, D-028).
- Em produção, o cookie exige HTTPS; atrás do proxy do Render serão necessários forwarded headers (Etapa 10), o banco de
  fusos (`tzdata`) para o `CondominiumTime` e a confirmação do suporte ao .NET 11.
- Existem arquivos que parecem lixo e estão para conferência: `Views/Account/Login.cshtml.cs`, `Views/Users/Created.cshtml.cs`
  e `Views/Shared/_Layout.cshtml.css`.

## Ainda NÃO implementado (propostas)

Redefinição de senha pelo `Admin` (8.7c); testes do 8.8; relatório mensal `.xlsx` (D-027); módulo de chaves das áreas
comuns; `TimeProvider` injetado e `DeliveryService` (D-026, não aprovados); implantação no Render (Etapa 10).
