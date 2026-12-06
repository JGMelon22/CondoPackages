# Roadmap

Legenda de estado: `Pendente` · `Em andamento` · `Aguardando validação` · `Concluída`

> Uma etapa só passa a `Concluída` depois que o responsável pelo projeto confirmar que os critérios foram atendidos.

_Última atualização: 06/12/2026 (Etapa 8 em andamento: 8.1 a 8.6c concluídos; D-029 fixada; D-027 não aprovada)._

> **Pilha atual:** .NET 11 (STS) e EF Core 11 (pacotes `11.0.0`), decisão do responsável confirmada em 23/11/2026
> (revisão do D-002 em `DECISIONS.md`). Os textos desta página que citam ".NET 10" ou pacotes `10.0.x` descrevem a época.

## Visão geral

| # | Etapa | Estado | Depende de |
| --- | --- | --- | --- |
| 1 | Fundação do projeto | **Concluída** (confirmada em 01/11/2026) | — |
| 2 | PostgreSQL e EF Core | **Concluída** (confirmada em 02/11/2026) | 1 |
| 3 | Identity e autorização | **Concluída** (confirmada em 04/11/2026) | 2 |
| 4 | Cadastro de encomendas | **Concluída** (confirmada em 08/11/2026; testes automatizados adiados, D-021) | 3 |
| 5 | Listagem, pesquisa e filtros | **Concluída** (confirmada em 12/11/2026, em grande parte por relato) | 4 |
| 6 | Entrega e cancelamento | **Concluída** (confirmada em 23/11/2026, em grande parte por relato; ver `checkpoints/STEP-06.md`) | 5 |
| 7 | Auditoria | **Concluída** (confirmada em 28/11/2026, em grande parte por relato, com a ressalva do critério 2; ver `checkpoints/STEP-07.md`) | 6 |
| 8 | Gerenciamento de usuários | **Em andamento** (8.1 a 8.6c concluídos em 06/12/2026; D-029) | 3, 7 |
| 8B | Relatório mensal de entregas (.xlsx) | **Proposta**, a aprovar (D-027) | 5, 6 (e 7, se a exportação for auditada) |
| 9 | Revisão de segurança e testes | Pendente | 1–8 |
| 10 | Preparação e implantação (Render) | Pendente | 9 |

## Detalhamento

### Etapa 1 — Fundação do projeto
- Confirmar pré-requisitos e versão do SDK .NET.
- Criar aplicação MVC (Controllers + Views), confirmar Bootstrap, criar projeto NUnit.
- Executar a aplicação localmente; criar a documentação inicial.
- **Critério de conclusão:** a aplicação executa localmente e a estrutura criada é compreendida.
- **Estado:** Concluída — confirmada pelo responsável em 01/11/2026 (ver `checkpoints/STEP-01.md`).

### Etapa 2 — PostgreSQL e EF Core
- Acesso ao PostgreSQL, segredos de desenvolvimento, `DbContext`, primeiras entidades, migrações.
- **Critério:** a aplicação acessa o banco local e as migrações funcionam.
- **Passos:** 2.1 PostgreSQL em Docker · 2.2 Npgsql e ferramentas do EF Core · 2.3 string de conexão no User Secrets · 2.4 `Package` e `AppDbContext` · 2.5 migração `InitialCreate` · 2.6 validação pela aplicação em execução.
- **Estado:** Concluída — confirmada pelo responsável em 02/11/2026 (ver `checkpoints/STEP-02.md`).

### Etapa 3 — Identity e autorização
- ASP.NET Core Identity, login/logout, papéis `Operator` e `Admin`, sem cadastro público, criação segura do primeiro administrador.
- **Critério:** usuários autorizados entram; páginas protegidas ficam inacessíveis sem a permissão adequada.
- **Passos:**
  - 3.1 Abordagem: núcleo do Identity com `AccountController` próprio, documentação do .NET 10 conferida (D-016).
  - 3.2 Pacote do Identity, `ApplicationUser`, `AppDbContext : IdentityDbContext<ApplicationUser>`, `AddIdentity` e `UseAuthentication`.
  - 3.3 Migração `AddIdentity` criada, revisada e aplicada (D-017).
  - 3.4 Opções de senha, bloqueio e cookie (D-018).
  - 3.5 `AccountController`, `LoginViewModel` e views de login e acesso negado.
  - 3.6 `[Authorize]` no `HomeController`, `_LoginPartial` e layout.
  - 3.7 Papéis e primeiro administrador na inicialização (D-019).
  - 3.8 Verificação da negação de acesso por papel.
