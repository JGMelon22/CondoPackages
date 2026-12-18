> **Arquivo histórico.** Cópia integral do `DECISIONS.md` em 17/12/2026, **antes da unificação** dos documentos. O estado vigente está na seção "Decisões vigentes" do `HANDOFF.md` em `docs/`. Nada aqui é atualizado.

# Registro de decisões

_Última atualização: 17/12/2026._ Este arquivo guarda o **resumo vigente** de cada decisão. O texto integral (contexto,
alternativas rejeitadas, registros por passo e lições) está em `docs/archive/DECISIONS-completo-ate-8.7b.md`; o histórico de
mudanças continua no Git. Mudanças de decisão são acrescentadas aqui sem apagar o que valia antes.

Estados: **Fixada** (aprovada pelo responsável) · **Proposta** (não aprovada, não implementar).

## Fundação e ambiente

- **D-001 — MVC monolítico (Fixada).** ASP.NET Core MVC com Controllers + Views. Sem Razor Pages, sem SPA, sem API separada.
- **D-002 — Versão do .NET (revisada em 23/11/2026).** Começou em .NET 10 (LTS); o responsável passou para **.NET 11 (STS) e
  EF Core 11** (lançado em 10/11/2026; pela página oficial de suporte, consultada em 23/11/2026, o fim de suporte é 14/11/2028,
  igual ao do .NET 10). Onde houver ".NET 10" ou pacotes `10.x`, vale a pilha 11. **A confirmar na Etapa 10:** suporte ao
  .NET 11 no Render. **Resolvido em 12/12/2026:** publicado com Docker (por relato).
- **D-003 — Nome e pastas.** Projeto `CondoPackages`. `src/` e `tests/` são só pastas de solução; **não existem no disco**
  (revisão de 02/11/2026).
- **D-004 — Idioma.** Código em inglês; interface e documentos em pt-BR.
- **D-005 — Solução `.slnx`.** **D-006 —** o projeto de testes referencia o Web. **D-007 —** JetBrains Rider (`.idea/` fora da
  arquitetura).
- **D-014 — Commits** em português, com prefixo Conventional Commits em inglês (`feat:`, `fix:`, `docs:`).

## Dados

- **D-008 — Npgsql** como provedor do EF Core (`11.0.0`). **D-009 — snake_case** via `EFCore.NamingConventions`, exceto os
  nomes de tabela do Identity (D-017).
- **D-010 — Configuração das entidades (revisada).** Começou inline no `OnModelCreating`; desde o 7.2a fica em classes
  `IEntityTypeConfiguration<T>` em `Data/Configurations/`, registradas **uma a uma** com `ApplyConfiguration(new ...)`
  depois de `base.OnModelCreating` (revisão de 29/11/2026). **Não** usar `ApplyConfigurationsFromAssembly`. Toda
  configuração nova precisa ser registrada à mão; esquecer não dá erro (a entidade seria mapeada por convenção). A defesa é
  revisar o script da migração.
- **D-011 — PostgreSQL local em Docker;** usuário `postgres` só no desenvolvimento. **D-012 — string de conexão** fora do
  Git, chave `ConnectionStrings:Default` (User Secrets no desenvolvimento). **D-013 —** `dotnet-ef` global, sem manifest.
- **D-015 / D-023 — Modelo `Delivery`.** Antes `Package`; renomeado em 09/11/2026 (modelo, ViewModel, controller, views,
  enum `DeliveryStatus`). **A tabela é `deliveries`.** O projeto e o banco continuam `CondoPackages`/`condopackages_dev`.
  Os campos entraram por etapa (cadastro na 4, entrega e cancelamento na 6).

## Identidade e acesso

- **D-016 — Identity pelo núcleo** (`AddIdentity` + EF Core) com `AccountController` próprio; sem `Identity.UI` e **sem
  cadastro público**. **D-017 —** tabelas `AspNet*` com os nomes padrão (PascalCase), colunas e constraints em snake_case.
- **D-018 — Login e senha.** Login por **nome de usuário**; senha de 10 ou mais caracteres com as exigências padrão de
  composição; bloqueio de 5 tentativas por 5 minutos; cookie de 12 horas com renovação deslizante. Sem e-mail, a
  redefinição de senha é feita por um administrador.
- **D-019 — Papéis e bootstrap.** `Admin` e `Operator`; autorização por **papéis** (não claims); `Admin` não recebe também
  `Operator`; o primeiro administrador nasce por configuração externa, **só se não houver nenhum `Admin`**. Correção de
  23/11/2026: o `if` após `AddToRoleAsync` testava o resultado errado (`createResult` em vez de `roleResult`); corrigida e
  commitada (redação corrigida em 10/12/2026).

## Encomendas

- **D-020 — Cadastro.** ViewModel separado só com os campos do formulário; o servidor define `ReceivedAtUtc`, `Status` e
  `ReceivedByUserId`; FKs de usuário `Restrict`; limites duplicados entre ViewModel e configuração (números literais);
  `Trim` e opcional em branco vira `NULL`; Post/Redirect/Get; menu por papel. Convenção: modelos de **saída** como `record`
  com propriedades `init`; atributos de validação nos parâmetros do construtor (`[param: ...]`), nunca `[property: ...]`.
- **D-021 — Testes da Etapa 4 adiados.** Os 19 testes de ViewModel (7 passaram, 12 falharam por causa do record posicional) e
  a infraestrutura com Testcontainers foram removidos por complexidade excessiva. Retomar antes da Etapa 9 (o provedor
  InMemory não aplica FKs nem limites de tamanho, então não cobre tudo). **Encerrado como declinado no D-030 (item 4, 11/12/2026).**
- **D-022 — Apartamentos** em dropdown: 85 opções (`201` a `1506` e `Cobertura`), com `ApartmentCatalog` e
  `ValidApartmentAttribute`; valor forjado é recusado no servidor.
