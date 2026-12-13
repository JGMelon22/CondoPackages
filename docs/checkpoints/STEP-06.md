# Checkpoint — Etapa 6: Entrega e cancelamento

_Período: 15/11/2026 a 22/11/2026 · Estado: **concluída** (confirmada pelo responsável em 23/11/2026)._

> Nomes de código: `Delivery`/`Deliveries` (D-023). A maior parte da validação foi **por relato** do responsável, sem
> saídas coladas, salvo onde indicado.

## 1. Objetivo da etapa

Permitir marcar uma encomenda como entregue (com o nome de quem retirou) e cancelá-la (com justificativa), validando as
transições de estado e protegendo contra operações concorrentes conflitantes. Critério de conclusão (PROMPT, seção 15): o
fluxo impede transições proibidas e trata conflitos de forma compreensível.

## 2. O que foi implementado

- **6.1 Decisões (D-025):** `Delivered` e `Cancelled` são estados finais; `Operator` e `Admin` entregam e cancelam; regras em
  `TryMarkAsDelivered` e `TryCancel` na própria `Delivery`; token `xmin`; limites 200 e 500.
- **6.2 Modelo e migração:** seis colunas anuláveis (`DeliveredAtUtc`, `DeliveredByUserId`, `CollectedByName`,
  `CancelledAtUtc`, `CancelledByUserId`, `CancellationReason`) e `Version` (`[Timestamp]`, mapeada para `xmin`, sem coluna).
  Migração `AddDeliveryAndCancellationFields` (`20261115131647`), revisada em 3 tentativas e aplicada.
- **6.3 Entrega:** `GET`/`POST Deliver`, `DeliveryViewModel`, view `Deliver.cshtml`, `ConflictMessage` única para recusa por
  estado e `DbUpdateConcurrencyException`, alertas de `TempData` no `Index`.
- **6.4 Cancelamento:** `GET`/`POST Cancel`, `CancelViewModel`, view `Cancel.cshtml`, no mesmo molde da entrega.
- **6.5a/6.5b:** botões "Entregar" e "Cancelar" nas linhas `Pending`; bloqueio de duplo envio com
  `data-prevent-double-submit` e jQuery em `site.js`.
- **6.5c/6.5d:** correção das divergências das views (datas em Brasília, estados vazios, `maxlength`, `Trim` da busca,
  `yyyy-MM-dd`, `[ValidateAntiForgeryToken]` no `POST Deliver`) e coluna "Retirado por" na listagem.
- **6.6a Testes unitários:** `DeliveryTransitionsTests.cs` (4 métodos, 6 execuções).
- **6.6b Testes manuais:** roteiro de 6 testes (nome vazio e só espaços, `Trim`, justificativa vazia, token removido, duas
  abas entrega×entrega e entrega×cancelamento), executado pelo responsável.
- **6.6c Acertos:** `AsNoTracking` no `GET Cancel`; `POST Cancel` com a mesma mensagem de exceção e o mesmo
  `SetDeliverySummary(id, ...)` do `POST Deliver`; `;` final no `site.js` (o comentário simplificado é proposital).
- **6.6d Fechamento:** este checkpoint e a atualização de `PROGRESS.md`, `HANDOFF.md` e `DECISIONS.md`.

## 3. Arquivos criados e alterados

Novos: `Models/Deliveries/DeliveryViewModel.cs`, `Models/Deliveries/CancelViewModel.cs`, `Views/Deliveries/Deliver.cshtml`,
`Views/Deliveries/Cancel.cshtml`, `Migrations/20261115131647_AddDeliveryAndCancellationFields.cs` e `.Designer.cs`,
`CondoPackages.Tests/Deliveries/DeliveryTransitionsTests.cs`, `docs/checkpoints/STEP-06.md`.

