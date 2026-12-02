# Checkpoint — Etapa 7: Auditoria

_Período: 23/11/2026 a 28/11/2026 · Estado: **concluída, com a ressalva do critério 2** (confirmada pelo responsável em 28/11/2026)._

> A maior parte da validação foi **por relato** do responsável. Ficam indicadas as saídas coladas na conversa
> (script da migração, `SELECT`s, `dotnet test`, `dotnet build`) e o que não foi executado.

## 1. Objetivo da etapa

Registrar quem fez o quê nas operações sobre encomendas (criação, entrega e cancelamento), na **mesma transação** da
operação, de modo que uma falha da auditoria não deixe a operação parcialmente gravada, e oferecer uma consulta restrita a
administradores (ROADMAP, Etapa 7; PROMPT, seções 6.3, 8 e 12).

## 2. O que foi implementado

- **7.1 Decisões (D-028):** escopo, campos do `AuditEvent`, conteúdo mínimo de `OldValues`/`NewValues` (sem dados
  pessoais), eventos montados por métodos estáticos (sem interceptor), transação (explícita só no `Create`), consulta
  só para `Admin` e limites assumidos. O D-026 foi decidido para a Etapa 7: **sem `DeliveryService`**.
- **7.2a Configuração em classes:** `Data/Configurations/DeliveryConfiguration.cs` e `AppDbContext` com
  `ApplyConfigurationsFromAssembly` (D-010). **Por relato**; o script do 7.2 não trouxe `ALTER` fora de `audit_events`.
- **7.2 Modelo e migração:** `AuditAction`, `AuditEvent`, `AuditEventConfiguration` e a migração `AddAuditEvents`
  (`20261124214236`): `audit_events` com `id bigint` (identity), `occurred_at_utc timestamptz`, `user_id text` (FK
  `RESTRICT`), `action`, `entity_type` e `entity_id` `varchar(50)`, `old_values` e `new_values` `jsonb`, `reason
  varchar(500)` e o índice `ix_audit_events_user_id`.
- **7.3 Auditoria do `Create`:** `AuditEvent.ForDeliveryCreated`; transação explícita com **dois** `SaveChanges` (o `Id` só
  existe depois do `INSERT`); guarda `RequiredId` que lança exceção se a encomenda não tem `Id`.
- **7.4 Auditoria da entrega:** `ForDeliveryDelivered` (via `ForStatusChange`); `POST Deliver` com `Add(evento)` depois do
  `TryMarkAsDelivered` e **um** `SaveChanges`; uma variável `nowUtc` só.
- **7.5 Auditoria do cancelamento:** `ForDeliveryCancelled(..., reason)`; `POST Cancel` no mesmo molde, com a justificativa
  (já com `Trim`) igual nas duas tabelas.
- **7.6 Consulta:** `AuditController` (`[Authorize(Roles = Roles.Admin)]`, só `GET`), filtro por ação (`ActionType`) e período
  em horário de Brasília, 20 por página, `LEFT JOIN` com `AspNetUsers` depois da paginação, `AuditActionExtensions.ToLabel()`,
  view `Views/Audit/Index.cshtml` e o link "Auditoria" no menu, visível só para `Admin`.
- **7.7 Testes:** 4 testes unitários do `AuditEvent` (classe `AuditEventsTest`). Os **testes de integração com
  Testcontainers foram declinados por ora** (28/11/2026; D-028, revisões).
- **Correção do bootstrap:** `IdentityBootstrap.cs` passou a testar `roleResult.Succeeded` (antes testava `createResult`).

## 3. Arquivos criados e alterados

Novos: `Models/Audit/AuditAction.cs`, `AuditEvent.cs`, `AuditActionExtensions.cs`, `AuditListFilter.cs`, `AuditListItem.cs`,
`AuditListViewModel.cs`; `Data/Configurations/DeliveryConfiguration.cs`, `AuditEventConfiguration.cs`;
`Controllers/AuditController.cs`; `Views/Audit/Index.cshtml`; `Migrations/20261124214236_AddAuditEvents.cs` e `.Designer.cs`;
a classe de testes `AuditEventsTest` em `CondoPackages.Tests/`; `docs/checkpoints/STEP-07.md`.

