# Handoff — retomada em nova conversa

_Última atualização: 06/12/2026 — Etapas 1 a 7 concluídas (a Etapa 6 foi confirmada em 23/11/2026 e a **Etapa 7 em
28/11/2026, com a ressalva do critério 2**: a falha da auditoria sem gravação parcial só foi provada no `Create`, por
relato, e não tem teste automatizado). **Etapa 8 em andamento: 8.1 a 8.6c concluídos** (D-029 **Fixada** em 29/11/2026;
`dotnet test` de 06/12/2026: **31 de 31**, saída colada). Os testes de integração com Testcontainers foram declinados por
ora (D-028, revisões). O projeto está em **.NET 11 / EF Core 11** (D-002 revisado em 23/11/2026). O `ARCHITECTURE.md` foi
refeito em 28/11/2026 (**o arquivo enviado em 29/11/2026 era a versão antiga: conferir no disco**). **O próximo é o 8.7
(redefinir e alterar senha, troca forçada).**_

> **Nomes de código (D-023):** desde 09/11/2026, `Package`/`Packages` passaram a ser `Delivery`/`Deliveries` (modelo,
> ViewModel, controller, views e pastas). O projeto e o banco continuam `CondoPackages`/`condopackages_dev`. Este
> documento já usa os nomes novos; os checkpoints antigos mantêm os nomes da época. **A tabela agora é `deliveries`:** a
> migração `RenamePackagesTableToDeliveries` (10/11/2026) a renomeou; textos antigos que diziam "continua `packages`"
> foram corrigidos (Correção do D-023, 12/11/2026). O enum é `DeliveryStatus`.

## 1. Objetivo do projeto

Sistema web simples de **controle de encomendas** recebidas na portaria de um condomínio, para substituir o caderno
físico. Porteiros (`Operator`) e administradores (`Admin`) registram, consultam e marcam encomendas como entregues, com
histórico de auditoria. Foco exclusivo em encomendas.

## 2. Stack e restrições obrigatórias

- C#, ASP.NET Core 11 (STS; D-002 revisado em 23/11/2026), **MVC com Controllers + Views** (não Razor Pages), Bootstrap do template padrão.
- EF Core + PostgreSQL (provedor Npgsql); ASP.NET Core Identity com cookies; NUnit; Git; Render como opção de
  hospedagem (a avaliar na Etapa 10 com documentação oficial atual).
- **Ambiente:** somente Claude Web gratuito (claude.ai). O assistente **não** acessa meu computador, não executa
  comandos, não faz commits nem deploy. Eu crio os arquivos e rodo tudo localmente. IDE: JetBrains Rider.
- Sem frontend separado, API independente, microsserviços, filas, cache, CQRS/MediatR, abstrações sem necessidade.
- Responder em português brasileiro, em etapas pequenas, parando ao fim de cada etapa. Sugerir mensagens de commit em
  português (prefixo Conventional Commits em inglês, D-014).
- Nunca pedir senhas, tokens, strings de conexão reais ou dados reais de moradores.
- **Preferências de trabalho:** sou desenvolvedor back-end e uso a conversa como um tutor particular; gosto de entender o
  porquê. Prefiro soluções **simples** e proporcionais ao porte do sistema; testes complexos demais foram rejeitados
  (D-021). Estilo de testes, quando voltarem: NUnit, AAA, nomes `Should_ExpectedBehavior_When_StateUnderTest`.

## 3. Estado real da implementação

- **Etapas 1 a 5 concluídas** (01/11, 02/11, 04/11, 08/11 e 12/11/2026; a maior parte por relato). A **Etapa 4 foi
  confirmada por mim em 08/11/2026** e a **Etapa 5 em 12/11/2026**, com os critérios atendidos por relato e sem testes
  automatizados (D-021).
- **Etapa 6 concluída (15/11 a 22/11/2026) e confirmada em 23/11/2026:** 6.1 (D-025), 6.2, 6.3, 6.4, 6.5a a 6.5d e 6.6a a 6.6d; ver a seção 4 e `checkpoints/STEP-06.md`.
- **Etapa 7 concluída (23/11 a 28/11/2026) e confirmada em 28/11/2026, com ressalva:** ver a seção 4 e `checkpoints/STEP-07.md`.
- **Etapa 8 em andamento (29/11 a 06/12/2026):** 8.1 a 8.6c concluídos; ver a seção 4 e o D-029 em `DECISIONS.md`.
- **Banco:** PostgreSQL **18.6** (Alpine) em Docker (`localhost:5432`), banco `condopackages_dev`, usuário `postgres`
  (somente desenvolvimento). Migrações aplicadas: `InitialCreate`, `AddIdentity`, `AddPackageRegistrationFields` e
  `RenamePackagesTableToDeliveries` (10/11/2026), `AddDeliveryAndCancellationFields` (15/11/2026, `20261115131647`), `AddAuditEvents` (24/11/2026, `20261124214236`) e `AddMustChangePassword` (29/11/2026, `20261129205045`).
- **Pacotes** (`CondoPackages.Web.csproj`, conferido em 23/11/2026; `net11.0`): `Npgsql.EntityFrameworkCore.PostgreSQL`
  `11.0.0`, `Microsoft.EntityFrameworkCore.Design` `11.0.0`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore` `11.0.0`,
  `EFCore.NamingConventions` `11.0.0` (snake_case), sem trava exata de versão. `dotnet-ef` 11.0.0 (conferido em
  24/11/2026), global, sem manifest.
- **Projeto de testes** (conferido em 23/11/2026; `net11.0`): NUnit 5.0.0, NUnit3TestAdapter 6.3.1,
  `Microsoft.NET.Test.Sdk` 18.12.0, `coverlet.collector` 10.1.1, `NUnit.Analyzers` 4.15.0, com
  `<Using Include="NUnit.Framework"/>`. **Seis classes de testes:** `DeliveryTransitionsTests` (D-025, item f), `AuditEventsTest` (D-028 e D-029: fábricas de
  evento de encomenda e de usuário), `TemporaryPasswordGeneratorTests` (2 execuções), `RolesTests` (1),
  `UserStatusExtensionsTests` (5 execuções) e `LastAdministratorRuleTests` (6 execuções, 8.5a): **31 de 31** em
  06/12/2026 (saída colada; eram 10 de 10 em 27/11, 17 de 17 depois do 8.3, 20 de 20 depois do 8.4a e 25 de 25 depois do 8.4b). A contagem por classe não foi conferida: o
  teste da guarda (`Should_Throw_When_DeliveryHasNoId`) não está no `AuditEventsTest.cs` enviado. Os 19 testes do
  ViewModel foram removidos (D-021). **Não** lista `NSubstitute` nem `Testcontainers.PostgreSql`.
- **User Secrets:** `UserSecretsId` ativo. A string de conexão local **não** está documentada aqui (revisão do D-012). O
  User Secrets guarda também `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword`.
- **Registro do `AppDbContext` no `Program.cs`:**
  `AddDbContext<AppDbContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Default")).UseSnakeCaseNamingConvention())`.
- **Modelo de dados:**
  - `Delivery` (tabela `deliveries`): `Id`, `Apartment` (20), `RecipientName` (200), `Carrier` (100, opcional), `TrackingCode` (50, opcional),
    `Description` (200, opcional), `ReceivedAtUtc`, `ReceivedByUserId` (`string`, FK para `AspNetUsers.Id`, `Restrict`,
    sem propriedade de navegação) e `Status` (`Pending`/`Delivered`/`Cancelled`, gravado como texto, 20).
    **Etapa 6 (D-025, aplicada em 15/11/2026):** `DeliveredAtUtc`, `DeliveredByUserId` (FK `Restrict`), `CollectedByName` (200), `CancelledAtUtc`, `CancelledByUserId` (FK `Restrict`) e `CancellationReason` (500), todas
    anuláveis, mais `Version` (`uint` com `[Timestamp]`, mapeada para o `xmin` do PostgreSQL, **sem coluna**). As FKs de usuário são `text`, como `AspNetUsers.Id`. As regras de transição estão nos métodos `TryMarkAsDelivered` e `TryCancel` da própria `Delivery` (só `Pending` muda de estado).
  - `AuditEvent` (tabela `audit_events`, D-028, migração `AddAuditEvents`): `Id` (`long`, identity), `OccurredAtUtc`, `UserId`
    (`string?`, FK `Restrict`), `Action` (`AuditAction`, gravado como texto: `DeliveryCreated`, `DeliveryDelivered`,
    `DeliveryCancelled` e, desde 29/11/2026, `UserCreated`, `UserDeactivated`, `UserReactivated`, `UserRoleChanged` e
    `UserPasswordReset`), `EntityType` (50), `EntityId` (**texto**, 50, sem FK), `OldValues` e `NewValues` (`jsonb`) e
    `Reason` (500). Sem `Version`: só é inserido.
  - Identity: `ApplicationUser : IdentityUser` (chave `string`; **desde 29/11/2026** com `MustChangePassword`, `bool` `NOT NULL
    DEFAULT false`, coluna `must_change_password`, ainda sem uso até o 8.7), `IdentityRole`; 7 tabelas `AspNet*` em
    PascalCase (D-017).