- **D-024 — Listagem (Fixada em 12/11/2026).** Todos os status, com filtro; paginação por offset no banco (`Skip((página - 1) *
  20)`, 20 por página fixo no servidor); ordem por `ReceivedAtUtc` e `Id` decrescentes; filtros por GET; projeção sem
  `Description`; busca única com `ILIKE` ("contém") em apartamento ou destinatário; período em **dias de Brasília**
  (`America/Sao_Paulo`, fixo em `CondominiumTime`), pontas inclusivas; rótulos de status em `DeliveryStatusExtensions`.
  Índices adiados (o `ILIKE '%texto%'` não usa B-tree comum).
- **D-025 — Entrega e cancelamento (Fixada em 15/11/2026).** `Delivered` e `Cancelled` são **estados finais**; `Operator` e
  `Admin` entregam e cancelam; seis colunas anuláveis na `Delivery` (FKs `Restrict`); token de concorrência `xmin` via
  `[Timestamp]` num `uint` (só para o duplo clique, sem retry); regras em `TryMarkAsDelivered` e `TryCancel` na própria
  entidade, sem `DeliveryService`; recusa por estado e conflito mostram a mesma mensagem; limites 200 e 500; 4 testes
  unitários. Convenções: actions são verbos; GET de leitura usa `Where` + `Select` + `AsNoTracking` e o POST carrega a
  entidade com `FindAsync`; todo POST redireciona; formulários que alteram dados levam `data-prevent-double-submit`.
  **Pendência de negócio:** como corrigir uma entrega registrada por engano (hoje só por SQL, que não é auditado).
  **Revisão (15/12/2026, D-034, implementada):** a orquestração (`FindAsync`, `Try...`, auditoria e `xmin`) está no `DeliveryService`; as transições continuam na entidade, e a recusa por estado e o conflito seguem com a mesma mensagem.

## Auditoria

- **D-028 — Auditoria (Fixada em 23/11/2026).** Escopo: criação, entrega e cancelamento (depois, ações de usuário); não
  auditar login, logout nem consultas. Tabela `audit_events` (campos em `ARCHITECTURE.md`); `OldValues` e `NewValues` só com o
  essencial. Eventos montados por **fábricas estáticas** em `AuditEvent` (sem interceptor). `Create`: transação explícita
  com dois `SaveChanges`; `Deliver` e `Cancel`: um `SaveChanges`. Uma variável `nowUtc` por operação. Consulta só para
  `Admin`, `GET`, 20 por página, join com `AspNetUsers`. A aplicação não edita nem apaga eventos, mas **não se afirma
  imutabilidade**. Reforço no banco (`REVOKE UPDATE, DELETE`) a avaliar na Etapa 10.
- **Testes de integração com Testcontainers: declinados por ora (28/11/2026).** Custo maior que o benefício para um projeto
  de uma pessoa. A atomicidade da auditoria fica sem teste automatizado (risco aceito: só a falha no `Create` foi provada,
  por relato). **Reabrir:** na Etapa 9 (se os testes de autorização exigirem `WebApplicationFactory`), antes do deploy, ou ao
  mexer de novo no fluxo. *Notas para quando reabrir:* subir o host com ambiente `Testing` (os User Secrets sobrescreveriam a
  conexão do contêiner); passar a conexão com `UseSetting("ConnectionStrings:Default", ...)` sem substituir o
  `DbContextOptions` (perderia o snake_case); migrar com um contexto avulso **antes** de criar o host (o `Program.cs` roda o
  bootstrap); forçar a falha com `ALTER TABLE audit_events ADD CONSTRAINT ... CHECK (false) NOT VALID`, removida no `TearDown`;
  sem paralelismo na classe de testes.

## Usuários (Etapa 8)