Alterados: `Models/Deliveries/Delivery.cs`, `Models/Deliveries/DeliveryListItem.cs`, `Data/AppDbContext.cs`,
`Migrations/AppDbContextModelSnapshot.cs`, `Controllers/DeliveriesController.cs`, `Views/Deliveries/Index.cshtml`,
`Views/Deliveries/Create.cshtml`, `wwwroot/js/site.js`, `docs/DECISIONS.md`, `docs/PROGRESS.md`, `docs/HANDOFF.md`.
(Caminhos de código relativos a `CondoPackages.Web/`, exceto os testes.)

## 4. Decisões tomadas

D-025 (itens a a g) e seus adendos (6.3, 6.4/6.5a/6.5b, 6.5c/6.5d e o de fechamento de 22/11/2026). Em destaque: duplicação
`Deliver`/`Cancel` **mantida** e reavaliada na Etapa 7; chave de idempotência **adiada** (só para o `Create`, Etapa 9).
**D-026 e D-027 são propostas não aprovadas** e não foram implementadas.

## 5. Comandos fornecidos e o que foi confirmado

| Comando | Estado |
| --- | --- |
| `dotnet ef migrations add AddDeliveryAndCancellationFields` e `database update` | Aplicados (15/11); comprovados por `information_schema.columns` (colado). Saída do `database update` não colada |
| `dotnet ef migrations has-pending-model-changes` | Não informado |
| `dotnet build` | Verde, **saída colada** de 22/11 (dentro do `dotnet test`) |
| `dotnet test` | **Saída colada (22/11):** `total: 6, failed: 0, succeeded: 6` |
| `dotnet run` e uso no navegador | Por relato |

## 5.1 Testes e resultados

- **Automatizados (6.6a):** 6 execuções passaram (saída colada, 22/11/2026). Teste de mutação opcional **não informado**.
- **Manuais (6.3 a 6.6b):** por relato. Colados: log do console com `UPDATE ... WHERE id = @p4 AND xmin = @p5 RETURNING xmin`
  (confirma o token), `SELECT` do registro entregue (46) e dos cancelados (47 e 48). **Sem saída:** os testes do 6.6b
  (o responsável relatou "tudo certo" no banco).

## 6. Problemas conhecidos e pendências

- Sem log do `UPDATE` do cancelamento; sem teste do ramo `DbUpdateConcurrencyException` (D-025, item d).
- Testes manuais do 6.6b sem saídas coladas; `Trim` provado só por relato.
- Duplicação `Deliver`/`Cancel` mantida; reavaliar na Etapa 7.
- Acesso de um `Operator` só após a Etapa 8; testes do ViewModel (D-021) adiados.
- Como corrigir uma entrega registrada por engano (pendência de negócio, D-025).
- `ARCHITECTURE.md` e `README.md` desatualizados; `ROADMAP.md` atualizado em 23/11/2026.
- ~~Pacotes com versões exatas e diferentes (`Npgsql` `[10.0.3]`, `Design`/`Identity` `[10.0.15]`)~~: **superado em 23/11/2026**; o projeto está em .NET 11 e os pacotes em `11.0.0`, sem trava (revisão do D-002).

## 7. Critérios de conclusão e estado real

| Critério | Estado |
| --- | --- |
| Entrega com nome de quem retirou | Atendido (por relato; log do `UPDATE` e `SELECT` colados) |
| Cancelamento com justificativa | Atendido (por relato; `SELECT` colado) |
| Transições proibidas impedidas | Atendido: 6 execuções passando (saída colada) e 6.6b (por relato) |
| Conflito tratado de forma compreensível | Atendido por relato (`ConflictMessage`); ramo do `xmin` sem teste, por decisão |
| Testes para cenários válidos e inválidos | Atendido no que o D-025 (f) definiu; validação do ViewModel só manual |

**Estado: concluída (confirmada pelo responsável em 23/11/2026).**

## 8. Próxima etapa sugerida

**Etapa 7 — Auditoria**, começando pelo 7.1 (decisões) e sem implementar antes da aprovação.

## 9. Como continuar em uma conversa nova

Seguir `docs/HANDOFF.md`, seções 11 e 12 (lista de anexos, o que colar como bloco e a mensagem sugerida). Não repetir as
Etapas 1 a 6.