- **Estado:** Concluída — confirmada pelo responsável em 04/11/2026, em grande parte por relato (ver `checkpoints/STEP-03.md`). O acesso de um usuário `Operator` e os testes automatizados de autenticação/autorização ficam para as Etapas 8 e 9.

### Etapa 4 — Cadastro de encomendas
- Modelo, validações, formulário MVC, associação ao usuário autenticado, testes.
- **Critério:** um usuário autorizado registra uma encomenda válida.
- **Passos:**
  - 4.1 Comparação do modelo com o prompt; campos, limites e decisões de desenho aprovados (D-020).
  - 4.2 `Package` e `AppDbContext` atualizados; migração `AddPackageRegistrationFields` revisada e aplicada.
  - 4.3 `CreatePackageViewModel` e `PackagesController` (`GET` e `POST` de `Create`).
  - 4.4 View `Create`, validações no navegador e no servidor, conferência no banco; link no menu (`_Layout`).
  - 4.5 Testes automatizados: **adiados por decisão do responsável** (D-021).
- **Estado:** Concluída — confirmada pelo responsável em 08/11/2026, com o critério atendido por relato (cadastro válido
  gravado e conferido no banco; validações funcionando). **Pendente (não bloqueia):** testes automatizados (D-021) e o
  acesso de um usuário `Operator`, que só pode ser exercitado depois da Etapa 8 (ver `checkpoints/STEP-04.md`).
- **Melhoria (D-022, Fixada):** dropdown de apartamentos (`201` a `1506` e `Cobertura`, 85 opções) com validação no servidor,
  implementado em 09/11/2026 (por relato).
- **Nomes (D-023):** a partir de 09/11/2026, `Package` passou a `Delivery` no código; a tabela é `deliveries` (ver a
  correção do D-023 em `DECISIONS.md`). Os passos acima mantêm os nomes da época.

### Etapa 5 — Listagem, pesquisa e filtros
- Listagem (todos os status, com filtro por status), pesquisa por apartamento/destinatário, filtros por status e período,
  paginação no banco.
- **Critério:** consulta sem carregar todos os registros; filtros verificáveis.
- **Passos:**
  - 5.1 `PagedResponseOffSet<T>` (paginação por offset).
  - 5.2 Correções de arquivos já entregues (view `Create`, `Add`, `DbSet<Delivery> Deliveries`, `CreateDeliveryViewModel`).
  - 5.3 Tipos da listagem (`DeliveryListFilter`, `DeliveryListItem`, `DeliveryListViewModel`, `ToLabel()`).
  - 5.4 Action `Index` com paginação no banco e view mínima.
  - 5.5a Consulta com filtros (busca única com `ILike`, status e período em horário de Brasília).
  - 5.5b Tela: formulário GET, links da paginação com filtros, estados vazios e mensagens de validação.
  - 5.6 Destino do redirect do cadastro: continua voltando ao `Create` (decisão).
  - 5.7 Índices adiados (decisão); limpeza dos dados de teste autorizada (execução pelo responsável).
- **Estado:** Concluída — confirmada pelo responsável em 12/11/2026, em grande parte por relato; testes automatizados
  adiados (D-021). Ver `checkpoints/STEP-05.md` e a revisão do D-024 em `DECISIONS.md`.