- **D-029 — Gerenciamento de usuários (Fixada em 29/11/2026).**
  1. **Escopo:** listar, criar, desativar e reativar, trocar papel, redefinir senha (pelo `Admin`), alterar a própria senha,
     auditar. Fora: excluir usuário (a FK `Restrict` impede; usa-se desativar), e-mail e "esqueci a senha".
  2. **Papéis:** o `Admin` cria `Operator` e `Admin`; um papel por usuário; lista fechada `Roles.Assignable`, validada no
     servidor; `OperatorOrAdmin` só existe como texto de `[Authorize]`.
  3. **Senha:** o sistema gera uma senha temporária (16 caracteres), mostrada **uma única vez**; o usuário é obrigado a
     trocá-la no primeiro acesso (`MustChangePassword`), para que o `Admin` não conheça a senha de ninguém. A redefinição usa
     o mesmo mecanismo (remover a senha e definir a temporária), sem `AddDefaultTokenProviders()`.
  4. **Desativação:** bloqueio nativo, `LockoutEnd = UserLockout.DeactivatedUntil` (31/12/9999 00:00 UTC; revisto em 29/11/2026:
     não `MaxValue`, por causa da precisão de microssegundos do PostgreSQL), reconhecido com `>=` em `ToUserStatus`.
     `UpdateSecurityStampAsync` e cookie revalidado a cada **1 minuto** derrubam a sessão aberta. Mensagem de login única.
  5. **Último administrador:** "funcional" é o `Admin` não desativado. O servidor recusa desativar ou rebaixar quem deixaria o
     sistema sem um; **ninguém desativa nem rebaixa a própria conta**. Riscos aceitos: dois `Admin` agindo ao mesmo tempo; o
     bootstrap conta administradores desativados (recuperação por SQL documentada na Etapa 10).
  6. **Auditoria:** ações `UserCreated`, `UserDeactivated`, `UserReactivated`, `UserRoleChanged`, `UserPasswordReset` (enum em
     texto, sem migração); `EntityType = "User"`; valores só com o essencial, nunca senha, hash ou stamp;
     `UserPasswordReset` sem valores; mesma transação da operação.
  7. **Orquestração (aprova só esta parte do D-026):** `Services/Users/UserAdministrationService`, classe concreta, sem
     interface, sem `TimeProvider`, resultado tipado em **union** por operação em vez de exceção, controller fino; o serviço é
     a fronteira do Identity (traduz os códigos e registra os inesperados no log). **Convenção: um tipo por arquivo.** **Revisão (D-034, 15/12/2026):** ganhou o `IUserAdministrationService`.
  8. **Interface:** `UsersController` só `Admin`; mutações só por `POST` com antifalsificação e `data-prevent-double-submit`;
     link "Usuários" só para `Admin`; `ChangePassword` no `AccountController`.
  9. **Testes:** unitários só para lógica pura; prova manual com um `Operator` real.
  - **Riscos aceitos:** nenhum teste protege o `>=` do `ToUserStatus` (gatilho: se uma conta desativada aparecer como
    "Bloqueado temporariamente", acrescentar o teste com `DateTimeOffset.MaxValue.AddTicks(-9)`); o `switch` com `_ => throw` e
    sem `WarningsAsErrors` troca erro de compilação por erro em execução se a union ganhar um caso; o `LastFunctionalAdmin`
    sem prova manual (a regra pura tem teste, a contagem do serviço não).
  - **Escolhas do 8.7 (aprovadas em 08/12/2026):**
    - **A — Redefinição pelo Admin (8.7c, aplicada em 09/12/2026):** tela de confirmação (GET) e POST que devolve a senha na própria
      página, com `NoStore`; `ResetPasswordAsync(actor, target)` com transação; recusa a própria conta; permite conta
      desativada e **não mexe no bloqueio**; `RemovePasswordAsync` + `AddPasswordAsync`, `MustChangePassword = true`,
      `UpdateSecurityStampAsync` e o evento `UserPasswordReset`; union `PasswordReset`, `UserNotFound`,
      `CannotActOnOwnAccount`, `UnexpectedFailure`; ViewModel de resposta próprio, cujo `ToString` não imprime a senha.
    - **B — Alterar a própria senha (8.7a, aplicada):** `ChangeOwnPasswordAsync` no serviço, com a regra **nova ≠ atual**
      (senão a troca forçada não tira a temporária do conhecimento do `Admin`); exige a senha atual também na troca forçada;
      `MustChangePassword = false` só depois do sucesso; reemite o cookie (`RefreshSignInAsync`); senha fraca com mensagem
      fixa em pt-BR; **sem evento de auditoria**.
    - **C — Troca forçada (8.7b, aplicada):** filtro MVC global que consulta o banco, com saídas liberadas por nome de action
      (sem atributo marcador); filtro e não middleware porque o middleware pegaria os arquivos estáticos. Sem aviso na tela de
      troca; o `returnUrl` é ignorado.
    - **E:** `LoginViewModel` e `ChangePasswordViewModel` com `ToString` que não imprime a senha.
    - **Fechamento do 8.7 (09/12/2026):**
      - **`PasswordReset` leva `UserName` e `TemporaryPassword`** (o POST só recebe o `id`; evita uma segunda consulta).
        O `ToString` não imprime a senha. Há ViewModels próprios: `ResetPasswordConfirmationViewModel` (tela de
        confirmação) e `PasswordResetViewModel` (resposta). O `GET` recusa a própria conta com redirecionamento e
        mensagem; o serviço continua sendo a defesa de verdade.
      - **F5 na tela da senha reenvia o POST** e gera outra senha temporária (a anterior deixa de valer); cada
        redefinição é auditada e a tela avisa. Não é tratado como defeito.
      - **`UpdateSecurityStampAsync` mantido** (aprovado), embora `RemovePasswordAsync` e `AddPasswordAsync` provavelmente
        já troquem o stamp (hipótese pelo código-fonte do Identity, **não verificada**).
      - **Depois de alterar a própria senha**, o `POST ChangePassword` redireciona ao GET da própria tela, com a mensagem
        no `TempData` (Post/Redirect/Get). Mantido assim.
      - **Administrador do bootstrap:** o `IdentityBootstrap` cria a conta sem `MustChangePassword`, então ela **não** é
        obrigada a trocar a senha. Mantido como está. A senha fica na configuração enquanto não for trocada e removida;
        procedimento na Etapa 10 (trocar em "Alterar senha" no primeiro login e remover `Bootstrap:AdminPassword`).
        Reavaliar forçar a troca (uma linha: `MustChangePassword = true` no bootstrap; só vale para banco novo). Sem
        mudança de código.
      - **Risco aceito:** o `Admin` que redefine conhece a senha temporária até a pessoa trocá-la; o rastro é o evento
        `UserPasswordReset`.
      - **Observação:** `ChangeOwnPasswordAsync` grava a senha e depois a flag em duas operações sem transação; se a
        segunda falhar, a senha já mudou e a flag continua ligada (direção segura: a pessoa troca de novo).
      - A condição "nenhuma conta real antes do 8.7" foi **cumprida** em 09/12/2026 (por relato).
  - **Fechamento da Etapa 8 (10/12/2026):**
    - **Testes do 8.8:** o 8.7 não criou lógica pura que justificasse teste. O teste dos `ToString` que escondem a senha foi
      proposto e **recusado** pelo responsável; o filtro da troca forçada não ganhou teste (exigiria montar o contexto do
      MVC; uma regressão aparece como laço de redirecionamento no primeiro login).
    - **Risco aceito:** nenhum teste protege os `ToString` dos seis modelos com senha. Gatilho para reabrir: uma senha
      aparecer em log, ou um modelo com senha novo ou alterado.
    - **Tipos de resultado em `Models/Users`:** a mudança para `Services/Users` sai da Etapa 8 e entra na reorganização de
      pastas pós-MVP.
    - **Etapa 8 confirmada** pelo responsável em 10/12/2026, com a ressalva do `LastFunctionalAdmin` (recusa na prática não exercitada).
- **D-026 — Services com gatilho concreto e relógio injetado (Proposta).** Só foi aprovada a parte da Etapa 8
  (`UserAdministrationService`, via D-029). Continuam **não aprovados**: o `TimeProvider` injetado, o `DeliveryService` e a
  extração da duplicação entre `Deliver` e `Cancel`. Gatilho para reabrir: a auditoria ou outra regra tornar a duplicação
  custosa de manter.
  **Revisão (15/12/2026, D-034):** o `DeliveryService` foi aprovado e implementado. `TimeProvider` e a unificação de `Deliver` e `Cancel`
  continuam **não aprovados**.
