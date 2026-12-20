# STEP-13 — Serviços com interface (D-034)

_Concluída em 15/12/2026, **por relato** (roteiro manual final; sem saídas de comandos coladas na conversa)._
Ramo `refactor/step-13-services`.

## 1. Objetivo

Tirar a orquestração das encomendas dos controllers e dar interface aos serviços, **sem mudar o comportamento**, e remover os
seis overrides de `ToString`. Escopo aprovado em 15/12/2026 ("Aprovo" aos itens 1 a 7 do D-034).

## 2. O que foi feito

| Passo | Entrega |
| --- | --- |
| 13.1 | Escopo detalhado e aprovado (`DECISIONS.md`, D-034) |
| 13.2 | `IUserAdministrationService`; controllers e `Program.cs` passam a usar a interface |
| 13.3 | `IDeliveryService` e `DeliveryService` com `CreateAsync` |
| 13.4 | `GetSummaryAsync`, `DeliverAsync` e `CancelAsync`; unions `DeliverOutcome` e `CancelOutcome`; `DeliverySummary` |
| 13.5 | `ListAsync`, `CountPendingAsync` e `ListRecentPendingAsync`; `HasInvalidPeriod()` no filtro; `DeliveriesController` e `HomeController` sem `AppDbContext` |
| 13.6 | Fim dos overrides de `ToString`; `LoginViewModel` e `ChangePasswordViewModel` viraram `class` |
| 13.7 | Roteiro final e documentos |

## 3. Decisões e desvios

- **Fora do plano:** o `Program.cs` não registrava `RequirePasswordChangeFilter` nem `AutoValidateAntiforgeryToken`, embora o
  `ARCHITECTURE.md` e o D-030 os dessem como existentes. Corrigido no ramo `fix/global-filters` (causa e data da remoção
  desconhecidas). Mantido o `AutoValidateAntiforgeryToken` como rede de segurança.
- **`ToString`:** o MVC registra os argumentos de action com `Convert.ToString` no nível `Trace`; por isso os dois modelos de
  entrada com senha viraram `class` (opção 1, escolhida pelo responsável). Os quatro `record` com `TemporaryPassword` seguem sem
  override e com comentário: **o `ToString` deles imprime a senha**.
- **`ListAsync` ajusta o próprio filtro** (busca aparada, página no intervalo), como o `Index` já fazia. Contrato na interface.
- **`DeliveryConflict`** cobre a recusa por estado e o `xmin`, com a mesma mensagem (D-025).
- **Fora do escopo aprovado:** `UsersController` e `AuditController` ainda consultam o `AppDbContext` (só leituras).
- Sem testes novos; integração segue declinada (D-028), com o gatilho "mexer de novo no fluxo" considerado.

## 4. Verificação (por relato, 15/12/2026)

Passos 13.3 a 13.5: build, testes e roteiros próprios (cadastro com auditoria, entrega, cancelamento, duas abas, id inexistente,
filtros, período invertido, página fora do intervalo). Roteiro final: `dotnet build`, `dotnet test` (31), `has-pending-model-changes`
sem mudança, `grep` de `AppDbContext` e de `ToString`, `curl` sem token no login (400), acesso por papel, troca forçada da senha
temporária, operações de usuários, encomendas e auditoria.

**Não verificado por teste:** o ramo do `xmin` (`DbUpdateConcurrencyException`) e a atomicidade da auditoria (só leitura do diff).

## 5. Pendências e riscos

1. PR mergeado na `dev` em 15/12/2026; merge na `main` e deploy não informados.
2. O `fix/global-filters` já está na `dev`; depois do deploy, conferir a troca forçada em produção (saber se a `main` atual tinha os filtros é opcional).
3. Os quatro `record` com senha temporária imprimem a senha no `ToString`: nunca logar nem interpolar.
4. Antes de dados reais: `checkpoints/STEP-10.md`, seção 5.

## 6. Lições

- Erro de registro no DI só aparece ao abrir a tela; build e testes não o pegam.
- Documento que afirma proteção global exige conferir o `Program.cs`.
- Valores padrão de parâmetros opcionais ficam na interface.
- Um `record` imprime todas as propriedades no `ToString`; modelo de entrada com senha é `class`.

## Atualização posterior (20/12/2026)

O refactor integrado à `dev` pelo PR #9 levou também as consultas de usuários para `UserAdministrationService` e a listagem
da auditoria para `AuditQueryService`. `UsersController` e `AuditController` passaram a consumir as interfaces e deixaram
de acessar diretamente o `AppDbContext`. Isso foi feito depois da Etapa 13; portanto, a observação de que essas consultas
estavam fora do escopo aprovado descreve corretamente o estado da etapa em 15/12/2026.