Alterados: `Data/AppDbContext.cs`, `Controllers/DeliveriesController.cs`, `Migrations/AppDbContextModelSnapshot.cs`,
`Views/Shared/_Layout.cshtml`, `Data/IdentityBootstrap.cs`, `docs/ROADMAP.md`, `docs/DECISIONS.md`, `docs/PROGRESS.md`,
`docs/HANDOFF.md`, `docs/ARCHITECTURE.md` (refeito), `docs/checkpoints/STEP-06.md`. (Caminhos de código relativos a `CondoPackages.Web/`, exceto os testes.)

## 4. Decisões tomadas

- **D-028 (Fixada em 23/11/2026)**, itens 1 a 9, com o adendo de implementação de 27/11/2026 e as duas lições registradas:
  o `Create` precisa de dois `SaveChanges`, e cada operação usa uma única variável `nowUtc`.
- **D-026, parte da Etapa 7 (27/11/2026):** sem `DeliveryService` e sem extração de `Deliver`/`Cancel`; gatilhos para
  reabrir em `DECISIONS.md`. A proposta como um todo continua **não aprovada**.
- **D-010 (nota de 23/11/2026):** configuração em classes `IEntityTypeConfiguration<T>`.
- **Revisão do D-002 e do D-008 (23/11/2026):** o projeto está em .NET 11 e EF Core 11.
- **Correção do D-019 (23/11/2026):** `roleResult` no bootstrap.
- **Testes de integração com Testcontainers declinados por ora (28/11/2026):** com as condições para reabrir e as notas
  técnicas do desenho.

## 5. Comandos fornecidos e o que foi confirmado

| Comando | Estado |
| --- | --- |
| `dotnet ef --version` | **Saída colada:** 11.0.0 |
| `dotnet ef migrations add AddAuditEvents` | **Saída colada** (build ok, migração criada) |
| `dotnet ef migrations script <migração anterior>` | **Saída colada e revisada** (só `CREATE TABLE audit_events`, a FK, o índice e o histórico) |
| `dotnet ef database update` | Aplicado por relato; saída não colada |
| `information_schema` e restrições de `audit_events` | Por relato ("deu bom") |
| `dotnet ef migrations has-pending-model-changes` | Não informado |
| `dotnet build` | Verde, **saída colada** (27/11/2026) |
| `dotnet test` | **Saída colada:** 10 de 10 |
| `SELECT` do evento da encomenda 52 (criação), do evento 3 (entrega) e do evento 4 (cancelamento) | **Saídas coladas** |
| Consulta de duplicidade de eventos (`HAVING count(*) > 1`) | Por relato: **veio vazia** |
| `dotnet run` e uso da página de auditoria | Por relato (listar e filtrar) |

### 5.1 Testes e resultados

- **Automatizados:** 10 de 10 (saída colada): 6 execuções de `DeliveryTransitionsTests` e 4 de `AuditEventsTest` (criação,
  entrega e cancelamento do evento, e a guarda `RequiredId`). Teste de mutação: **não informado**.
- **Manuais:** `SELECT`s colados dos três caminhos felizes. Os dois bugs da etapa foram achados assim: `entity_id = '0'`
  no `Create` (um só `SaveChanges`) e a diferença de 1 µs na entrega (duas chamadas a `DateTime.UtcNow`); ambos corrigidos.
- **Por relato:** a prova de atomicidade do `Create` (falha forçada do evento desfez a encomenda), o `DELETE` do evento
  antigo com `entity_id = '0'` e o funcionamento da página de auditoria.
- **Não executados:** a prova de falha da auditoria no `Deliver` e no `Cancel`; testes de integração (declinados).

## 6. Problemas conhecidos e pendências

- **A atomicidade não tem teste automatizado.** Só a falha no `Create` foi provada (por relato). No `Deliver` e no
  `Cancel` a garantia vem do desenho (um `SaveChanges`) e não foi provada por falha forçada. **Risco aceito:** uma
  regressão futura passa sem alarme. Reabrir na Etapa 9 ou antes do deploy (D-028, revisões).
- Página de auditoria: **não informados** a paginação com mais de uma página, o período inválido, o valor forjado de
  `actionType` e o acesso anônimo. O acesso de um `Operator` só poderá ser exercitado depois da Etapa 8.
- A consulta de duplicidade veio vazia, o que mostra que nenhuma encomenda tem dois eventos iguais, mas não prova que o
  conflito entre duas abas foi exercitado com a auditoria ligada.