- **D-027 — Relatório mensal em `.xlsx` com ClosedXML (Fixada e implementada em 17/12/2026, mudança de escopo aprovada, Etapa 8B).** A revisão de 17/12/2026, no fim deste item, fixa o que era "em aberto"; o texto até ali é o histórico da proposta ("Não aprovada" valia até 16/12/2026). Em aberto na época: o
  critério do mês (recebidas, entregues ou com movimento), quem exporta, colunas, se inclui o funcionário. Cuidados já
  levantados: texto livre não vira fórmula, sem `Description`, `no-store`, mês calculado em horário de Brasília, licenças das dependências conferidas antes de adotar.
  **Revisão (16/12/2026, ideia do responsável; continua não aprovada):** tela nova com o filtro de status e um intervalo de datas de no máximo 1 ano; arquivo gerado na hora, para download, **sem guardar no servidor e sem histórico**; as chaves das áreas comuns também terão relatório. Biblioteca recomendada: **ClosedXML** (0.105.1 no NuGet em 16/12/2026; **licença a confirmar**; API ainda instável, então fixar a versão; no Linux pode faltar fonte, então evitar `AdjustToContents` ou testar no contêiner). Descartadas: EPPlus (Polyform Noncommercial), MiniExcel (exagero para o volume), OpenXML SDK direto (verboso) e CSV (armadilhas no Excel em português). Decisões a fechar antes de codar: qual data filtra (recomendado: recebimento, como a listagem), quem baixa (`Operator` e `Admin` ou só `Admin`), auditar a exportação (recomendado), colunas e o que significa "até 1 ano". Tratar num chat novo; detalhes em `PROGRESS.md` (Próxima ação, item 6).
  **Revisão (17/12/2026; aprovada pelo responsável: "Aprovo", itens 1 a 6; mudança de escopo aprovada; Etapa 8B).**
  1. **Data que filtra:** recebimento (`ReceivedAtUtc`), como a listagem; reutiliza o `ApplyFilter`. O arquivo também traz "Entregue em".
  2. **Quem baixa:** só `Admin` (`ReportsController` com `[Authorize(Roles = Roles.Admin)]`); link no menu "Administração".
  3. **Auditoria:** a exportação é auditada (quem, quando, status, de, até e número de linhas; sem dado pessoal), na mesma operação: se a auditoria falhar, não há arquivo. Por gravar, a exportação é **POST** com `[ValidateAntiForgeryToken]`. `AuditAction` nova no **fim** do enum e tipo de entidade novo.
  4. **Colunas:** Apartamento, Destinatário, Transportadora, Código de rastreio, Status, Recebida em, Entregue em, Retirado por, Cancelada em. Datas em horário de Brasília, como data do Excel. Fora: `Description`, motivo do cancelamento, quem registrou, quem entregou e a imagem da assinatura.
  5. **"Até 1 ano":** datas obrigatórias, "De" ≤ "Até", no máximo 366 dias contando as duas pontas; validação no servidor (`min` e `max` do input são só conveniência).
  6. **Estrutura:** `ListForReportAsync` no `IDeliveryService` (sem paginação, reutiliza o `ApplyFilter`); classe pura com o ClosedXML (linhas → `byte[]`), sem interface; `ReportsController` separado. Resposta com `Cache-Control: no-store`, nome do arquivo só com as datas, larguras de coluna fixas (sem `AdjustToContents`; testar no contêiner do Render). Arquivo gerado na hora, sem guardar no servidor e sem histórico.
  **Pacote:** ClosedXML 0.105.1, **versão fixa**; licença MIT confirmada na página do NuGet em 17/12/2026. **Pendente:** licenças das dependências transitivas (`dotnet list package --include-transitive`). Teste previsto: `=1+1` gravado como texto, sem virar fórmula. A retenção e a LGPD do arquivo baixado seguem com o responsável pelo condomínio.
  **Implementação (17/12/2026, por relato; ver `checkpoints/STEP-08B.md`).** Seguiu os itens 1 a 6, com estes detalhes e ajustes: (a) `ListForReportAsync` ficou **privado** no `DeliveryService`; a interface expõe `ExportReportAsync`, que lista, monta o `.xlsx` (`DeliveryReportWorkbook`, lógica pura), grava o evento e só então devolve o arquivo (D-034: o controller não toca o banco); (b) a regra do período vive em `DeliveryReportPeriod` (366 dias contando as duas pontas) e é usada pelo serviço (`ArgumentException`) e pelo controller (mensagem na tela); (c) auditoria: ação `DeliveryReportExported`, tipo `DeliveryReport`, `EntityId` fixo `"xlsx"`, `NewValues` com `status` (ou `null`), `periodFrom`, `periodTo` e `rows`; sem migração (a ação é gravada como texto); (d) ordem cronológica crescente (`ReceivedAtUtc` e `Id`); (e) nome do arquivo `encomendas_AAAA-MM-DD_a_AAAA-MM-DD.xlsx`; (f) o responsável **descartou** os testes da fábrica de auditoria e do rótulo (simplicidade; risco assumido: nada falha se dado pessoal entrar no `NewValues`), e o teste do `=1+1` ficou **opcional**. **Licenças:** ClosedXML MIT (NuGet, 17/12/2026); `SixLabors.Fonts` é dependência transitiva (Apache-2.0 pelo texto da Six Labors Split License; **nunca referenciar diretamente**); as demais dependências transitivas **não foram conferidas**. **Em aberto:** gerar o `.xlsx` no contêiner sem fontes (larguras fixas; hipótese não testada); retenção do arquivo baixado (responsável pelo condomínio).

## Revisão de segurança e testes (Etapa 9)