- **`AppDbContext : IdentityDbContext<ApplicationUser>`**, com `base.OnModelCreating` primeiro e
  `ApplyConfiguration(new ...)` **uma a uma** (D-010, revisão de 29/11/2026; **não** `ApplyConfigurationsFromAssembly`; configuração nova precisa ser registrada à mão): a configuração fica em
  `Data/Configurations/DeliveryConfiguration.cs` e `AuditEventConfiguration.cs`, com números literais nos limites
  (D-020). `DbSet`s: `Deliveries` e `AuditEvents`.
- **Identity (`Program.cs`):** `AddIdentity<ApplicationUser, IdentityRole>`, senha mínima de 10 caracteres, bloqueio de
  5 tentativas por 5 minutos, cookie de 12 horas com renovação deslizante (`SecurePolicy = Always` fora de
  `Development`). Login por **nome de usuário**. Sem `AddDefaultTokenProviders()`. **Ordem do pipeline:** `UseRouting`,
  `UseAuthentication` (chamado de forma explícita desde 29/11/2026), `UseAuthorization`. Trocar a ordem faz o login
  "funcionar" e toda página protegida redirecionar ao login (incidente do 8.2).
- **Login/logout:** `AccountController`, `LoginViewModel`, views e `_LoginPartial`. Sem cadastro público.
- **Autorização por papéis, não por claims:** `Roles` (constantes `Admin`, `Operator`, `OperatorOrAdmin`). `Admin`
  **não** recebe também o papel `Operator`. **Todo controller novo precisa do seu próprio `[Authorize]`** (não há
  política global). `HomeController` e `DeliveriesController` usam `[Authorize(Roles = Roles.OperatorOrAdmin)]`.
- **Cadastro de encomendas (Etapa 4, D-020):** `DeliveriesController` com `GET Create` e `POST Create`
  (`[ValidateAntiForgeryToken]`); `CreateDeliveryViewModel` (record) só com os 5 campos do formulário; o servidor define
  `ReceivedAtUtc`, `Status` e `ReceivedByUserId` (claim `NameIdentifier`); `Trim` e opcional em branco vira `NULL`;
  Post/Redirect/Get com `TempData["Success"]`; view `Views/Deliveries/Create.cshtml`.