- Itens por relato: 7.2a, conferência das colunas no banco, atomicidade do `Create`, `DELETE` do evento 1.
- `has-pending-model-changes` não informado.
- Retenção da auditoria (LGPD) e reforço no banco (`REVOKE UPDATE, DELETE` ou trigger): pendentes para a Etapa 10; suporte
  ao .NET 11 no Render a confirmar na Etapa 10.
- A listagem de encomendas continua sem a coluna "registrado por/entregue por"; a página de auditoria mostra quem agiu.
- Duplicação `Deliver`/`Cancel` mantida (D-026), com gatilhos para reabrir.
- A guarda chama-se `RequiredId` no código (o texto original dizia `RequireId`); só o nome.
- `ARCHITECTURE.md` refeito em 28/11/2026; `README.md` ainda desatualizado; salvar o `PROMPT.md` em `docs/PROMPT.md`, com uma nota de vigência no topo (stack em .NET 11; testes de integração declinados).

## 7. Critérios de conclusão e estado real

| Critério | Estado |
| --- | --- |
| Ações rastreáveis (criação, entrega e cancelamento) | Atendido: `SELECT`s colados dos três eventos; página de consulta (por relato) |
| Falha de auditoria não deixa operação parcialmente persistida | **Atendido em parte:** desenho correto (um `SaveChanges` em entrega e cancelamento; transação explícita no `Create`); falha provada só no `Create` (por relato); sem teste automatizado |
| Evento gravado na mesma transação da operação | Atendido por desenho; evidências acima |
| Consulta restrita a administradores | Atendido no servidor (`[Authorize(Roles = Roles.Admin)]`); link só para `Admin`; o acesso negado de `Operator` não pôde ser testado |
| Consulta paginada no banco | Atendido no código; paginação com mais de uma página não informada |

**Estado: concluída, com a ressalva do critério 2 (confirmada pelo responsável em 28/11/2026).**

## 8. Próxima etapa sugerida

**Etapa 8 — Gerenciamento de usuários**, começando pelo 8.1 (decisões), sem implementar antes da aprovação. Pontos a
decidir (ver "Decisões pendentes" em `DECISIONS.md`): se o `Admin` cria também outros `Admin`, senha inicial e troca no
primeiro acesso, desativação e regra do último administrador. Considerar: o `UserAdministrationService` do D-026
(proposta); criar usuário e atribuir papel são duas gravações (a lição do `roleResult`); a auditoria já aceita ações
novas (`EntityId` é texto, `Action` é enum gravado como texto).

## 9. Como continuar em uma conversa nova

Seguir `docs/HANDOFF.md`, seções 11 e 12 (lista de anexos, o que colar como bloco e a mensagem sugerida). Não repetir as
Etapas 1 a 7.

## 10. Correções posteriores (29/11/2026)

> O texto acima é o registro de 28/11/2026 e **não foi alterado**. Na retomada da Etapa 8, três afirmações foram
> conferidas contra o código e corrigidas (ver o D-029 em `DECISIONS.md`).

- **`AppDbContext`:** a seção 2 (7.2a) dizia `ApplyConfigurationsFromAssembly`. O código usa `ApplyConfiguration(new ...)`
  uma a uma, e o responsável optou por **manter o registro manual** (revisão do D-010, 29/11/2026).
- **Página de auditoria:** a seção 2 (7.6) e a seção 6 diziam que a página mostrava quem agiu. Até o 8.2 a coluna
  "Usuário" mostrava "—" em todas as linhas, porque o `select` do `AuditController` nunca atribuía `UserName`. Corrigido
  no 8.2 (e acrescentados `EntityType` e a coluna "Alvo").
- **Testes:** o `AuditEventsTest.cs` enviado em 29/11/2026 tinha **3** testes (criação, entrega e cancelamento do
  evento), e não 4. O teste da guarda (`Should_Throw_When_DeliveryHasNoId`) existe, mas está em outra classe (a esclarecer).
- **Rótulo:** "Entregada registrada" (em `AuditActionExtensions`) foi corrigido para "Encomenda entregue" no 8.3.
- **Acesso do `Operator`:** a pendência "acesso negado de um `Operator` na página de auditoria" (seções 5 e 6) foi
  exercitada em 29/11/2026, no passo 8.4d (**por relato**): `porteiro1` recebeu acesso negado em `/Audit` e em `/Users`.