- **D-030 — Etapa 9 (Fixada em 11/12/2026; "Aprovo 1 a 11").** Nada é implementado fora dos passos 9.2 a 9.7 do plano abaixo.
  1. **Política de fallback:** `AddAuthorization` com `FallbackPolicy = RequireAuthenticatedUser()`. O `[Authorize(Roles = ...)]`
     de cada controller continua valendo; `[AllowAnonymous]` só em `Login` (GET e POST), `AccessDenied` e `Error`. O `Logout`
     passa a exigir login (inofensivo). Revisa a trava 7. **A verificar na implementação (hipótese, não confirmada):** o
     `MapStaticAssets` registra os arquivos como *endpoints* e talvez a fallback os alcance; prova: `curl` anônimo no CSS da
     tela de login; correção provável: `MapStaticAssets().AllowAnonymous()`.
  2. **`AutoValidateAntiforgeryToken` global**, mantendo os `[ValidateAntiForgeryToken]` explícitos (a política mais próxima da
     action é a efetiva; não valida duas vezes). Só vale para métodos que alteram dados. **Revisão (16/12/2026):** o filtro global foi **retirado de propósito** pelo responsável; o `Program.cs` só registra o `RequirePasswordChangeFilter`. Cada ação que altera dados (POST, PUT, PATCH, DELETE) leva `[ValidateAntiForgeryToken]` explícito. O risco é o esquecimento numa ação nova; um teste por reflexão que falhe quando faltar o atributo é opcional e não foi feito.
  3. **Integração segue declinada (D-028).** Um teste de autorização por reflexão, sem host nem banco: `UsersController` e
     `AuditController` exigem `Admin`; o conjunto de actions anônimas é exatamente `Login` (GET e POST), `AccessDenied` e
     `Error`. Atomicidade do `Deliver` e do `Cancel` sem teste: um só `SaveChanges`, que o EF já envolve numa transação.
  4. **D-021 encerrado como declinado.** Causa provável das 12 falhas (hipótese): o DataAnnotations puro lê atributos das
     propriedades e não os de `[param: ...]`, que o MVC lê; um teste unitário mediria outra coisa. Opcional: teste direto do
     `ValidApartmentAttribute`.
  5. **Login:** só o bloqueio por conta (5 tentativas, 5 minutos); **sem rate limiter agora** (atrás do proxy do Render o IP é
     o mesmo para todos até haver forwarded headers). Reavaliar na Etapa 10. **Risco aceito:** quem sabe o nome de usuário de um
     porteiro pode bloqueá-lo por 5 minutos.
  6. **Chave de idempotência do `Create`:** não fazer no MVP; gatilho: duplicidade real.
  7. **CSS:** remover o link do `bootstrap.min.css` e carregar o `flatly.min.css` **antes** do `site.css`. Confirmar, pela
     primeira linha do `flatly.min.css`, que é um Bootstrap completo e que a versão casa com a do `bootstrap.bundle.min.js`.
     O tema Flatly passa a constar aqui como escolha de interface.
  8. **Página `Privacy`:** remover a action, a view e os dois links (menu e rodapé). O texto de privacidade (LGPD) é do
     condomínio: pendência do responsável, sem texto inventado.
  9. **Cabeçalhos de segurança:** medir antes com `curl -I` (hipótese: a antifalsificação já envia `X-Frame-Options:
     SAMEORIGIN` nas páginas com token; o formulário de "Sair" está em toda página logada). Sem CSP no MVP; decidir sobre
     `X-Content-Type-Options` e `Referrer-Policy` depois da medição.
  10. **`GET Deactivate`** passa a recusar a própria conta com redirecionamento e mensagem, como `ResetPassword` e `ChangeRole`
      (o serviço continua sendo a defesa de verdade).
  11. **Roteiro manual de fechamento:** `LastFunctionalAdmin` com dois administradores (retira a ressalva da Etapa 8), bloqueio
      após 5 tentativas, logout, papel forjado no `ChangeRole` e o `Operator` sem acesso a `/Users` e `/Audit` depois da
      fallback.
  - **Resultados (11/12/2026):**
    - **Item 1:** **Correção (11/12/2026):** a conclusão do 9.3 ("hipótese não confirmada") estava errada. A tela de login apareceu **sem CSS** para quem não está logado (print): o `MapStaticAssets()` cria endpoints sem regra de autorização, que caem na fallback (o template padrão, sem fallback, não precisa de nada). Correção: `app.MapStaticAssets().AllowAnonymous();` (fornecida; a aplicação e o `curl` em seis arquivos **sem relato**). Lição: provar pela tela de quem não está logado, não por um único arquivo.
    - **Item 3:** implementado no 9.4 (`AuthorizationRulesTests`, 3 execuções); **sem relato** do `dotnet test` e da prova de mutação.
    - **Item 7:** layout aberto sem quebra depois da troca (por relato); `head` do `flatly.min.css` não colado.
    - **Item 9:** medição feita no 9.6, **resultado não informado**; nenhum cabeçalho foi adicionado. Reavaliar na Etapa 10.
    - **Item 11:** roteiro executado, **por relato** ("tudo ok"), sem detalhe por passo. A ressalva do `LastFunctionalAdmin` da Etapa 8
      passa a ter prova manual, por relato.
    - **Registro do 9.2:** a página de auditoria tinha dois defeitos que os documentos do 8.2 davam como corrigidos: o `select` não
      preenchia `UserName` e a linha 123 da view (`#@item.@TargetLabel(item)`) imprimia o `ToString` do record. Corrigidos
      (por relato). **Pendente:** o alvo dos eventos de usuário mostra só "Usuário".
  - **Ordem:** 9.2 página de auditoria (usuário e alvo) → 9.3 itens 1 e 2 → 9.4 item 3 (e o teste opcional do item 4) → 9.5 itens
    7, 8 e 10 → 9.6 itens 9 e 11 → 9.7 documentos e `STEP-09.md`.

## Implantação (Etapa 10)