### Etapa 6 — Entrega e cancelamento
- Entrega com nome de quem retirou; cancelamento com justificativa; transições validadas; concorrência.
- **Critério:** transições proibidas são impedidas e conflitos tratados de forma compreensível.
- **Passos:**
  - 6.1 Decisões (D-025): estados finais, quem entrega e cancela, colunas, token de concorrência, onde ficam as regras,
    testes, limites. **Concluído em 15/11/2026.**
  - 6.2 Modelo e migração `AddDeliveryAndCancellationFields` (seis colunas anuláveis, `Version` mapeada para `xmin`),
    revisada com `migrations script` e aplicada. **Concluído em 15/11/2026** (script, snapshot e `information_schema`
    conferidos; ver `PROGRESS.md`).
  - 6.3 Entrega (só `Pending`; nome de quem retirou; data e usuário definidos no servidor; conflito tratado).
    **Concluído por relato** (entrega registrada em 17/11/2026), em duas partes: 6.3a (tela de confirmação, `GET Deliver`) e
    6.3b (`POST Deliver` e mensagens na listagem). Confirmado: o log do console mostra o
    `UPDATE ... WHERE id = @p4 AND xmin = @p5` e a conferência no banco mostrou o registro 46 `Delivered` com o nome e o
    usuário gravados. O `Trim` e a validação com nome vazio não ficaram provados individualmente (ver `PROGRESS.md`).
  - 6.4 Cancelamento com justificativa (estado verificado; nada de apagar o registro). **Concluído por relato**, em duas
    partes: 6.4a (tela de confirmação, `GET Cancel`, confirmada pelos cinco testes e por print) e 6.4b (`POST Cancel`;
    "build limpo e testes manuais passaram").
  - 6.5 Botões na listagem (só para pendentes), confirmação, bloqueio de duplo envio e mensagens, dividido em quatro
    partes:
    - 6.5a Botões "Entregar" e "Cancelar" nas linhas pendentes (links GET para as telas de confirmação).
      **Concluído por relato.**
    - 6.5b Bloqueio de duplo envio no navegador (`data-prevent-double-submit` + `site.js`, em jQuery). **Concluído por
      relato** (teste com *throttling* barrou a duplicação). Chave de idempotência avaliada e adiada (ver `DECISIONS.md`).
    - 6.5c Correção das divergências das views: `Index` em horário de Brasília, textos dos estados vazios (com o
      link "Limpar filtros" dentro do alerta), `maxlength` e `Trim` da busca, datas dos filtros em `yyyy-MM-dd`
      (acréscimo ao plano), apartamento no `Create` (rótulo e mensagem de validação) e `[ValidateAntiForgeryToken]`
      no `POST Deliver` (faltava). **Concluído por relato** (21/11/2026).
    - 6.5d Coluna "Retirado por" (`CollectedByName`) na listagem, sem join com `AspNetUsers`: opção (a), decidida
      pelo responsável em 21/11/2026 (o funcionário que registrou ou entregou fica para as Etapas 7 e 8). **Concluído por relato** (21/11/2026).
  - 6.6 Testes e fechamento, dividido em quatro partes:
    - 6.6a Testes unitários de `TryMarkAsDelivered` e `TryCancel` (4 métodos, 6 execuções, D-025). **Concluído**
      (22/11/2026; `dotnet test` com 6 de 6, saída colada).
    - 6.6b Testes manuais (nome vazio e só espaços, `Trim`, justificativa vazia, token removido, duas abas).
      **Concluído por relato**, sem saídas coladas.
    - 6.6c Acertos: `AsNoTracking` no `GET Cancel`, mensagem da exceção e `SetDeliverySummary` alinhados no `POST Cancel`,
      `;` final no `site.js`. **Concluído por relato.**
    - 6.6d Fechamento: `STEP-06.md` e atualização de `PROGRESS.md`, `HANDOFF.md` e `DECISIONS.md`. **Concluído**
      (22/11/2026).
- **Estado:** Concluída — iniciada em 15/11/2026 e confirmada pelo responsável em 23/11/2026, em grande parte por
  relato. Cancelar é a "exclusão" do sistema: o registro não é apagado (PROMPT, seção 6.2) e guarda quem cancelou, quando
  e por quê. `Delivered` e `Cancelled` são estados finais (D-025). **Pendências que não bloqueiam:** o ramo do
  `DbUpdateConcurrencyException` não tem teste (D-025, item d); os testes manuais do 6.6b não têm saídas coladas; o acesso
  de um `Operator` só poderá ser exercitado depois da Etapa 8; como corrigir uma entrega registrada por engano
  (pendência de negócio). Ver `checkpoints/STEP-06.md`.

### Etapa 7 — Auditoria
- `AuditEvent`, registro de criação/entrega/cancelamento/ações administrativas, mesma transação, página restrita a administradores.
- **Critério:** ações rastreáveis; falha de auditoria não deixa operação parcialmente persistida.
- **Passos (D-028):**
  - 7.1 Decisões (D-028, **Fixada** em 23/11/2026). O D-026 foi decidido para a Etapa 7 em 27/11/2026: sem
    `DeliveryService`. **Concluído.**
  - 7.2a Configuração das entidades em `IEntityTypeConfiguration<T>` (D-010), sem mudar o esquema. **Concluído por
    relato.**
  - 7.2 `AuditEvent`, `AuditAction`, `AuditEventConfiguration` e migração `AddAuditEvents` (`20261124214236`): script
    colado e revisado, aplicada. **Concluído** (conferência no banco por relato).
  - 7.3 Auditoria do `Create` (transação explícita, dois `SaveChanges`). **Concluído** (`SELECT` colado; prova de
    atomicidade por relato).
  - 7.4 Auditoria da entrega (mesmo `SaveChanges`). **Concluído** (`SELECT` colado; o `nowUtc` único foi corrigido).
  - 7.5 Auditoria do cancelamento. **Concluído** (`SELECT` colado; `dotnet test` com 10 de 10, saída colada).
  - 7.6 Página de consulta restrita ao `Admin`: **7.6a** `AuditController`, filtro, consulta e ViewModels e **7.6b**
    view e link no menu. **Concluído por relato** (build ok, listagem e filtro funcionando; commit e push feitos).
  - 7.7 Testes de consistência com PostgreSQL real (Testcontainers): **declinados por ora** (28/11/2026; ver o D-028,
    revisões). Fechamento (`STEP-07.md`): **concluído** (28/11/2026).
