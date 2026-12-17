# Arquitetura

_Última atualização: 17/12/2026 — estado ao fim da Etapa 8B (feita depois da 14)._

> Este documento descreve somente o que **existe**. O que é proposta aparece separado no fim. Em caso de dúvida entre este
> texto e o código, vale o código; me avise para corrigir o documento.

## Visão geral

Aplicação web **monolítica** em ASP.NET Core 11 MVC (Controllers + Views). Uma única aplicação cuida das páginas, da
autenticação, das regras e do acesso ao banco.

```text
Navegador ──HTTP(S)──▶ CondoPackages.Web (ASP.NET Core MVC)
                         ├── Controllers   → Home, Account, Deliveries, Audit, Users, Reports
                         ├── Filters       → RequirePasswordChangeFilter (global)
                         ├── Views (Razor) → Bootstrap (tema flatly)
                         ├── Models        → entidades, ViewModels, tipos de listagem
                         ├── Services      → UserAdministrationService e DeliveryService (com interfaces), DeliveryReportWorkbook e os resultados
                         ├── Data          → AppDbContext, Configurations, IdentityBootstrap
                         ├── Migrations    → 8 migrações + snapshot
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

- `Controllers/`: `HomeController`, `AccountController`, `DeliveriesController`, `AuditController`, `UsersController`, `ReportsController` (só `Admin`; usa o `IDeliveryService`). O `HomeController` usa o `IDeliveryService` e mostra o balcão: busca, registro, total de pendentes e as 10 mais recentes com "Entregar" (`Models/Home/HomeIndexViewModel`). Só o `UsersController` e o `AuditController` ainda consultam o `AppDbContext`, para leituras (fora do D-034).
- `Filters/`: `RequirePasswordChangeFilter`.
- `Models/Deliveries/`: `Delivery` (entidade, com `TryMarkAsDelivered` e `TryCancel`), `DeliveryStatus`,
  `DeliveryStatusExtensions` (rótulos), ViewModels de entrada (`CreateDeliveryViewModel`, `DeliveryViewModel`,
  `CancelViewModel`), listagem (`DeliveryListFilter`, com `HasInvalidPeriod()`, `DeliveryListItem`, `DeliveryListViewModel`), `DeliverySummary` (resumo das telas de confirmação), `DeliveryDetails` (tela de detalhes, só leitura), `DeliverySignature` (entidade da foto da assinatura), `SignatureImage` (saída: bytes e tipo da imagem), `DeliveryReportRow` (linha do relatório), `DeliveryReportPeriod` (regra do período), `DeliveryReportViewModel` (entrada: status e datas), `DeliveryReportFile` (saída: bytes e nome do arquivo), `ApartmentCatalog`,
  `ValidApartmentAttribute`, `CondominiumTime` (fuso `America/Sao_Paulo`).
- `Models/Audit/`: `AuditEvent` (fábricas estáticas), `AuditAction`, `AuditEntityTypes`, `AuditActionExtensions` (rótulos) e os
  tipos da consulta (`AuditListFilter`, `AuditListItem`, `AuditListViewModel`).
- `Models/Paging/`: `PagedResponseOffSet<T>`.
- `Models/Users/`: `ApplicationUser`, `Roles`, `UserStatus`, `UserStatusExtensions`, `UserLockout`, `UserListItem`, ViewModels
  (`CreateUserViewModel`, `UserCreatedViewModel`, `DeactivateUserConfirmationViewModel`, `ChangeRoleViewModel`,
  `ResetPasswordConfirmationViewModel`, `PasswordResetViewModel`).
- `Models/Account/`: `LoginViewModel` e `ChangePasswordViewModel` (`class`, e não `record`; ver "Modelos com senha").
- `Services/Users/`: `IUserAdministrationService`, `UserAdministrationService`, `LastAdministratorRule`, `TemporaryPasswordGenerator`.
  - `Results/`: os resultados do serviço (unions e records, um tipo por arquivo).
- `Services/Deliveries/`: `IDeliveryService`, `DeliveryService`, `SignatureImageValidator` (lógica pura: tamanho e tipo da foto) e `DeliveryReportWorkbook` (lógica pura: monta o `.xlsx` com o ClosedXML).
  - `Results/`: `DeliverOutcome` e `CancelOutcome` (unions) e os casos `DeliveryDelivered`, `DeliveryCancelled`, `DeliveryNotFound`, `DeliveryConflict` e `DeliveryInvalidSignature` (este só no `DeliverOutcome`).
- `Data/`: `AppDbContext`, `IdentityBootstrap`, `Configurations/` (`DeliveryConfiguration`, `DeliverySignatureConfiguration`, `AuditEventConfiguration`).
- `Views/`: `Home`, `Account`, `Deliveries`, `Audit`, `Users`, `Reports`, `Shared` (`_Layout`, `_LoginPartial`,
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
`UserPasswordReset`, `DeliveryReportExported`), `entity_type` (50: `Delivery`, `User` ou `DeliveryReport`), `entity_id` (texto, 50, sem FK), `old_values` e `new_values`
(`jsonb`, só o essencial; nunca dados pessoais, senha, hash ou stamp; `UserPasswordReset` sem valores; `DeliveryReportExported` guarda só `status`, `periodFrom`, `periodTo` e `rows`, com `entity_id` fixo `xlsx`), `reason` (500). Só
recebe `INSERT` pela aplicação.

**`delivery_signatures`** (Etapa 14, D-035): `delivery_id` (`integer`, chave primária **e** chave estrangeira para `deliveries.id`, `Restrict`; 1:1, sem identidade), `content` (`bytea`, a foto da assinatura, até 5 MiB) e `content_type` (`varchar(20)`: `image/jpeg` ou `image/png`, definido pelo servidor a partir dos primeiros bytes). `Delivery` não tem propriedade de navegação para ela: a listagem e os detalhes nunca carregam os bytes (`HasSignature` vem de um `EXISTS`). Só as entregas feitas depois da 14.B têm linha aqui.

**Identity:** `ApplicationUser : IdentityUser` com `MustChangePassword` (`must_change_password`, `bool NOT NULL DEFAULT false`).
Desativação = `lockout_end` em `UserLockout.DeactivatedUntil` (31/12/9999 00:00 UTC).

Migrações aplicadas: `InitialCreate`, `AddIdentity`, `AddPackageRegistrationFields`, `RenamePackagesTableToDeliveries`,
`AddDeliveryAndCancellationFields`, `AddAuditEvents`, `AddMustChangePassword`, `AddDeliverySignatures` (esta aplicada no banco de desenvolvimento; **no Render, ainda não**). O `AppDbContext` herda de
`IdentityDbContext<ApplicationUser>`, chama `base.OnModelCreating` primeiro e registra as configurações **uma a uma** com
`ApplyConfiguration` (D-010; **não** `ApplyConfigurationsFromAssembly`). `DbSet`s: `Deliveries`, `DeliverySignatures` e `AuditEvents`.

## Pipeline e autenticação

`Program.cs`: `AddControllersWithViews` com o filtro global `RequirePasswordChangeFilter` (**não há** `AutoValidateAntiforgeryToken` global: foi retirado de propósito em 16/12/2026, e cada ação que altera dados leva `[ValidateAntiForgeryToken]`); `AddDbContext` com Npgsql e
snake_case; `AddIdentity<ApplicationUser, IdentityRole>` sem `AddDefaultTokenProviders()`; `AddAuthorization` com `FallbackPolicy` (usuário autenticado); `SecurityStampValidatorOptions`;
`IUserAdministrationService` e `IDeliveryService` (`AddScoped`); cookie da aplicação. Depois de `Build()` roda o `IdentityBootstrap`. Ordem do
pipeline: fora de `Development`, `UseExceptionHandler` (`/Home/Error`) e HSTS; `UseHttpsRedirection`; `UseRouting`;
**`UseAuthentication`**; **`UseAuthorization`**; `MapStaticAssets().AllowAnonymous()`; rota padrão `{controller=Home}/{action=Index}/{id?}`.
Trocar a ordem de autenticação e autorização faz o login "funcionar" e toda página protegida redirecionar ao login.

- **Opções do Identity:** login por nome de usuário; senha de no mínimo 10 caracteres (`RequiredLength`) com maiúscula,
  minúscula, número e símbolo (padrões do Identity); bloqueio após 5 tentativas por 5 minutos (efetivo porque o login usa
  `lockoutOnFailure: true`), inclusive para contas novas.
- **Cookie:** `/Account/Login`, `/Account/AccessDenied`, 12 horas com renovação deslizante, `SecurePolicy = Always` fora de
  `Development`. O `SecurityStampValidator` revalida o cookie a cada **1 minuto**: desativar, trocar o papel, redefinir ou
  trocar a senha atualiza o `security_stamp`, e a sessão antiga cai na primeira requisição depois do intervalo.
- **Autorização por papéis** (`Admin`, `Operator`); `Admin` **não** recebe também `Operator`. Há uma política de *fallback* (D-030): endpoint sem regra de autorização exige usuário autenticado; os arquivos estáticos são liberados com `MapStaticAssets().AllowAnonymous()` (sem isso a tela de login ficava sem CSS; 11/12/2026). Cada controller tem o seu `[Authorize]` (`Home` e `Deliveries`: `Operator` ou `Admin`; `Audit`, `Users` e `Reports`: só `Admin`). O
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

- **Encomendas (`DeliveriesController` fino + `DeliveryService`, D-034):** o controller cuida de `ModelState`, usuário logado, view e mensagens; o serviço, de `Trim`, transação, `nowUtc`, auditoria e do `DbUpdateConcurrencyException`. `Create` (ViewModel de entrada só com os campos do formulário; servidor define
  recebimento, status e usuário; Post/Redirect/Get); `Index` (todos os status, 20 por página, ordem por `ReceivedAtUtc` e `Id`
  decrescentes, filtros por GET `search`, `status`, `from`, `to`, `page`, busca `ILIKE` em apartamento ou destinatário,
  período em dias de Brasília, projeção sem `Description` e com o motivo do cancelamento; cartões abaixo de 992px e tabela acima); `Deliver` e `Cancel` (GET de confirmação com `GetSummaryAsync`; POST que devolve `DeliverOutcome` ou `CancelOutcome`: sucesso, não encontrada ou `DeliveryConflict`, que cobre a recusa por estado e o
  `xmin`, com mensagem única; a entrega bem-sucedida redireciona ao início). Formulários que alteram dados levam `data-prevent-double-submit` (jQuery em `site.js`). `ListAsync` ajusta o próprio filtro (busca aparada, página dentro do intervalo) para a tela mostrar o que foi aplicado; o balcão usa `CountPendingAsync` e `ListRecentPendingAsync`.
- **Detalhes e assinatura (Etapa 14, D-035):** `GET Deliveries/Details/{id}` (somente leitura; `Operator` e `Admin`; 404 se não existir) mostra os dados da encomenda, as datas no fuso do condomínio e o bloco de entrega ou de cancelamento; `GetDetailsAsync` devolve `DeliveryDetails` com os nomes de quem agiu (subconsultas em `AspNetUsers`, só `UserName`) e `HasSignature`. Na entrega (`Deliver`, formulário `multipart/form-data`) a foto da assinatura é **obrigatória**: o controller passa o `Stream` ao `DeliverAsync`, que lê no máximo 5 MiB, confere o tipo pelos primeiros bytes (JPEG ou PNG, nunca por extensão ou `Content-Type`) e grava a assinatura numa segunda gravação da mesma transação; foto inválida devolve `DeliveryInvalidSignature` (uma mensagem no campo). O pedido tem `[RequestSizeLimit]` e `[RequestFormLimits]` de 5 MiB mais 64 KiB, e um script curto na tela recusa foto grande no navegador (quem decide é o servidor). A imagem é servida por `GET Deliveries/Signature/{id}` (`Operator` e `Admin`; `Content-Type` vindo do banco; `no-store`; `X-Content-Type-Options: nosniff`; 404 sem assinatura) e aparece no bloco de entrega dos detalhes; as entregas anteriores à 14.B mostram "Sem assinatura". O nome do arquivo enviado nunca é usado nem gravado.
- **Auditoria:** eventos montados por fábricas estáticas em `AuditEvent` (sem interceptor). `DeliveryService.CreateAsync` usa transação explícita
  com **dois** `SaveChanges` (o `Id` nasce no `INSERT`); `CancelAsync` (um único `SaveChanges`, que já é transacional), `DeliverAsync` (transação explícita com **dois** `SaveChanges`: entrega e auditoria, depois a assinatura) e as operações administrativas de usuário gravam a
  mudança e o evento na mesma transação. Uma variável `nowUtc` por operação. `AuditController` (só `Admin`, só `GET`) lista com
  filtros por ação e período e mostra quem agiu e o alvo.
- **Relatório de encomendas (Etapa 8B, D-027):** `ReportsController` (só `Admin`; link em "Administração"). `GET Reports/Deliveries` mostra o formulário (status, De e Até; sugere o mês anterior). O `POST` (com `[ValidateAntiForgeryToken]` e `no-store`, porque grava na auditoria) exige as duas datas e valida o período (De ≤ Até, no máximo 366 dias contando as duas pontas, em `DeliveryReportPeriod`, checado no controller e de novo no serviço) e chama `DeliveryService.ExportReportAsync`: a consulta privada `ListForReportAsync` (reaproveita o `ApplyFilter`; encomendas **recebidas** no período, datas inclusive em dias de Brasília, do mais antigo ao mais recente, sem paginação e sem `Description`), `DeliveryReportWorkbook.Build` (aba "Encomendas"; nove colunas; datas como data do Excel em horário de Brasília; todo texto como célula de texto; larguras fixas, cabeçalho em negrito, linha congelada e autofiltro), o evento `DeliveryReportExported` (um único `SaveChanges`) e só então devolve o `.xlsx` (`encomendas_AAAA-MM-DD_a_AAAA-MM-DD.xlsx`, com `nosniff`). Se a auditoria falhar, não há download. O arquivo é gerado na hora e **não é guardado** no servidor. Ficam de fora a descrição, o motivo do cancelamento, quem registrou, quem entregou e a imagem da assinatura. Sem migração.
- **Usuários (`UsersController`, só `Admin`; D-029):** lista (uma consulta, papel por subconsulta), criar, desativar e
  reativar, trocar papel e **redefinir senha**. Toda a lógica de escrita está no `UserAdministrationService`, atrás do `IUserAdministrationService` (D-034; o controller ainda consulta o `AppDbContext` para a lista e as telas de confirmação): cada operação administrativa usa transação explícita, devolve uma **union** de resultados (`CreateUserOutcome`,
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
- **Modelos com senha (D-034):** nenhum sobrescreve o `ToString`. `LoginViewModel` e `ChangePasswordViewModel` são `class`: são argumentos de action, e o MVC registra os argumentos com `ToString` no nível `Trace`; o `ToString` padrão de uma classe só mostra o nome do tipo. `UserCreated`, `UserCreatedViewModel`, `PasswordReset` e `PasswordResetViewModel` são `record`, e o `ToString` deles **imprime a senha temporária**: nunca logar nem interpolar (risco aceito, com comentário no código).
- **Mensagem de login:** única para credencial inválida, bloqueio temporário e conta desativada.

## Configuração, ambiente e dependências

- **.NET 11 SDK**; pacotes em `11.0.0` (`Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`,
  `Microsoft.AspNetCore.Identity.EntityFrameworkCore`, `EFCore.NamingConventions`); `dotnet-ef` 11.0.0 global (D-013). O relatório usa o **ClosedXML 0.105.1** (MIT; versão fixa; a versão no `.csproj` não foi conferida pelo assistente); `SixLabors.Fonts` entra só como dependência transitiva.
  Testes: NUnit 5.0.0, NUnit3TestAdapter 6.3.1, `Microsoft.NET.Test.Sdk` 18.12.0, `NUnit.Analyzers` 4.15.0 e
  `coverlet.collector` 10.1.1 (os dois últimos vieram do template).
- **Segredos:** `ConnectionStrings:Default`, `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword` em User Secrets no
  desenvolvimento (só carregados em `Development`) e em variáveis de ambiente em produção; nunca em `appsettings*.json`.
- **Banco de desenvolvimento:** PostgreSQL 18.6 em Docker, banco `condopackages_dev`, usuário `postgres` (só desenvolvimento).
- **Interface (D-033):** celular primeiro; `flatly.min.css` e depois `site.css` (fonte, área de toque, cores, menu), com o JS
  do Bootstrap; jQuery para validação e bloqueio de duplo envio. Navbar "Portaria" no `_Layout` e `_LoginPartial`, com
  "Administração" só para `Admin`; no celular os grupos aparecem abertos.
- **Testes** (52 execuções esperadas; "verdes" por relato, sem a contagem colada): `Audit/AuditEventsTest` (10), `Deliveries/DeliveryTransitionsTests` (7), `Deliveries/SignatureImageValidatorTests` (21), e em `Users/`:
  `LastAdministratorRuleTests` (6), `UserStatusExtensionsTests` (5), `TemporaryPasswordGeneratorTests` (2) e `RolesTests` (1).
  Só lógica pura; sem testes de integração (D-028) nem teste das regras de autorização. O relatório não tem teste automatizado da orquestração nem da auditoria; o teste opcional `DeliveryReportWorkbookTests` (`=1+1` como texto) foi entregue, mas não se sabe se está no repositório.

## Implantação (Render, PoC)

Um Web Service com Docker (`CondoPackages.Web/Dockerfile` e `.dockerignore` na raiz; imagens `sdk:11.0` e `aspnet:11.0`) e um PostgreSQL do
Render. O Render encerra o TLS e repassa HTTP; `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` recupera o esquema original.
Porta 10000 (`ASPNETCORE_HTTP_PORTS`). Configuração só por variáveis de ambiente; migrações aplicadas da máquina local.
As chaves do Data Protection **não** são persistidas. Procedimento em `checkpoints/STEP-10.md`. A migração `AddDeliverySignatures` precisa ser aplicada no banco do Render **antes** de publicar o código da Etapa 14. O relatório `.xlsx` ainda não foi gerado no contêiner (imagem sem fontes instaladas; as larguras de coluna são fixas por esse motivo).

## Pontos de atenção conhecidos

- Página de auditoria: os eventos de usuário mostram só "Usuário" como alvo (o `EntityId` não aparece); decisão do responsável.
- Sem rate limiter por IP (só o bloqueio por conta) e sem CSP; a medição do `X-Frame-Options` não foi informada. Reavaliar antes de dados reais.
- Sem página de privacidade (a `Privacy` do template foi removida); o texto (LGPD) é do condomínio.
- O bootstrap consulta os papéis na inicialização: sem migrações aplicadas, a aplicação não sobe.
- Sem teste automatizado: a atomicidade da auditoria, a contagem de administradores do serviço, o `>=` do `ToUserStatus`, a orquestração dos serviços (unions, `xmin`) e a ausência da senha no `ToString` dos modelos de entrada (riscos aceitos, D-028, D-029 e D-034).
- `UsersController` e `AuditController` ainda consultam o `AppDbContext` (leituras), fora do escopo do D-034.
- O administrador do bootstrap não é obrigado a trocar a senha (procedimento no `STEP-10.md`).
- Publicação é PoC: sem persistência das chaves do Data Protection e sem backup (D-031).
- Sem `AutoValidateAntiforgeryToken` global (retirado de propósito em 16/12/2026): uma ação de escrita nova sem `[ValidateAntiForgeryToken]` fica sem proteção, e nenhum teste falha nesse caso.
- Nenhum cabeçalho de segurança é configurado no `Program.cs`; só a ação da imagem define o `nosniff`.
- **Espaço:** as fotos têm ~3,5 MB em média (medição do responsável) e ficam no PostgreSQL; resolver antes de dados reais (D-036, retenção ou mais espaço). A retenção das imagens está pendente com o responsável.
- Sem teste automatizado: a atomicidade do `DeliverAsync` com duas gravações e o comportamento do limite do pedido.

- **Relatório:** o `.xlsx` sai do sistema com nomes e apartamentos de até 366 dias; a retenção e o descarte do arquivo baixado são do condomínio (a confirmar com o responsável). Sem teste automatizado: o `ExportReportAsync` (lista, arquivo e auditoria) e o conteúdo do `new_values` (nada impede dado pessoal ali). As licenças das dependências transitivas, exceto `SixLabors.Fonts`, não foram conferidas.
- **Achado:** o `DeliveryService` ainda tem a sobrecarga pública `DeliverAsync(actor, id, name)` sem assinatura, que não está na interface (inalcançável pelo DI, mas contorna a assinatura obrigatória); decisão pendente.

## Ainda NÃO implementado (propostas)

Módulo de chaves das áreas comuns (Etapa 15, com relatório próprio); `TimeProvider` injetado e a unificação de `Deliver` e `Cancel` (D-026, não aprovados); otimização das imagens com Magick.NET (D-036); persistência das chaves do Data Protection.