- **D-031 — Publicação como PoC (12/12/2026).** Os itens 1 a 11 propostos no 10.1 **não** tiveram aprovação formal; vale o
  que o responsável adotou e confirmou: Render com Docker (.NET 11), variáveis de ambiente no painel, migrações aplicadas da
  máquina local. **Riscos assumidos:** chaves do Data Protection não persistidas e nenhum backup. **Não implementado:**
  `MustChangePassword = true` no bootstrap. **Testes de integração:** a revisão pré-deploy do D-028 não foi feita; seguem
  declinados. Gatilho para reabrir tudo: **antes de usar dados reais de moradores**.

## Organização (Etapa 11)

- **D-032 — Reorganização de pastas (13/12/2026).** Continua por camada (sem `Features/`): resultados do serviço em
  `Services/Users/Results` e testes por área. **Revisa o D-030 (item 3):** o `AuthorizationRulesTests` não está no repositório
  e não será criado (risco assumido pelo responsável).

## Polimento visual (Etapa 12)

- **D-033 — Navbar e balcão (Fixada em 13/12/2026).** Celular primeiro; Bootstrap e Flatly, sem biblioteca nova. Nome na
  interface: "Portaria" (projeto e banco não mudam). "Usuários" e "Auditoria" em "Administração"; "Alterar senha" e "Sair" no
  menu do usuário. Início: busca, "Registrar encomenda", total e as 10 pendentes mais recentes com "Entregar"; sai o cartão
  "Pendente há mais tempo"; "Cancelar" só na listagem. Após a entrega (e no "Voltar" dela), ir ao início. A listagem passa a mostrar o
  motivo do cancelamento, visível também ao `Operator`.

## Serviços e records (Etapa 13)