- **Estado:** Concluída — confirmada pelo responsável em 28/11/2026, em grande parte por relato, **com a ressalva do
  critério 2** (falha de auditoria sem gravação parcial): atendido por desenho e provado por falha forçada só no
  `Create` (por relato); sem teste automatizado (testes de integração declinados por ora). Pendências que não bloqueiam:
  a prova da falha no `Deliver` e no `Cancel` e o teste das duas abas com a auditoria ligada (sem saída colada); a
  consulta de duplicidade de eventos veio vazia (por relato). Ver `checkpoints/STEP-07.md`.

### Etapa 8 — Gerenciamento de usuários
- Criar/gerenciar usuários, ativar/desativar, restringir papéis, impedir ausência de administrador funcional, auditar.
- **Decisões (D-029, Fixada em 29/11/2026):** o `Admin` cria `Operator` e `Admin` (papel de lista fechada, um por
  usuário); senha temporária gerada, mostrada uma vez, com troca obrigatória no primeiro acesso (`MustChangePassword`);
  desativação pelo bloqueio nativo (`LockoutEnd = UserLockout.DeactivatedUntil`) com derrubada da sessão; "administrador funcional" =
  `Admin` não desativado, e ninguém desativa nem rebaixa a própria conta; auditoria na mesma transação;
  `UserAdministrationService` concreto, sem interface, com resultados em union, uma por operação (`CreateUserOutcome`,
  `DeactivateUserOutcome`, `ReactivateUserOutcome`, `ChangeRoleOutcome`); o cookie é revalidado a cada 1 minuto (8.5).
- **Passos:** 8.1 decisões **(concluído)** · 8.2 ajustes prévios **(concluído)** · 8.3 `MustChangePassword`, migração e
  ações de auditoria **(concluído)** · 8.4a serviço `CreateAsync` e gerador de senha **(concluído)** · 8.4b lista de
  usuários **(concluído)** · 8.4c criar usuário **(concluído)** · 8.4d teste manual com `Operator` e prova de falha sem gravação parcial **(concluído)** · 8.5 desativar
  e reativar, regra do último `Admin`, derrubar a sessão **(concluído)** · 8.6 trocar papel **(concluído)** · 8.7 redefinir e alterar senha, troca
  forçada · 8.8 testes e fechamento (`STEP-08.md`).
- **Aviso:** nenhuma conta real deve ser criada antes do 8.7 (a troca forçada só passa a valer nele).
- **Critério:** administração funciona e é protegida por autorização no servidor.

### Etapa 8B — Relatório mensal de entregas (**proposta**, a aprovar; mudança de escopo)
- Exportar a relação de entregas de um mês em `.xlsx` com ClosedXML; o PDF, se necessário, é feito pelo usuário a partir
  do Excel ou do Google Sheets (sem PDF no backend).
- **Em aberto:** critério do mês (recebidas, entregues ou com movimento), quem exporta, colunas e se incluem o
  funcionário. Estrutura de pastas, verificações e cuidados em D-027. Posição sugerida: depois da Etapa 8 e antes da 9,
  para a revisão de segurança cobrir a exportação.
- **Critério (proposto):** o `Admin` baixa o `.xlsx` de um mês; o arquivo não traz `Description`; texto livre não vira
  fórmula; o mês é calculado no horário de Brasília.

### Etapa 9 — Revisão de segurança e testes
- Revisar autenticação, autorização, CSRF, cookies, validação, logs, configuração e migrações; documentar limitações.
- **Critério:** riscos e limitações identificados; testes relevantes executados pelo responsável.

### Etapa 10 — Preparação e implantação
- Consultar documentação oficial atual do Render, avaliar plano gratuito, configurar produção, documentar migrações e bootstrap, definir backup/recuperação.
- Implantar somente após confirmação da estratégia.
- **Critério:** procedimento documentado; custos, limites, riscos e recuperação compreendidos.

## Fora do escopo do MVP

Portal de moradores, notificações, app móvel, PWA/offline, visitantes/veículos, ocorrências gerais, QR Code/código de barras, fotos/documentos/assinaturas, integrações com transportadoras, API REST separada, frontend SPA, microsserviços, filas/workers, cache (Redis), CQRS/MediatR, event sourcing e abstrações sem necessidade concreta.

Qualquer mudança de escopo exige aprovação explícita e registro em [`DECISIONS.md`](DECISIONS.md).