- **Listagem (Etapa 5, D-024):** `GET /Deliveries` (`Index`) lista **todos os status**, 20 por página (fixo no servidor),
  paginação por offset no banco (`PagedResponseOffSet<T>`, `Skip((página - 1) * 20)`/`Take(20)`), ordem por
  `ReceivedAtUtc` e `Id` decrescentes, projeção `DeliveryListItem` **sem `Description`**. Filtros por GET (`search`,
  `status`, `from`, `to`, `page`) em `DeliveryListFilter`: busca única com `ILike` ("contém") em `Apartment` **ou**
  `RecipientName` (só `Trim`; `%`, `_` e `\` escapados); período em **dias do horário de Brasília**
  (`America/Sao_Paulo`, `CondominiumTime`), com as duas pontas inclusivas; `From` > `To` ignora o período e mostra erro.
  A view tem formulário GET, links da paginação que preservam os filtros, dois estados vazios (com o link "Limpar filtros" dentro do alerta) e a data exibida em
  horário de Brasília (cabeçalho "Recebida em (Brasília)"). Desde o 6.5c: o campo de busca tem `maxlength="200"` e
  `filter.Search` passa por `NullIfBlank` (Trim) no início da `Index`; as datas dos filtros e dos links da paginação usam
  `yyyy-MM-dd`. Desde o 6.5d, a tabela tem a coluna "Retirado por" (`CollectedByName`, sem join).
- **Entrega (Etapa 6, 6.3, por relato):** `GET /Deliveries/Deliver/{id}` mostra a confirmação (apartamento e destinatário
  lidos do banco com `Where` + `Select` + `AsNoTracking`; `404` se não existir; redireciona à listagem com a mensagem de
  conflito se a encomenda não estiver `Pending`). O `POST` (`[ValidateAntiForgeryToken]`) carrega a entidade com
  `FindAsync`, valida o `DeliveryViewModel` (só `CollectedByName`: obrigatório, 200), aplica `Trim`, chama
  `TryMarkAsDelivered(nome, userId, DateTime.UtcNow)` e `SaveChangesAsync`. A recusa pela regra de estado e a
  `DbUpdateConcurrencyException` mostram a **mesma mensagem** (`ConflictMessage`) e redirecionam ao `Index`; o sucesso
  grava `TempData["Success"]`. Apartamento e destinatário chegam à view por `ViewData` (`SetDeliverySummary`). O `Index`
  exibe `TempData["Success"]` e `TempData["Error"]`. O log do console mostra o
  `UPDATE ... WHERE id = @p4 AND xmin = @p5 RETURNING xmin`. Os botões da listagem existem desde o 6.5a.
- **Cancelamento (Etapa 6, 6.4, por relato):** `GET /Deliveries/Cancel/{id}` e `POST` no mesmo molde da entrega.
  `CancelViewModel` só tem `CancellationReason` (obrigatória, 500, `[param: ...]`); o `POST` carrega a entidade com
  `FindAsync`, aplica `Trim`, chama `TryCancel(motivo, userId, DateTime.UtcNow)` e trata a recusa e a
  `DbUpdateConcurrencyException` com a mesma `ConflictMessage`; sucesso: "Encomenda cancelada com sucesso.". Nada é
  apagado: o `Status` vira `Cancelled` e as colunas de cancelamento são preenchidas. A tela `Cancel` tem um aviso amarelo
  de que o cancelamento é definitivo e um `<textarea>` com `maxlength="500"`.
- **Botões e duplo envio (6.5a e 6.5b, por relato):** a coluna "Ações" do `Index` mostra "Entregar" e "Cancelar"
  (links GET para as telas de confirmação, com `aria-label` por apartamento) **só nas linhas `Pending`**; esconder o botão é
  conveniência, a proteção real é o servidor. O bloqueio de duplo envio usa `data-prevent-double-submit` nos formulários
  (`Deliver`, `Cancel` e, conforme enviado, `Create`) e um trecho de **jQuery** em `wwwroot/js/site.js` (o template já
  carrega o jQuery por causa da validação): desabilita o botão de envio depois que a validação passa e o reabilita ao
  restaurar a página pelo Voltar do navegador (`pageshow`). Não substitui o `xmin` nem o `Try...`.
- **Auditoria (Etapa 7, D-028):** os eventos são montados por métodos estáticos em `AuditEvent` (`ForDeliveryCreated`,
  `ForDeliveryDelivered`, `ForDeliveryCancelled`, estes dois via `ForStatusChange`), sem interceptor. A guarda `RequiredId`
  lança exceção se a encomenda não tem `Id`. **`Create`:** transação explícita (`BeginTransactionAsync`) com **dois**
  `SaveChanges` (o `Id` nasce no `INSERT`) e `Commit`. **`POST Deliver` e `POST Cancel`:** `Add(evento)` depois do `Try...`
  e **um** `SaveChanges` (se o evento falhar, a mudança volta; um conflito de `xmin` desfaz também o evento); cada action
  usa **uma única variável `nowUtc`**. `OldValues`/`NewValues` só com `apartment` e `status` (sem dados pessoais); a
  justificativa vai em `Reason`. **Consulta (7.6a):** `AuditController` (`[Authorize(Roles = Roles.Admin)]`, só `GET`),
  filtros `ActionType` (não `Action`: valor de rota do MVC) e período em horário de Brasília, 20 por página, `LEFT JOIN`
  com `AspNetUsers` depois da paginação; `AuditActionExtensions.ToLabel()`. **View `Views/Audit/Index.cshtml` e link "Auditoria" no menu (só `Admin`): concluídos no 7.6b (por relato).**
  **Correção (29/11/2026):** até o 8.2 a coluna "Usuário" mostrava "—" em todas as linhas (o `select` nunca atribuía
  `UserName`); desde o 8.2 o `AuditListItem` tem `UserName` e `EntityType` e a view tem a coluna "Alvo" (`TargetLabel`).
  **Ações de usuário (8.3):** fábricas `ForUserCreated`, `ForUserDeactivated`, `ForUserReactivated`, `ForUserRoleChanged` e
  `ForUserPasswordReset` (esta sem valores; nunca senha, hash ou stamp), constantes em `AuditEntityTypes` (`Delivery`,
  `User`) e o rótulo "Encomenda entregue" (antes "Entregada registrada").
- **Gerenciamento de usuários (Etapa 8, em andamento; D-029):** `Services/Users/UserAdministrationService.cs`
  (`AddScoped`, classe concreta, **sem interface**; recebe `AppDbContext`, `UserManager<ApplicationUser>` e `ILogger`).
  `CreateAsync(actorUserId, userName, role)` valida o papel contra `Roles.Assignable`, gera a senha temporária
  (`TemporaryPasswordGenerator`: 16 caracteres, `RandomNumberGenerator`, uma de cada classe, sem `0 O 1 l I`), cria o usuário com
  `MustChangePassword = true`, atribui o papel e grava o evento `UserCreated`, tudo numa **transação explícita**
  (qualquer saída sem `CommitAsync` desfaz tudo; **hipótese confirmada por relato no 8.4d**). O resultado é a **union**
  `CreateUserOutcome` (`UserCreated(UserId, TemporaryPassword)`, `InvalidRole`, `InvalidUserName`, `DuplicateUserName`,
  `UnexpectedFailure`), com `ToString` de `UserCreated` que não imprime a senha. O serviço traduz o vocabulário do Identity
  (só depois do `CreateAsync` do `UserManager`) e registra os códigos inesperados no log. `Roles.Assignable` é a lista fechada
  (`Admin`, `Operator`; `OperatorOrAdmin` não entra). O `MustChangePassword` não é aplicado por nada até o 8.7: **nenhuma conta real antes disso**.
- **Desativar e reativar (8.5, 06/12/2026):** `DeactivateAsync` e `ReactivateAsync` no `UserAdministrationService` (uma
  union por operação: `DeactivateUserOutcome` e `ReactivateUserOutcome`). Desativar = `LockoutEnd = UserLockout.DeactivatedUntil`
  + `UpdateSecurityStampAsync` + evento `UserDeactivated`, numa transação; o cookie é revalidado a cada **1 minuto**
  (`SecurityStampValidatorOptions`, no `Program.cs`, depois do `AddIdentity`), então a sessão cai na primeira requisição
  depois disso. Ordem das verificações: própria conta, existência, estado, regra do último administrador
  (`LastAdministratorRule`, função pura; a contagem usa `GetUsersInRoleAsync` e `ToUserStatus`). Reativar só quem está
  `Deactivated`, zera `AccessFailedCount` e também recusa a própria conta. `UsersController`: `Deactivate` (GET com tela de
  confirmação e POST com `[ActionName("Deactivate")]`, método `DeactivateConfirmed`) e `Reactivate` (POST direto da lista); a
  lista tem a coluna "Ações" ("Sua conta" na linha de quem está logado). Mensagem de login **única**: "Usuário ou senha
  inválidos, ou acesso indisponível. Se precisar, fale com o administrador." **Convenção: um tipo por arquivo**
  (`UserDeactivated`, `UserReactivated`, `UserNotFound`, `CannotActOnOwnAccount`, `LastFunctionalAdmin`,
  `AlreadyDeactivated`, `NotDeactivated`).
- **Trocar papel (8.6, 06/12/2026):** `ChangeRoleAsync` no `UserAdministrationService` (`ChangeRoleOutcome`, com os resultados
  novos `UserRoleChanged` e `RoleUnchanged` e os já existentes `InvalidRole`, `UserNotFound`, `CannotActOnOwnAccount`,
  `LastFunctionalAdmin` e `UnexpectedFailure`). Ordem: papel válido (`Roles.Assignable`), própria conta, existência,
  "exatamente um papel" (senão `UnexpectedFailure` e log), mesmo papel, regra do último administrador (só ao rebaixar um
  administrador funcional). Grava, numa transação, `RemoveFromRoleAsync`, `AddToRoleAsync`, `UpdateSecurityStampAsync` (o
  cookie carrega o papel: a sessão cai e o login traz o papel novo) e o evento `UserRoleChanged`. A contagem de
  administradores funcionais é o método privado `CountFunctionalAdminsAsync` (usado também pelo `DeactivateAsync`).
  `UsersController`: `ChangeRole` GET e POST (resumo por `ViewData`, reconsultado pelo servidor quando o POST volta com
  erro); `ChangeRoleViewModel` só com o `Role`; `Views/Users/ChangeRole.cshtml`. A lista tem "Trocar papel" em todas as
  linhas menos na própria e mostra o papel por `Roles.ToLabel` ("Admin"/"Operator"; a `RoleLabel` da view foi removida).
- **Criar usuário (8.4c, 29/11/2026; por relato):** `UsersController.Create` GET e POST. Modelos separados por direção:
  `CreateUserViewModel` (**request**: `UserName` com `^\S{3,50}$`, `Role` obrigatório; o `Role` só é verificado como
  preenchido, e o serviço revalida contra `Roles.Assignable`) e `UserCreatedViewModel` (**response**: nome, papel e senha
  temporária; `ToString` sem a senha; nunca é parâmetro de action). O POST tem `[ValidateAntiForgeryToken]` e
  `[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]` (só cabeçalhos; sem middleware de cache) e
  consome a union com um `switch` com braço final `_ => throw` (**sem** `WarningsAsErrors`: decisão do responsável, risco
  aceito no D-029). Cada erro vai para o campo certo; `UnexpectedFailure` mostra mensagem genérica. A senha é mostrada em
  `Views/Users/Created.cshtml` **uma única vez**, devolvida direto do POST (sem redirecionar e sem `TempData`). A lista tem
  o botão "Criar usuário"; `Roles.ToLabel` dá "Admin"/"Operator" (corrigido em 06/12/2026: o texto antigo dizia "Administrador"/"Operador"). Teste manual com o `Operator` `porteiro1` e a
  prova de falha da transação: 8.4d (por relato).
- **Lista de usuários (8.4b, 29/11/2026):** `UsersController.Index` (`[Authorize(Roles = Roles.Admin)]`, só `GET`) devolve
  `IReadOnlyList<UserListItem>` (`Id`, `UserName`, `Role`, `Status`, `MustChangePassword`) por **uma única consulta**, com
  subconsulta correlacionada para o papel (SQL conferido no console). A situação vem de `ToUserStatus(lockoutEnd, nowUtc)`
  (função pura em `UserStatusExtensions`): `Active` (sem bloqueio ou já expirado), `Deactivated` (`LockoutEnd >=
  UserLockout.DeactivatedUntil`, 31/12/9999 UTC; **revisão do item 4 do D-029**) e `TemporarilyLocked`. A view
  `Views/Users/Index.cshtml` mostra Usuário, Papel (por `Roles.ToLabel`: "Admin"/"Operator"), Situação (selo) e Senha (selo "Temporária" se
  `MustChangePassword`); o link "Usuários" está no menu, só para `Admin`. Sem paginação (D-029, escolha A). **Risco aceito:**
  nenhum teste protege o `>=` do `ToUserStatus` (ver o D-029).
- **Menu (`_Layout.cshtml`):** "Início", "Listar encomendas", "Registrar encomenda" e "Privacidade", só para
  `Operator`/`Admin` (`User.IsInRole`); o `[Authorize]` do controller é a proteção real. O link está aplicado (conferido
  no código enviado em 15/11/2026); o rótulo é "Listar encomendas", não "Encomendas". A página `Privacy` do template
  continua em inglês.
- **Bootstrap (`Data/IdentityBootstrap.cs`):** chamado logo depois de `Build()`. Cria os papéis e, só se não houver
  nenhum `Admin`, o administrador inicial a partir de `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword`.
- **Não existe:** as telas de redefinir/alterar senha (existem a lista `/Users` e a criação de usuário), `services` para encomendas (a orquestração de encomendas fica nos controllers), relatórios e a maioria dos testes automatizados (ver os testes acima; `dotnet test` de 06/12/2026: 31 de 31, saída colada). Hoje só há o administrador (bootstrap); não
  existe nenhum usuário com o papel `Operator`. A listagem mostra quem retirou (6.5d), mas ainda não mostra qual funcionário registrou ou entregou a encomenda (a página de auditoria, 7.6b, mostrará quem agiu; a listagem continua sem essa coluna).

## 4. Etapa atual e critérios pendentes

**Etapa 8 — Gerenciamento de usuários: EM ANDAMENTO** (desde 29/11/2026). **8.1** decisões (**D-029**, Fixada em
29/11/2026); **8.2** ajustes prévios (`return` no GET do `Login`, `UseAuthentication()` explícito e a página de auditoria
com o usuário e o alvo; `dotnet build` e `dotnet test` colados; **incidente:** a ordem `UseAuthorization` → `UseAuthentication`
quebrou o acesso às páginas protegidas, diagnosticado com `curl` e corrigido); **8.3** `MustChangePassword`, migração
`AddMustChangePassword` (script colado e revisado; capturas do banco), cinco ações de auditoria, fábricas `ForUser*` e
`AuditEntityTypes` (**17 de 17** colado); **8.4a** `UserAdministrationService.CreateAsync`, gerador de senha temporária,
`CreateUserOutcome` (union) e `Roles.Assignable` (**20 de 20** colado); **8.4b** `UsersController.Index`, view da lista e link "Usuários" (só `Admin`), `UserStatus` e
`UserLockout.DeactivatedUntil` (**25 de 25** colado; página conferida por captura de tela e SQL colado). **8.4c** criar usuário (`CreateUserViewModel`, `UserCreatedViewModel`, `Create` GET e POST, views `Create` e `Created`, `Roles.ToLabel`; **por relato**);
**8.4d** teste manual com o `Operator` `porteiro1` (acesso negado em `/Users` e `/Audit`, acesso normal em `/Deliveries`) e prova de que a falha
forçada do evento desfaz a criação (**por relato**). **8.5** (06/12/2026): **8.5a** intervalo do cookie de 1 minuto, `LastAdministratorRule` e `LastAdministratorRuleTests` (**31 de 31** colado);
**8.5b** `DeactivateAsync` e `ReactivateAsync`; **8.5c** actions `Deactivate` e `Reactivate`, telas e mensagem única de login; **8.5d** teste manual com o
`porteiro1` (**por relato**, com SQL colado; o caminho `LastFunctionalAdmin` **não foi exercitado**). **8.6** (06/12/2026): **8.6a** `ChangeRoleAsync`, `ChangeRoleOutcome` e a contagem única de administradores funcionais (**31 de 31** colado);
**8.6b** `ChangeRole` GET e POST, view e lista com `Roles.ToLabel` (**31 de 31** colado); **8.6c** teste manual (**por relato**, sem SQL colado;
o `LastFunctionalAdmin` e o papel forjado **não foram informados**). **Próximo: 8.7** (redefinir e
alterar senha, troca forçada), depois 8.8 (testes e `STEP-08.md`). **Nenhuma conta real antes do 8.7.** Ver o D-029 e o
`PROGRESS.md`.

**Etapas 1 a 5 concluídas.** A Etapa 4 foi confirmada por mim em 08/11/2026 e a **Etapa 5 em 12/11/2026**, ambas com o
critério atendido em grande parte por relato e **sem testes automatizados** (D-021).

**Etapa 7 — Auditoria: CONCLUÍDA** (23/11 a 28/11/2026; confirmada pelo responsável em 28/11/2026, **com a ressalva do
critério 2**). **7.1** decisões (D-028); **7.2a** configuração em classes `IEntityTypeConfiguration<T>` (por relato);
**7.2** `AuditEvent` e migração `AddAuditEvents` (script colado e revisado; conferência no banco por relato); **7.3**
auditoria do `Create`; **7.4** da entrega; **7.5** do cancelamento (`SELECT`s colados; atomicidade do `Create` por
relato); **7.6** página de consulta e link no menu (por relato; commit e push feitos); `dotnet test` de 27/11/2026: **10
de 10** (colado). **Ponto de decisão do D-026 (27/11/2026):** sem `DeliveryService` nem extração de `Deliver`/`Cancel` na
Etapa 7. **7.7:** os **testes de integração com Testcontainers foram declinados por ora** (28/11/2026; custo × benefício;
ver o D-028, revisões, com as notas técnicas para quando reabrir). **Ressalva:** a atomicidade da auditoria não tem teste
automatizado; só a falha no `Create` foi provada (por relato), e a prova no `Deliver` e no `Cancel` não foi executada.
**Pendências que não bloqueiam:** o teste das duas abas com a auditoria ligada, sem saída colada (a consulta de
duplicidade de eventos veio vazia, por relato). Ver `checkpoints/STEP-07.md`.

**Etapa 6 — Entrega e cancelamento: CONCLUÍDA** (15/11 a 22/11/2026; confirmada pelo responsável em 23/11/2026). **6.1** (decisões, **D-025**) e **6.2**
(migração `AddDeliveryAndCancellationFields`, token `xmin`); **6.3** (entrega), **6.4** (cancelamento), **6.5a** (botões),
**6.5b** (duplo envio), **6.5c** (divergências das views) e **6.5d** (coluna "Retirado por"), todos por relato. **6.6**
(22/11/2026): **6.6a** `dotnet test` com 6 de 6 passando (**saída colada**); **6.6b** testes manuais (nome vazio e só
espaços, `Trim`, token removido, duas abas) **por relato**, sem saídas coladas; **6.6c** `AsNoTracking` no `GET Cancel`,
mensagem da exceção e `SetDeliverySummary(id, ...)` alinhados no `POST Cancel` e `site.js` ajustado (o comentário
simplificado é **proposital**, escolha do responsável), por relato; **6.6d** documentação. A duplicação `Deliver`/`Cancel`
**não** foi extraída (decidido em 27/11/2026: não extrair na Etapa 7, D-026). Ver a seção 11.

**Pendências que não bloqueiam:** o `UPDATE` do cancelamento e o ramo do `DbUpdateConcurrencyException` (simultaneidade
real) não têm log nem teste, por decisão do D-025 (d); os testes manuais do 6.6b não têm saída colada; o acesso de um
`Operator` só será exercitado após a Etapa 8; testes do ViewModel (D-021) adiados. As divergências restantes entre
documentos e código estão na seção 10.

Histórico: em 09/11/2026 descobriu-se que a migração `AddPackageRegistrationFields` estava vazia e o banco sem as
colunas da Etapa 4; foi refeita, revisada e aplicada (ver "Correção da migração" em `DECISIONS.md`). A melhoria dos
apartamentos (D-022) foi implementada em 09/11/2026, por relato.

## 5. Estrutura de diretórios

Estrutura **no disco**. No `CondoPackages.slnx` e no Rider, os projetos aparecem agrupados nas **pastas de solução**
`src/` e `tests/`, que **não existem como diretórios** (D-003 revisado). Caminhos e comandos usam o disco.

```text
CondoPackages/                 # raiz do repositório local
├── CondoPackages.slnx
├── .gitignore  LICENSE  README.md
├── docs/
│   ├── ROADMAP.md  PROGRESS.md  ARCHITECTURE.md  DECISIONS.md  HANDOFF.md
│   └── checkpoints/STEP-01.md  STEP-02.md  STEP-03.md  STEP-04.md  STEP-05.md  STEP-06.md  STEP-07.md
├── CondoPackages.Web/         # MVC
│   ├── Controllers/           # Home, Account, Deliveries, Audit, Users
│   ├── Views/                 # Home, Account, Deliveries, Audit, Users, Shared (_Layout, _LoginPartial)
│   ├── Data/                  # AppDbContext.cs, IdentityBootstrap.cs, Configurations/ (Delivery, AuditEvent)
│   ├── Models/
│   │   ├── Deliveries/        # Delivery.cs, DeliveryStatus.cs, CreateDeliveryViewModel.cs, DeliveryViewModel.cs, CancelViewModel.cs,
│   │   │                      # ApartmentCatalog.cs, ValidApartmentAttribute.cs,
│   │   │                      # DeliveryStatusExtensions.cs, DeliveryListFilter.cs,
│   │   │                      # DeliveryListItem.cs, DeliveryListViewModel.cs, CondominiumTime.cs
│   │   ├── Audit/             # AuditEvent.cs, AuditAction.cs, AuditActionExtensions.cs, AuditEntityTypes.cs, AuditListFilter.cs,
│   │   │                      # AuditListItem.cs, AuditListViewModel.cs
│   │   ├── Paging/            # PagedResponseOffSet.cs
│   │   ├── Users/             # ApplicationUser.cs, Roles.cs, UserStatus.cs, UserStatusExtensions.cs, UserLockout.cs, UserListItem.cs, CreateUserViewModel.cs, UserCreatedViewModel.cs, DeactivateUserConfirmationViewModel.cs, ChangeRoleViewModel.cs
│   │   └── Account/           # LoginViewModel.cs
│   ├── Services/Users/        # UserAdministrationService.cs, CreateUserOutcome.cs, DeactivateUserOutcome.cs, ReactivateUserOutcome.cs, ChangeRoleOutcome.cs,
│   │                          # LastAdministratorRule.cs, TemporaryPasswordGenerator.cs e os resultados (um tipo por arquivo):
│   │                          # UserDeactivated, UserReactivated, UserNotFound, CannotActOnOwnAccount, LastFunctionalAdmin,
│   │                          # AlreadyDeactivated, NotDeactivated, UserRoleChanged, RoleUnchanged
│   ├── Migrations/            # InitialCreate, AddIdentity, AddPackageRegistrationFields,
│   │                          # RenamePackagesTableToDeliveries,
│   │                          # AddDeliveryAndCancellationFields, AddAuditEvents, AddMustChangePassword
│   ├── wwwroot/
│   ├── Program.cs
│   └── CondoPackages.Web.csproj
└── CondoPackages.Tests/       # NUnit; referencia o projeto Web; DeliveryTransitionsTests, AuditEventsTest, TemporaryPasswordGeneratorTests, RolesTests, UserStatusExtensionsTests, LastAdministratorRuleTests (31 execuções em 06/12/2026)
```

`.idea/` aparece por causa do Rider e não faz parte da arquitetura.

## 6. Arquivos importantes

| Arquivo | Propósito |
| --- | --- |
| `docs/HANDOFF.md` | Este arquivo. |
| `docs/ROADMAP.md` | Etapas, estados, critérios. |
| `docs/PROGRESS.md` | Progresso real e pendências. |
| `docs/DECISIONS.md` | Decisões D-001 a D-029 (com revisões) e pendências de negócio. |
| `docs/ARCHITECTURE.md` | Arquitetura e modelo de dados (refeito em 28/11/2026, Etapas 1 a 7; **a versão enviada em 29/11/2026 era a antiga: conferir no disco**; será atualizado no fechamento da Etapa 8). |
| `docs/checkpoints/STEP-01.md` a `STEP-07.md` | Registro de cada etapa. |
| `CondoPackages.Web/Program.cs` | Configuração da aplicação (Identity, cookie, bootstrap). |
| `CondoPackages.Web/Data/AppDbContext.cs`, `Data/IdentityBootstrap.cs` | Camada de dados e bootstrap. |
| `CondoPackages.Web/Controllers/DeliveriesController.cs`, `Models/Deliveries/` | Cadastro, listagem, entrega e cancelamento de encomendas. |
| `CondoPackages.Web/Controllers/AuditController.cs`, `Models/Audit/` | Auditoria: eventos, fábricas e consulta (só `Admin`). |
| `CondoPackages.Web/Services/Users/` | Administração de usuários: serviço, union de resultados e gerador de senha temporária (Etapa 8). |
| `CondoPackages.Web/Migrations/` | Migrações. |

## 7. Decisões já tomadas (não rediscutir sem motivo)

D-001 MVC monolítico · D-002 .NET 10 LTS (**revisado em 23/11/2026: .NET 11 STS e EF Core 11**) · D-003 nome `CondoPackages`; `src/` e `tests/` são só pastas de solução ·
D-004 código em inglês, UI/docs em pt-BR · D-005 `.slnx` · D-006 testes referenciam o Web · D-007 Rider · D-008 provedor
Npgsql (11.0.0 desde a revisão de 23/11/2026) · D-009 snake_case via `EFCore.NamingConventions` (exceção de nomes de tabela do Identity, D-017) · D-010
configuração inline no `OnModelCreating`, **substituída por `IEntityTypeConfiguration<T>` no 7.2a** (nota de
23/11/2026), registradas **uma a uma** com `ApplyConfiguration(new ...)` (revisão de 29/11/2026) · D-011 PostgreSQL em Docker, `postgres` só em desenvolvimento · D-012 string de conexão fora de arquivo
versionado, chave `ConnectionStrings:Default` (revisado em 03/11/2026) · D-013 `dotnet-ef` global, sem manifest · D-014
commits em pt-BR · D-015 modelo de `Delivery` (antes `Package`; campos de cadastro adicionados na Etapa 4; entrega e concorrência na
Etapa 6) · D-016 Identity pelo núcleo com `AccountController` próprio · D-017 tabelas `AspNet*` · D-018 login por nome de
usuário, senha de 10+, bloqueio de 5 tentativas por 5 minutos, cookie de 12 horas · D-019 papéis e primeiro
administrador por configuração externa; autorização por **papéis** · **D-020** cadastro de encomendas (ViewModel
separado, FK `Restrict`, limites duplicados, normalização, Post/Redirect/Get, menu por papel) · **D-021** testes
automatizados da Etapa 4 adiados · **D-022** dropdown de apartamentos (**Fixada** em 08/11/2026, rótulo `Cobertura`; implementada em 09/11/2026) ·
**D-023** renomeação `Package` → `Delivery` (09/11/2026; **tabela `deliveries`**, corrigido em 12/11/2026) · **D-024**
listagem de encomendas (**Fixada** em 12/11/2026, com a revisão de 12/11/2026: busca única, período em horário de
Brasília, índices adiados) · **D-025** entrega e cancelamento (**Fixada** em 15/11/2026): `Delivered` e `Cancelled` são estados finais; `Operator` e `Admin` entregam e cancelam; seis colunas anuláveis na `Delivery` (FKs `Restrict`); token `xmin` com `[Timestamp]` (só para o duplo clique, sem retry); regras em `TryMarkAsDelivered` e `TryCancel` na própria entidade, sem `DeliveryService`; 4 testes unitários no 6.6; limites 200 e 500 · **D-028** auditoria (**Fixada** em 23/11/2026): escopo = criação, entrega e cancelamento; eventos montados por métodos estáticos em `AuditEvent` (sem interceptor); `Create` com transação explícita e dois `SaveChanges`, entrega e cancelamento com um só; `OldValues`/`NewValues` só com o essencial (sem dados pessoais); consulta só para `Admin`; **sem `DeliveryService` na Etapa 7** (D-026, decidido em 27/11/2026) · **D-029** gerenciamento de usuários (**Fixada** em 29/11/2026): o `Admin` cria `Operator` e `Admin` (lista fechada, um papel por usuário); senha temporária gerada com troca obrigatória (`MustChangePassword`); desativação pelo bloqueio nativo (`LockoutEnd = UserLockout.DeactivatedUntil`, revisto no 8.4b) com derrubada da sessão; "administrador funcional" = `Admin` não desativado, sem ação na própria conta; auditoria na mesma transação (transação explícita); `UserAdministrationService` concreto, **sem interface** (gatilhos para reabrir no D-029), com resultados em **union**; o restante do D-026 e o D-027 seguem **não aprovados**. Detalhes em `DECISIONS.md`.

**Convenções do 6.3 (adendo ao D-025, `DECISIONS.md`):** actions são **verbos** (`Deliver`, no 6.4 `Cancel`) e entidades,
substantivos; o ViewModel de entrada só tem o que o usuário digita (`DeliveryViewModel`, exceção ao critério do verbo por ser o nome definitivo em uso; depois `CancelViewModel`);
apartamento e destinatário vêm do banco por `ViewData`; GET de leitura usa `Where` + `Select` + `AsNoTracking`, e o POST
carrega a entidade com `FindAsync`. Os `POST` sempre redirecionam (Post/Redirect/Get) e a recusa por estado e o conflito de
concorrência mostram a mesma `ConflictMessage`. Formulários que alteram dados levam `data-prevent-double-submit`.

## 8. Comandos relevantes

Na raiz do repositório:

```bash
dotnet build
dotnet test
dotnet run --project CondoPackages.Web
dotnet ef migrations has-pending-model-changes --project CondoPackages.Web
dotnet ef migrations add <Nome> --project CondoPackages.Web
dotnet ef migrations remove --project CondoPackages.Web      # só se a migração ainda NÃO foi aplicada
dotnet ef database update --project CondoPackages.Web
dotnet user-secrets list --project CondoPackages.Web | cut -d= -f1   # só os nomes das chaves; sem o valor
```

Os User Secrets só são carregados no ambiente `Development`. Aplicar as migrações **antes** de executar a aplicação: o
bootstrap consulta os papéis na inicialização. Revisar o conteúdo de **toda** migração gerada antes de aplicar
(`dotnet ef migrations script <de> <para>` mostra o SQL sem tocar no banco) e, depois de aplicar, conferir as colunas em
`information_schema.columns`: `has-pending-model-changes` compara o código com o _snapshot_, não com o banco, e não
detecta migração vazia. Nunca apagar arquivos de migração à mão: usar `dotnet ef migrations remove`.

## 9. Resultados de testes confirmados por mim

- `dotnet build`: OK (relato; saídas coladas em 09/11 e em 11/11/2026).
- `dotnet test` (22/11/2026, **saída colada**): `total: 6, failed: 0, succeeded: 6`, com `CondoPackages.Web` e
  `CondoPackages.Tests` compilando (`Build succeeded`). Antes: em 08/11/2026, 19 testes do ViewModel rodaram (7 passaram
  e 12 falharam por causa do record posicional com `Validator.TryValidateObject`) e foram removidos (D-021).
- Migrações aplicadas. A `AddPackageRegistrationFields` foi **refeita em 09/11/2026** (a original tinha `Up()` vazio),
  com o conteúdo colado e revisado e o `defaultValue: ""` removido à mão.
- Manuais, por relato: login e logout do administrador; anônimo vai ao login; acesso negado por papel; cadastro de
  encomenda válida e inválida; gravação conferida no banco; link no menu.
- **Etapa 5, confirmada por mim em 12/11/2026 (por relato):** listagem, filtros (busca, status, período) e tela
  funcionam. **Saídas coladas (11/11):** `ToTable("deliveries")` no `AppDbContext`; `has-pending-model-changes` sem
  mudanças; as 4 migrações (com `RenamePackagesTableToDeliveries`); `information_schema.tables` (só `deliveries`).
  **Sem saída:** as URLs de teste do 5a, o SQL do console e o `grep` pelos nomes de ViewModel (vazio; não esclarecido).
  Há **45 registros de teste** no banco (`DELETE` autorizado; execução não confirmada).
- **Etapa 6, 6.1 e 6.2 (15/11/2026):** decisões do D-025 aprovadas na conversa. Migração `AddDeliveryAndCancellationFields`
  revisada em 3 tentativas (a 1ª recusada por `IsRowVersion()` gerar a coluna real `version`; a 2ª por `delivered_at` sem o
  sufixo `Utc`) e **aplicada**. **Saídas coladas:** `grep "Version"` no _snapshot_ (`xmin`/`xid`, token de concorrência),
  `information_schema.columns` (15 colunas; as 6 novas `YES`; sem `version`) e `SELECT xmin` (valor 800). `DELETE` dos dados de
  teste **executado** (resta 1 registro `Pending`, id 46). **Sem saída:** `has-pending-model-changes` e `database update`.
- **Etapa 6, 6.3 (17/11/2026, pela data da entrega gravada; por relato; sem saída do `build` colada):** o 6.3a (tela de confirmação) "funcionou
  certinho"; no 6.3b, reabrir a rota de uma encomenda já entregue é bloqueado "como o esperado". **Log do console colado:**
  `SELECT` da entidade com a coluna `xmin` e `UPDATE deliveries SET collected_by_name, delivered_at_utc,
  delivered_by_user_id, status WHERE id = @p4 AND xmin = @p5 RETURNING xmin` (confirma o token de concorrência do 6.2).
  **Não informados:** conferência no banco do registro entregue, validação com nome vazio e só com espaços, teste das
  duas abas, aparência do alerta vermelho e commit.
- **Etapa 6, 6.3 a 6.5b (atualização de 20/11/2026, por relato):** conferência do 6.3 no banco: registro 46 `Delivered`,
  `collected_by_name = Maria`, `delivered_at_utc = 2026-11-17 23:43:04 UTC`, usuário preenchido (o `Trim` não ficou
  provado). 6.4a: build verde, tela correta (print), `Delivered` redireciona com alerta vermelho (os alertas do `Index`
  funcionam), 9999 dá 404, anônimo vai ao login. 6.4b: "build limpo e testes manuais passaram", com print da linha
  "Cancelada" na listagem. 6.5a: "ok e funcionais". 6.5b: teste com *throttling* barrou a duplicação. **Não colados:**
  o `SELECT` do registro cancelado, o `UPDATE` do cancelamento e o detalhe por tela do 6.5b (principalmente o `Create`).
- **Etapa 6, 6.5c e 6.5d (21/11/2026, por relato):** os passos 6.5c-1 a 6.5c-5 e o `[ValidateAntiForgeryToken]` do
  `POST Deliver` foram aplicados, cada um com "deu bom" ou "corrigido"; **sem saída do `build`, prints nem conferência
  individual** (busca por `zzzz`, campo "De" após filtrar, link "Próxima" com `from=yyyy-MM-dd`, token removido, `999`
  forjado). **Colado:** o `SELECT` dos registros 47 e 48 (`Cancelled`, `cancelled_at_utc`, usuário e motivo preenchidos;
  `delivered_at_utc` e `collected_by_name` vazios). Print do responsável: navegador de desenvolvimento em inglês (EUA); os
  dos porteiros estarão em pt-BR (declarado). A divergência `DeliverViewModel` × `DeliveryViewModel` foi resolvida: o nome definitivo é
  `DeliveryViewModel` (informado pelo responsável; sem a saída do `grep`). **6.5d:** opção (a) escolhida e implementada (relato "tudo certo"; sem `build` nem prints colados).
- **Etapa 6, 6.6 (22/11/2026):** 6.6a confirmado pela saída do `dotnet test` (acima). 6.6b: o responsável relatou que
  executou os testes manuais e que o banco está correto ("tudo certo"); **nenhuma saída, print nem SQL foi colado**
  (nome vazio e só espaços, `Trim`, token removido, duas abas). 6.6c: "feito", sem saída do `build`/`test` colada. O
  teste de mutação opcional do 6.6a não foi informado.
- **Etapa 7 (24/11 a 27/11/2026):** **colados:** o script da migração `AddAuditEvents` (revisado) e `dotnet ef --version`
  (11.0.0); o `SELECT` do evento da encomenda 52 (`DeliveryCreated`, instantes iguais, mesmo usuário); o do evento 3
  (`DeliveryDelivered`, com a diferença de 1 µs que levou à correção do `nowUtc`); o do evento 4 (`DeliveryCancelled`, com
  `same_reason`, `same_instant` e `same_user` verdadeiros); `dotnet test` com **10 de 10**; `dotnet build` do 7.6a verde. **Por relato (27/11/2026):** o 7.6b (build ok, listagem e filtro funcionando, commit e push) e a aplicação do `roleResult`.
  **Por relato:** conferência das colunas no banco, prova de atomicidade do `Create`, `DELETE` do evento com
  `entity_id = '0'` e o 7.2a. **Por relato:** a consulta de duplicidade de eventos veio vazia (28/11/2026).
- **Não informados individualmente:** bloqueio por tentativas; anônimo na rota `/Deliveries/Create`; acesso de um usuário
  `Operator` (ainda não existe).

- **Etapa 8 (29/11/2026):** `dotnet build` e `dotnet test` do 8.2 (10 de 10), do 8.3 (17 de 17), do 8.4a (20 de 20) e do 8.4b (**25 de 25**, `Build
  succeeded`): **saídas coladas**. `dotnet ef migrations has-pending-model-changes`: "No changes" (**colado**, 8.3). Script da migração
  `AddMustChangePassword` **colado e revisado**; coluna conferida no banco por **capturas de tela** (`boolean`, `NO`,
  default `false`; administrador com `false`). Login via `curl` (`POST` com `302` e cookie; `GET /` com `302` para o login)
  usado para diagnosticar a ordem dos middlewares; a correção foi confirmada **por relato**. **8.4b:** `/Users` aberta como
  `admin` (captura de tela) e SQL do console colado (uma só consulta, subconsulta do papel traduzida); o acesso anônimo a
  `/Users` foi exercitado no 8.4d. **8.4c e 8.4d (29/11/2026): por relato** do responsável ("foi certinho" / "deu bom"), **sem
  saídas coladas** (conta gratuita): criação do `porteiro1`, cabeçalho `Cache-Control`, validações, auditoria e SQL de
  `audit_events`; acesso do `Operator`; e a prova de falha forçada do evento (criação desfeita). O número do `count` da
  prova não foi informado, e a reversão da edição temporária não foi confirmada (conferir com `git diff`).
- **Etapa 8, 8.5 (06/12/2026):** `dotnet build` e `dotnet test` do 8.5a, 8.5b e 8.5c (**31 de 31** nos três, `Build succeeded`):
  **saídas coladas**. **8.5d, por relato** ("deu bom" nos passos 1 a 7: desativação, sessão derrubada, login recusado com a
  senha correta, reativação e novo login). **SQL colado:** `lockout_enabled` = `true` para `admin` e `porteiro1`;
  `lockout_end` do `porteiro1` = `9999-12-31 00:00:00 +00:00` depois de desativar (e do `admin`, vazio); eventos 7
  (`UserReactivated`, `{"active": false}` → `{"active": true}`) e 6 (`UserDeactivated`, o inverso) em `audit_events`, com o
  `entity_id` do `porteiro1`. **Pulado:** o opcional dos dois administradores (`LastFunctionalAdmin`); o teste de mutação
  da regra pura; a descrição da aparência da lista.
- **Etapa 8, 8.6 (06/12/2026):** `dotnet build` e `dotnet test` do 8.6a e do 8.6b (**31 de 31** nos dois, `Build succeeded`): **saídas
  coladas**. **Por relato:** a abertura da tela e a troca de papel ("deu certo"); o 8.6c ("deu bom, já tinha testado").
  **Não informado / sem saída:** quais passos do roteiro foram feitos, a consulta de `audit_events` para `UserRoleChanged`, o
  papel forjado e o opcional cronometrado do `LastFunctionalAdmin`.

## 10. Erros conhecidos e questões em aberto

- **Etapa 8 (29/11/2026):** (1) **lições:** a ordem do pipeline é `UseRouting`, `UseAuthentication`, `UseAuthorization`; um
  `record` imprime todas as propriedades no `ToString` (por isso `UserCreated` o sobrescreve); o serviço é a fronteira do
  Identity (o mapeamento e o log dos códigos ficam nele); um `[TestCase]` com dois casos conta duas execuções (a previsão do 8.3 foi 16 e
  eram 17); conferir o **código**, e não só o texto: os documentos diziam que a página de auditoria mostrava o usuário e o
  código nunca atribuía o campo. (2) **Em aberto:** o `ARCHITECTURE.md` enviado era a versão antiga; o teste da guarda
  (`Should_Throw_When_DeliveryHasNoId`) não está no `AuditEventsTest.cs` (classe a esclarecer); o `LastFunctionalAdmin`
  sem prova manual (8.5d e 8.6c; resolvidos no 8.5 o intervalo do cookie e a mensagem de login, e no 8.6 o rótulo dos papéis,
  que vale o do código, "Admin"/"Operator"); **nenhuma conta real antes do 8.7**; **risco aceito (8.4b):** nenhum teste protege o `>=` do `ToUserStatus` (trocar por `==`
  não falharia teste algum; gatilho no D-029). (3) **Reorganização futura de pastas pelo Copilot:**
  intenção do responsável, com nove travas registradas nas "Decisões pendentes" do `DECISIONS.md` (por exemplo: não renomear
  valores de enum nem constantes gravados como texto no banco).
- **Etapa 8, lições do 8.4c/8.4d (29/11/2026):** um modelo por direção (request × response); `@` literal no Razor é `@@`;
  `[ResponseCache]` só escreve cabeçalhos; um teste só protege uma decisão se falhar quando ela for violada (o `>=` do
  `ToUserStatus` ficou sem proteção por escolha do responsável, com gatilho no D-029); o `switch` com `_ => throw` e sem
  `WarningsAsErrors` troca o erro de compilação por erro em execução se a union ganhar um caso (risco aceito).
- **Etapa 7 (27/11/2026):** (1) a correção do `roleResult` em `IdentityBootstrap.cs` foi aplicada e commitada (por relato);
  (2) a consulta de duplicidade de eventos (`HAVING count(*) > 1`) veio vazia (por relato, 28/11/2026); o teste das duas
  abas com a auditoria ligada não tem saída colada; (3) **os testes de integração foram declinados por ora**: a atomicidade da auditoria não tem teste
  automatizado, só a falha no `Create` foi provada (por relato), e a prova manual no `Deliver` e no `Cancel` não foi feita;
  reabrir na Etapa 9 ou antes do deploy (D-028, revisões, com as notas técnicas); (4) a guarda chama-se `RequiredId` no
  código; (5) **lições:** o `Create` precisa de dois `SaveChanges` (o `Id` nasce no `INSERT`; com um só, o evento saiu com
  `entity_id = '0'`); uma variável `nowUtc` por operação; o filtro de ação não pode se chamar `Action` (valor de rota do
  MVC); `Add` não acessa o banco, então `AddAsync` é desnecessário. Retenção da auditoria, reforço no banco
  (`REVOKE UPDATE, DELETE`) e o suporte ao .NET 11 no Render: ver o D-028.
- **Divergências entre documentos e código (estado em 21/11/2026):**
  - **Resolvidas no 6.3a** (confirmado em conjunto por relato): o controller usa `CreateDeliveryViewModel` e `Add` (não
    `AddRange`); a linha duplicada de `CollectedByName` no `AppDbContext` foi removida. O link do menu está aplicado
    (rótulo "Listar encomendas").
  - **Corrigidas no 6.5c (21/11/2026, por relato):** `Create.cshtml` (select do apartamento com `div.mb-3`, `<label>` e
    `<span asp-validation-for>`); `Index.cshtml` (data em horário de Brasília, textos dos estados vazios, `maxlength` e
    "Limpar filtros" dentro do alerta); `Trim` da busca (`NullIfBlank` no início da `Index`). Acréscimos descobertos no
    caminho: datas dos filtros em `yyyy-MM-dd` e `[ValidateAntiForgeryToken]` no `POST Deliver` (faltava, embora os
    documentos dissessem que existia).
  - **`DeliverViewModel` × `DeliveryViewModel` (resolvida em 21/11/2026):** o nome definitivo é `DeliveryViewModel`, o
    que o controller já usava; os documentos atuais foram ajustados. O nome do arquivo `.cs` foi presumido igual ao da
    classe, não confirmado.
    - **Resolvidos no 6.6c (22/11/2026, por relato):** `GET Cancel` com `AsNoTracking`; `POST Cancel` com a mesma mensagem de
    exceção e o mesmo `SetDeliverySummary(id, ...)` do `POST Deliver`; `site.js` com `;` final. O comentário simplificado
    do `site.js` é **proposital** (não é pendência).
  - **Redação (22/11/2026):** a regra "nunca `[property: ...]`" vale para atributos de **validação**; `[property: Display]`
    (rótulo) é usado e correto nos ViewModels de entrega e cancelamento.
  - ~~`ARCHITECTURE.md` parado na Etapa 3~~ **refeito em 28/11/2026.**
  - **Migrações `AddPackageRegistrationFields` e `RenamePackagesTableToDeliveries`:** carimbos de 10/11 (22:07 e 22:32)
    contra a refação datada de 09/11; conteúdo não revisado numa conversa. Conferir com
    `dotnet ef migrations script AddIdentity RenamePackagesTableToDeliveries --project CondoPackages.Web`.
  - **`DeliveryStatus.cs`** foi anexado em 21/11/2026 (confere com os documentos); `DeliveryStatusExtensions.cs` não foi visto.
- **6.5d (decidido e implementado em 21/11/2026, opção (a), por relato):** a listagem mostra só **quem retirou** (`CollectedByName`), sem join. O
  funcionário que registrou ou entregou fica para as Etapas 7 e 8 (hoje só existe o administrador). O botão "Editar"
  não está no escopo (estados finais, D-025). Os botões "Entregar" e "Cancelar" já existem (6.5a).
- **Chave de idempotência (adiada, 6.5b):** só faria diferença no `Create` (a única inserção; exigiria coluna, índice único
  e migração). Reavaliar na Etapa 9 se aparecer duplicidade real.
- **Duplicação `Deliver`/`Cancel`:** **decidido em 27/11/2026: não extrair na Etapa 7** (D-026; gatilhos para reabrir em `DECISIONS.md`).
- **Testes automatizados:** `dotnet test` de 27/11/2026, **saída colada: 10 de 10** (4 métodos de `Delivery`, 6 execuções, e 4 de `AuditEventsTest`). Os 9 testes do ViewModel (D-021) seguem adiados, com revisão antes da Etapa 9. O ramo de `DbUpdateConcurrencyException` não tem teste (D-025, item d).
- **Pendência de negócio (D-025):** como corrigir uma entrega registrada por engano (`Delivered` é estado final).
- **Melhoria dos apartamentos (D-022, Fixada e implementada em 09/11/2026, por relato):** 85 opções (`201` a `1506` e
  `Cobertura`); o `999` forjado passou a ser recusado depois do reinício do app. A causa de ele ter sido aceito antes
  **não foi confirmada**.
- **`.gitignore`:** a regra que ignora pastas `packages` continua valendo; evitar criar pastas com esse nome.
- **Limites duplicados** entre `CreateDeliveryViewModel` e `OnModelCreating`.
- **Record posicional e MVC:** atributos de **validação** nos parâmetros do construtor (`[param: ...]`), nunca `[property: ...]`; o rótulo (`[property: Display]`) fica na propriedade.
- ~~Pacotes com versão exata~~ **superado em 23/11/2026:** pacotes `11.0.0` sem trava (D-002 revisado).
- ~~**`Program.cs` não chama `UseAuthentication()`** (o `ROADMAP`, passo 3.2, diz que chama). Hipótese: o `WebApplication` a insere sozinho desde o .NET 7; considerar chamá-la de forma explícita.~~ **resolvido no 8.2 (29/11/2026):** a chamada explícita existe no `Program.cs`.
- **Bootstrap:** exige migrações aplicadas e roda em qualquer inicialização do host (incluindo testes com
  `WebApplicationFactory`); considerar na Etapa 9. Procedimento de produção na Etapa 10.
- **Sem política global de autorização:** avaliar `FallbackPolicy` e `AutoValidateAntiforgeryToken` na Etapa 9.
- **Produção (Etapa 10):** forwarded headers no Render; senha nova para qualquer ambiente acessível pela rede; garantir
  o banco de fusos (`tzdata`) para o `CondominiumTime`.
- **Listagem (D-024):** índices adiados (reavaliar com `EXPLAIN` se o volume crescer; `ILIKE '%texto%'` não usa B-tree
  comum); fuso fixo em `CondominiumTime` (`America/Sao_Paulo`; tornar configurável se necessário); a listagem não mostra
  "registrado por" (avaliar a propriedade de navegação nas Etapas 6 e 7).
- **Nome do tipo de paginação:** o código usa `PagedResponseOffSet` e os documentos seguem o código; renomear para
  `PagedResponseOffset` (Shift+F6 no Rider) é opcional e deve ir num commit próprio.
- **Lições recentes (detalhes em `STEP-05.md`):** documento não é estado real (a tabela era `deliveries`, não
  `packages`); `has-pending-model-changes` não olha o banco; validar o parâmetro e não a propriedade nas guardas;
  `timestamptz` exige `Kind = Utc`; saída vazia de comando precisa ser entendida antes de concluir. **Etapa 6:** token de concorrência no Npgsql = `[Timestamp]` num `uint` (o `IsRowVersion()` em fluent gerou uma coluna real); o nome da coluna vem do nome da propriedade (`DeliveredAt` ≠ `DeliveredAtUtc`); revisar o script **e** o _snapshot_ antes de aplicar.
- **Propostas em aberto (21/11/2026, não aprovadas; o D-026 foi decidido em 27/11/2026 só para a Etapa 7: sem `DeliveryService`):** **D-026** (services só com gatilho concreto: `DeliveryService` na
  Etapa 7, `UserAdministrationService` na Etapa 8; `TimeProvider` injetado nos services; sem interface; a entidade continua
  recebendo `nowUtc`) e **D-027** (relatório mensal `.xlsx` com ClosedXML, sugerido como Etapa 8B, com a estrutura de
  pastas e os cuidados). **Pergunta sem resposta:** o mês do relatório é de encomendas recebidas, entregues ou com
  movimento? **Intenção do responsável:** somente o `Admin` cria as contas dos porteiros (Etapa 8). A camada de serviços
  **não** estava no roadmap como decisão: era só uma avaliação adiada (D-020 e D-025, item e).
- **Lições do 6.5c:** o `value` de `<input type="date">` precisa ser `yyyy-MM-dd` (o que a pessoa vê, `dd/mm/aaaa` ou
  `mm/dd/yyyy`, depende do idioma do navegador); `max` não limita texto, `maxlength` limita; comparar o código com o que
  os documentos afirmam achou o `POST Deliver` sem `[ValidateAntiForgeryToken]`. **Hipótese não testada:** valores de query
  string são lidos com cultura invariante. **Ambiente:** os navegadores dos porteiros estarão em pt-BR; registrar na
  Etapa 10.
- **Etapa 8:** `AddDefaultTokenProviders()` se houver tokens; ~~ativar/desativar usuários; testar o acesso do `Operator`;
  rever a revalidação da sessão do cookie na documentação~~ (resolvidos no 8.4d e no 8.5). **Cada porteiro precisa de conta própria** (login compartilhado
  anula o rastreio por usuário).
- Senha de desenvolvimento reaproveitada de um projeto antigo e já compartilhada em conversa: não reutilizar fora da
  máquina local.
- Página `Privacy` do template ainda em inglês e sem conteúdo real.
- Em aberto (futuro): retenção de dados/LGPD, backup e plano de hospedagem.
- Pendências herdadas: salvar o `PROMPT.md` em `docs/PROMPT.md` (com uma nota de vigência no topo); atualizar `README.md`.

## 11. Próxima tarefa concreta

1. **Etapa 6 — concluída e confirmada (23/11/2026).** Nada a fazer.
2. **Etapa 7 — concluída e confirmada (28/11/2026), com a ressalva do critério 2.** Nada a fazer.
3. **Etapa 8 — em andamento (D-029): 8.1 a 8.6c concluídos.** **Próximo: 8.7** (redefinir e alterar senha, troca forçada; é o
   passo que faz o `MustChangePassword` valer: **só depois dele** contas reais podem ser criadas), depois 8.8. **Etapa 8B (proposta, não
   aprovada):** relatório mensal em `.xlsx` (D-027; pergunta do critério do mês sem resposta).
4. Em passos pequenos, parando ao final de cada um. Toda mudança de modelo gera uma migração **revisada antes de aplicar**.

## 12. Como continuar em uma conversa nova

1. Enviar ao assistente (**limite de 20 anexos**; este conjunto basta para o 8.7, redefinir e alterar senha):
   `PROMPT.md`, `HANDOFF.md`, `DECISIONS.md`, `PROGRESS.md`, `ROADMAP.md`, `CondoPackages.Web/Program.cs`,
   `Controllers/AccountController.cs`, `Controllers/UsersController.cs`, `Services/Users/UserAdministrationService.cs`,
   `Services/Users/TemporaryPasswordGenerator.cs`, `Models/Users/ApplicationUser.cs`, `Models/Users/Roles.cs`,
   `Models/Users/UserCreatedViewModel.cs`, `Models/Audit/AuditEvent.cs`, `Models/Account/LoginViewModel.cs`,
   `Views/Account/Login.cshtml`, `Views/Users/Index.cshtml`, `Views/Users/Created.cshtml` e `Views/Shared/_Layout.cshtml`.
   São 19 arquivos. Os anexos devem ser as versões **atuais do disco**; os documentos, as versões de 06/12/2026. **Fora
   desta rodada** (pedir se necessário): `ARCHITECTURE.md` (conferir antes se é a versão refeita), `STEP-07.md`,
   `_LoginPartial.cshtml`, as views `Create`, `Deactivate` e `ChangeRole`, os testes e o csproj.
2. Pedir que leia o estado documentado, identifique a próxima tarefa, **não repita as Etapas 1 a 6** e destaque qualquer
   contradição entre os documentos e o código enviado.
3. Mensagem sugerida: "Leia o PROMPT.md e o HANDOFF.md. As Etapas 1 a 7 estão concluídas e a Etapa 8 está em andamento (8.1 a 8.6c concluídos em 06/12/2026; D-029 fixada). Siga a seção 11 e o PROGRESS.md (Próxima ação): comece pelo 8.7 (redefinir e alterar senha, troca forçada), sem implementar nada antes da minha aprovação das escolhas pendentes. Destaque as contradições entre os documentos e o código e avance em passos pequenos, parando ao final de cada passo para minha confirmação. O D-026 (fora da parte da Etapa 8) e o D-027 são propostas não aprovadas: não os implemente. Sempre que precisar de arquivos meus, diga explicitamente quais anexar (limite de 20)
   e quais devo colar como bloco de código."
4. Nunca enviar senhas, tokens ou strings de conexão reais.
5. **Regra combinada com o responsável:** em toda retomada, o assistente diz **explicitamente** (a) o texto a colar na
   primeira mensagem, (b) a lista numerada dos arquivos a anexar (**até 20**) e (c) o que colar como bloco de código
   quando passar de 20. Isso vale também para os pedidos de arquivos durante a conversa.
6. **Preferência de ritmo (22/11/2026):** o responsável prefere economizar mensagens e tokens na conta gratuita: não
   pedir saídas de comando que ele já relatou como "ok" quando o risco for baixo; registrar "por relato" e seguir.