- **D-034 — Serviços com interface e fim dos overrides de `ToString` (13/12/2026; escopo detalhado e aprovado em 15/12/2026; **implementada na Etapa 13**).** A
  orquestração das encomendas sai dos controllers para um serviço; os serviços são consumidos por interface. As
  transições continuam na entidade. Sem mudança de comportamento. Revisa o D-029 ("sem interface") e é exceção, pedida
  pelo responsável, à regra do `PROMPT.md` sobre interfaces. Os `record` com senha perdem o override de `ToString`.
  **Risco aceito:** registrar um deles em log ou interpolá-lo expõe a senha; cabe ao dev não fazer isso.
  - **Escopo detalhado (Fixada em 15/12/2026; "Aprovo" aos itens 1 a 7):**
    1. Interfaces só nos serviços: `IUserAdministrationService` e `IDeliveryService`, registradas com `AddScoped`. Regras
       puras e gerador de senha não mudam.
    2. O `DeliveryService` recebe escritas e leituras de encomendas, inclusive o balcão do `HomeController`; esses dois
       controllers deixam de depender do `AppDbContext`. `AuditController` e o filtro não mudam.
    3. No controller: `ModelState`, usuário logado, redirecionamentos e mensagens. No serviço: `Trim`, transação, `nowUtc`,
       auditoria e `DbUpdateConcurrencyException`. O id do usuário chega por parâmetro; o serviço não conhece `HttpContext`.
    4. Resultados em union onde há mais de um desfecho (entregar, cancelar). Transições continuam na entidade.
    5. Os seis overrides de `ToString` saem. `LoginViewModel` e `ChangePasswordViewModel` viram `class`: são argumentos de
       action, e o MVC registra os argumentos com `Convert.ToString` no nível `Trace`. Os outros quatro seguem `record`,
       com o risco aceito acima.
    6. Fora: `TimeProvider`, unificação de `Deliver` e `Cancel`, testes novos e integração. O gatilho do D-028 ("mexer de
       novo no fluxo") foi considerado, e a integração **segue declinada**.
    7. Verificação: `dotnet build`, os 31 testes, `has-pending-model-changes` e roteiro manual (criar, entregar, cancelar,
       duas abas, id inexistente, eventos de auditoria).
  - **Passos:** 13.2 interface do serviço de usuários; 13.3 `DeliveryService` com o cadastro; 13.4 entrega e cancelamento;
    13.5 listagem e balcão; 13.6 `ToString`; 13.7 roteiro manual e documentos.
  - **Resultado (Etapa 13, 15/12/2026):**
    - `IUserAdministrationService` e `IDeliveryService`, registradas com `AddScoped`, com a interface ao lado da implementação em `Services/<Área>/`. O `DeliveryService` tem `GetSummaryAsync`, `ListAsync`, `CountPendingAsync`, `ListRecentPendingAsync`, `CreateAsync`, `DeliverAsync` e `CancelAsync`. `DeliverOutcome` e `CancelOutcome` são unions com os casos `DeliveryDelivered` ou `DeliveryCancelled`, `DeliveryNotFound` e `DeliveryConflict`; este cobre a recusa por estado e o `xmin`, com a mesma mensagem, como no D-025.
    - `ListAsync` **ajusta o próprio filtro** (busca aparada, página dentro do intervalo) para a tela mostrar o que foi aplicado; o contrato está documentado na interface. `DeliveryListFilter.HasInvalidPeriod()` é método, e não propriedade, para não entrar nos valores de rota.
    - `DeliveriesController` e `HomeController` não usam mais o `AppDbContext`. `UsersController` e `AuditController` ainda consultam o contexto (leituras), **fora do escopo aprovado**.
    - **`ToString` (opção 1, escolhida pelo responsável):** `LoginViewModel` e `ChangePasswordViewModel` viraram `class`, porque o `ToString` de um `record` imprime a senha e o MVC registra os argumentos de action com `Convert.ToString` no nível `Trace` (conferido no código do `ControllerActionInvoker`). `UserCreated`, `UserCreatedViewModel`, `PasswordReset` e `PasswordResetViewModel` seguem `record` sem override, com comentário no código. A alternativa de manter `record` com override só nos dois modelos de entrada foi considerada e **não** adotada.
    - **Achado no 13.2:** o `Program.cs` não registrava `RequirePasswordChangeFilter` nem `AutoValidateAntiforgeryToken`, que o D-030 e o `ARCHITECTURE.md` davam como existentes (causa e data da remoção desconhecidas). Restaurados no ramo `fix/global-filters`. O `AutoValidateAntiforgeryToken` foi **mantido** como rede de segurança, embora cada `POST` já tenha o atributo explícito e o .NET 11 tenha proteção por cabeçalhos; o `RequirePasswordChangeFilter` não tem substituto.
    - **Testes:** nenhum teste novo. A integração segue declinada (D-028), mesmo com o gatilho "mexer de novo no fluxo" considerado. A orquestração dos serviços foi verificada só por roteiro manual (por relato).

## Ajustes em Encomendas (Etapa 14)

- **D-035 — Detalhes da encomenda e assinatura de quem retira (15/12/2026; mudança de escopo aprovada pelo responsável: "Aprovo todas as decisões").** Etapa 14, em duas partes: 14.A (detalhes) e 14.B (assinatura). **Revisa** a exclusão de "fotos e assinaturas" do `PROMPT.md` (seção 3) e a ideia futura do `ROADMAP.md` de 13/12/2026 (mesa digitalizadora ou tela): vale a **foto** da assinatura.
  - **14.A — Detalhes (sem mudança de escopo):** `GET Deliveries/Details/{id}`, só leitura, `Operator` e `Admin` (`Roles.OperatorOrAdmin`), 404 se a encomenda não existir. `IDeliveryService.GetDetailsAsync(id)` devolve `DeliveryDetails?` (modelo de saída novo, com os **nomes** de quem registrou, entregou e cancelou, por `LEFT JOIN` com os usuários). A tela mostra os dados da encomenda, com as datas no fuso do condomínio, e o bloco de entrega ou de cancelamento conforme o status. Link "Detalhes" na listagem (tabela e cartões). Fora: edição e histórico de auditoria da encomenda.
  - **14.B — Assinatura:** campo **obrigatório** "Assinatura do condômino / responsável pela retirada" na tela de entrega (foto: `<input type="file" accept="image/*" capture>`, formulário `multipart/form-data`), **sem alternativa** se a foto falhar. Vale só para as **novas** entregas: as anteriores ficam sem assinatura, e a obrigatoriedade é validação do serviço, não do banco. O controller recebe o `IFormFile` e passa `OpenReadStream()` ao serviço (`DeliverAsync` ganha o `Stream`); as demais saídas seguem como no D-034.
  - **Armazenamento (opção A):** tabela separada `delivery_signatures` no PostgreSQL (`bytea`, 1:1 com `deliveries`, nunca carregada na listagem), gravada no mesmo `SaveChanges` da entrega e da auditoria. Motivo: segundo a documentação do Render, o serviço gratuito tem sistema de arquivos efêmero (arquivos enviados se perdem a cada redeploy, reinício ou suspensão) e o disco persistente existe só em serviço pago. Descartados: disco local (só desenvolvimento ou plano pago com disco) e armazenamento externo. Mudança de esquema só por migração, com o script revisado antes de aplicar.
  - **Segurança do upload:** tipo validado pelos primeiros bytes (JPEG ou PNG), nunca por extensão ou `Content-Type`; limite de **5 MB**, também no limite de formulário da action; o nome do arquivo enviado nunca é usado nem gravado; a imagem **nunca** fica em pasta pública: é servida por ação autorizada, com `Cache-Control` que impeça cache; o conteúdo não vai para log. O validador é lógica pura.
  - **Acesso:** `Operator` e `Admin` veem os detalhes; **só o `Admin` vê a imagem** (o `Operator` vê apenas que há assinatura anexada). **Revisto em 16/12/2026:** `Operator` e `Admin` veem a imagem (ver "Revisões" no fim deste registro).
  - **Finalidade e retenção:** finalidade: comprovar quem retirou a encomenda. O **prazo de retenção está pendente de confirmação** com o responsável pelo condomínio (não inventar prazo legal). Sem rotina de exclusão por ora; o tratamento de pedido do titular (LGPD) também fica a definir.
  - **Riscos assumidos:** as imagens herdam os riscos do banco já assumidos no D-031 (sem persistência garantida nem backup no plano gratuito); o banco cresce com fotos de até 5 MB por entrega. Antes de dados reais, rever o plano do banco (`checkpoints/STEP-10.md`, seção 5).
  - **Testes:** testes unitários do validador de imagem (lógica pura). A integração segue declinada (D-028).
  - **Passos:** 14.1 decisões (este registro); 14.A.1 serviço e modelo; 14.A.2 ação e tela; 14.A.3 links na listagem; 14.B.1 migração (`delivery_signatures`, script revisado); 14.B.2 validador e testes; 14.B.3 serviço (`DeliverAsync` com `Stream`); 14.B.4 controller e tela (multipart); 14.B.5 exibição nos detalhes (só o `Admin` vê a imagem); 14.B.6 roteiro manual e documentos.
  - **Revisões (16/12/2026, na implementação; Etapa 14 concluída por relato nesse dia):**
    1. **Acesso à imagem:** `Operator` e `Admin` veem a foto (decisão do responsável: os porteiros precisam vê-la). A ação `GET Deliveries/Signature/{id}` herda o `[Authorize(Roles = Roles.OperatorOrAdmin)]` do controller. Substitui "só o `Admin` vê a imagem".
    2. **Gravação:** a entrega e a auditoria usam um `SaveChanges` e a assinatura outro, **na mesma transação** (e não no mesmo `SaveChanges`). Motivo: o conflito do duplo clique tem de sair do `UPDATE` com o `xmin` (`DeliveryConflict`), e não de uma violação de chave primária no `INSERT` da assinatura. O tudo ou nada continua valendo.
    3. **Campo da foto:** `accept="image/jpeg,image/png"` no lugar de `image/*` (só oferece o que o servidor aceita) e `capture` sem valor. Um script curto na tela recusa, no navegador, a foto acima do limite (cortesia; quem decide é o servidor).
    4. **Limite:** "5 MB" são **5 MiB** (5 * 1024 * 1024 bytes), mantidos. A média das fotos da câmera do responsável é de ~3,5 MB (medição dele). O limite do pedido é 5 MiB mais 64 KiB (`RequestSizeLimit` e `RequestFormLimits` na ação); `SignatureImageValidator.ReadWithinLimitAsync` lê em blocos e para ao passar do limite, sem confiar no `Length`.
    5. **Detalhes:** os nomes de quem registrou, entregou e cancelou vêm de subconsultas escalares em `AspNetUsers` (só `UserName`), com o mesmo efeito do `LEFT JOIN` do plano; `HasSignature` vem de um `EXISTS`, e os bytes nunca são carregados nos detalhes.
    6. **Cabeçalhos:** a ação da imagem define o `X-Content-Type-Options: nosniff` e usa `[ResponseCache(NoStore = true, ...)]`, porque o `Program.cs` não configura cabeçalhos de segurança.
    7. **Resultado do serviço:** `DeliverOutcome` ganhou `DeliveryInvalidSignature` (foto vazia, grande demais ou de tipo não aceito, com uma só mensagem). O `DeliverAsync` sem `Stream` existiu apenas como ponte entre o 14.B.3 e o 14.B.4 e foi removido.
    8. **Testes:** `SignatureImageValidatorTests` (21 execuções); total esperado: 52 ("verdes" por relato).

- **D-036 — Otimização das imagens de assinatura com Magick.NET (Proposta, 16/12/2026; não aprovada; por último).** Ideia do responsável: processar a imagem no servidor (redimensionar, remover metadados e converter, de preferência para WebP) antes de gravar em `delivery_signatures`. Ordem combinada: depois do relatório `.xlsx` e do módulo de chaves. Especificação e notas de adaptação em `ImageMagick.md` (sugestão de caminho: `docs/proposals/ImageMagick.md`). Pontos já levantados: aplicar a orientação EXIF antes de remover os metadados; limites de recursos contra imagem maliciosa; versões antigas do pacote com avisos de segurança de severidade alta (manter atualizado); suporte ao sistema da imagem Docker e ao .NET 11; **licença não confirmada**; a entrada segue validada pelo `SignatureImageValidator`. Alternativa de reserva: reduzir a foto no navegador (`<canvas>`).

## Pendências de negócio e restrições futuras

- **Retenção e LGPD:** o prazo **não** será inventado; vale para `deliveries`, para as imagens de assinatura (D-035) e para `Reason`, `UserId` e os JSON do
  `audit_events`. Quem pode consultar os registros e por quanto tempo é do responsável pelo condomínio.
- **Espaço das imagens de assinatura (16/12/2026):** a média das fotos da câmera, medida pelo responsável, é de ~3,5 MB por entrega, e o limite de 5 MiB foi mantido. Com poucos GB livres no banco, o espaço acaba em meses (por exemplo, com 5 GB livres e 20 entregas por dia, em ~73 dias; contas do assistente, números ilustrativos). **Antes de dados reais:** a otimização (D-036), uma retenção que apague fotos antigas ou mais espaço. Acompanhar com `SELECT count(*), pg_size_pretty(sum(length(content))) FROM delivery_signatures;`.
- **Backup e plano de hospedagem:** Etapa 10. **Recuperação sem `Admin` funcional:** procedimento SQL documentado na Etapa 10
  (esse SQL não passa pela auditoria da aplicação).
- **Fuso:** `America/Sao_Paulo` fixo em `CondominiumTime`; tornar configurável e garantir o `tzdata` em produção.
- **Chave de idempotência do `Create`:** adiada; só se aparecer duplicidade real (Etapa 9). **Decidido no D-030 (item 6): não fazer no MVP.**
- **Alvo dos eventos de usuário na auditoria (11/12/2026):** mostrar o nome do usuário-alvo (segundo `LEFT JOIN` por `EntityId`) é
  decisão do responsável; fora do D-030.
- **Ordem MVP × chaves (11/12/2026):** o responsável optou por publicar o MVP primeiro; o módulo de chaves segue para depois do deploy.
- **Módulo de chaves das áreas comuns (08/12/2026; agora a Etapa 15):** proposta futura, fora do escopo; exige aprovação explícita. Regras iniciais em `regra_chaves.md` (v0, não é decisão).
- **Reorganização de pastas (intenção de 29/11/2026; feita na Etapa 11, ver D-032):** sem mudança de comportamento, em
  ramo e PR próprios. **Momento definido em 10/12/2026: num refactor depois do MVP** (o desenho continua não decidido). Nove travas que ela **não pode violar**:
  1. Valores gravados como texto não podem ser renomeados: `AuditAction`, `DeliveryStatus` e as constantes de
     `AuditEntityTypes` (`"Delivery"`, `"User"`).
  2. Nomes de tabelas, colunas e constraints não mudam.
  3. Migrações já aplicadas não têm o conteúdo alterado; depois de mover entidades, `dotnet ef migrations has-pending-model-changes`
     deve dizer "sem mudanças"; se acusar, **não** aplicar nada sem revisar o script (risco de `DROP`/`CREATE`).
  4. Configurações do EF continuam registradas uma a uma.
  5. Sem novas camadas (interfaces, repositórios, application/domain/infrastructure) sem decisão registrada; manter dois
     projetos.
  6. Ordem do pipeline: `UseRouting`, `UseAuthentication`, `UseAuthorization`.
  7. Sem política global de autorização: cada controller com o seu `[Authorize]`; `AuditController` e `UsersController` só
     `Admin`. **Revista pelo D-030 (item 1, 11/12/2026):** cada controller continua com o seu `[Authorize]` (papéis
     por controller); passa a existir uma política de *fallback* (usuário autenticado) só para cobrir o esquecimento.
  8. Transação explícita onde há mais de um `SaveChanges` e uma única variável `nowUtc` por operação.
  9. Verificação mínima ao final: `dotnet build` verde, `dotnet test` com todos os testes passando, `has-pending-model-changes`
     sem mudanças e um login real do administrador.
  - O mover dos 10 tipos de resultado para `Services/Users` (ver `PROGRESS.md`) é uma pequena instância disso e segue as
    mesmas travas; desde 10/12/2026 entra nesse refactor, junto com a limpeza de `UserNotFound.cs` e `UnexpectedFailure.cs`.
