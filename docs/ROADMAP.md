# Roadmap

Legenda de estado: `Pendente` · `Em andamento` · `Concluída` · `Proposta`.
Uma etapa só vira `Concluída` depois que o responsável confirmar que os critérios foram atendidos.

_Última atualização: 17/12/2026 (Etapas 11 a 14 e 8B concluídas)._
Pilha: **.NET 11 (STS) e EF Core 11** (D-002 revisado em 23/11/2026). O estado fino de cada passo está no `PROGRESS.md`.

## Visão geral

| # | Etapa | Estado | Critério de conclusão |
| --- | --- | --- | --- |
| 1 | Fundação do projeto | **Concluída** (01/11/2026) | A aplicação MVC executa localmente e a estrutura é compreendida |
| 2 | PostgreSQL e EF Core | **Concluída** (02/11/2026) | A aplicação acessa o banco local e as migrações funcionam |
| 3 | Identity e autorização | **Concluída** (04/11/2026) | Usuários autorizados entram; páginas protegidas ficam inacessíveis sem permissão |
| 4 | Cadastro de encomendas | **Concluída** (08/11/2026; testes adiados, D-021) | Um usuário autorizado registra uma encomenda válida |
| 5 | Listagem, pesquisa e filtros | **Concluída** (12/11/2026) | Listagem paginada no banco, com busca por apartamento e destinatário, filtros por status e período |
| 6 | Entrega e cancelamento | **Concluída** (23/11/2026) | Transições válidas, retirada identificada, justificativa no cancelamento, proteção contra duplo envio |
| 7 | Auditoria | **Concluída** (28/11/2026, com a ressalva do critério 2) | Eventos gravados na mesma transação; consulta só para `Admin` |
| 8 | Gerenciamento de usuários | **Concluída** (10/12/2026, com a ressalva do `LastFunctionalAdmin`) | Administração funciona e é protegida por autorização no servidor |
| 8B | Relatório mensal de entregas (`.xlsx`) | **Concluída** (17/12/2026, por relato, com ressalvas; D-027) | Quem for `Admin` baixa o `.xlsx` de um intervalo de até 366 dias (filtro de status), sem `Description`, sem fórmula injetada, com a exportação auditada e sem guardar o arquivo no servidor |
| 9 | Revisão de segurança e testes | **Concluída** (11/12/2026, D-030; itens sem relato no `STEP-09.md`) | Riscos e limitações identificados; testes relevantes executados |
| 10 | Preparação e implantação (Render) | **Concluída** como PoC (12/12/2026, riscos assumidos no `STEP-10.md`) | Procedimento documentado; custos, limites, riscos e recuperação compreendidos |
| 11 | Reorganização de pastas | **Concluída** (13/12/2026, por relato) | Mesmo comportamento, respeitando as nove travas do `DECISIONS.md` |
| 12 | Polimento visual | **Concluída** (13/12/2026, por relato) | Telas consistentes no celular e no computador |
| 13 | Serviços com interface (D-034) | **Concluída** (15/12/2026, por relato) | Mesmo comportamento, sem orquestração de negócio nos controllers |
| 14 | Ajustes em Encomendas: detalhes e assinatura de retirada (D-035) | **Concluída** (16/12/2026, por relato; D-035 revisto) | 14.A: tela de detalhes somente leitura; 14.B: foto da assinatura obrigatória na entrega, com armazenamento conforme o D-035; `Operator` e `Admin` veem a imagem (revisão de 16/12/2026) |
| 15 | Módulo de chaves das áreas comuns | **Proposta** (mudança de escopo) | Regras informadas (`regra_chaves.md`, v0) e escopo aprovado antes |

Os checkpoints das Etapas 1 a 14 estão em `docs/checkpoints/STEP-01.md` a `STEP-14.md`; o da 8B, em `STEP-08B.md`. As Etapas 5 a 8 foram
confirmadas em grande parte por relato. A ressalva da 7 é que a falha da auditoria sem gravação parcial só foi provada no
`Create`, por relato, e não tem teste automatizado. A ressalva da 8 é que a recusa de desativar ou rebaixar o último
administrador funcional não foi exercitada na prática (a regra pura tem teste; a contagem do serviço, não).

## Etapa 8 — passos (D-029)

Decisões fixadas em 29/11/2026: o `Admin` cria `Operator` e `Admin` (um papel por usuário, lista fechada); senha
temporária gerada, mostrada uma vez, com troca obrigatória (`MustChangePassword`); desativação pelo bloqueio nativo, com
derrubada da sessão; "administrador funcional" é o `Admin` não desativado; ninguém desativa nem rebaixa a própria conta;
auditoria na mesma transação; `UserAdministrationService` concreto, sem interface.

| Passo | O quê | Estado |
| --- | --- | --- |
| 8.1 a 8.3 | Decisões, ajustes prévios, `MustChangePassword`, migração e ações de auditoria | Concluídos |
| 8.4a a 8.4d | Criar usuário, lista de usuários, teste manual com `Operator` | Concluídos |
| 8.5a a 8.5d | Desativar e reativar, regra do último `Admin`, cookie revalidado a cada 1 minuto | Concluídos |
| 8.6a a 8.6c | Trocar papel | Concluídos |
| 8.7a | Alterar a própria senha | Concluído (por relato, 08/12/2026) |
| 8.7b | Troca forçada da senha temporária (filtro global) | Concluído (por relato, 08/12/2026; código conferido em 10/12) |
| 8.7c | Redefinição de senha pelo `Admin` | Concluído (por relato, 09/12/2026; evento conferido por SQL) |
| 8.7d | Roteiro manual de ponta a ponta e documentos | Concluído (por relato, 09/12/2026) |
| 8.8 | Testes, `STEP-08.md` e `ARCHITECTURE.md` atualizado | Concluído (10/12/2026): nenhum teste novo; documentos atualizados |

**Contas reais:** a condição "nenhuma conta real antes do 8.7 validado" foi cumprida em 09/12/2026 (por relato); criar
contas reais é decisão do responsável. Ressalva: o administrador do bootstrap não é obrigado a trocar a senha
(procedimento na Etapa 10).

## Etapa 8B — passos (D-027)

Decisões 1 a 6 aprovadas em 17/12/2026 ("Aprovo"). Etapa fechada no mesmo dia, **por relato e com ressalvas**: o que não foi exercitado
está como "sem relato" no `PROGRESS.md` e no `checkpoints/STEP-08B.md`. Ramo `feat/deliveries-relatory-xlsx` (PR, merge e deploy não informados).

| Passo | O quê | Estado |
| --- | --- | --- |
| 8B.1 | Decisões (D-027, itens 1 a 6) | Concluído (aprovado em 17/12/2026) |
| 8B.2 | Auditoria da exportação: `AuditAction` nova, tipo de entidade novo e exibição na tela de auditoria | Concluído (por relato indireto: o download só sai depois de gravar o evento) |
| 8B.3 | `DeliveryReportRow`, `DeliveryReportPeriod` e a consulta do relatório (depois privada) | Concluído (por relato indireto: compila e a consulta rodou no 8B.5) |
| 8B.4 | ClosedXML 0.105.1 e a classe pura `DeliveryReportWorkbook` | Concluído (por relato indireto); teste opcional do `=1+1` sem relato |
| 8B.5 | `ReportsController` (`Admin`), `ExportReportAsync`, tela de filtros, POST do download e link no menu | Concluído (por relato: o relatório foi gerado) |
| 8B.6 | Documentos; roteiro completo, licenças das dependências transitivas e teste no contêiner | Documentos fornecidos; o restante **sem relato** |

Ressalvas da 8B: o roteiro manual completo (arquivo aberto no Excel, `=1+1`, períodos inválidos, acesso negado ao `Operator`, evento na tela de
Auditoria), o `dotnet test` com a contagem, a conferência das licenças e vulnerabilidades transitivas (`dotnet list package`) e o teste no contêiner sem
fontes ficaram **sem relato**. Os testes da fábrica de auditoria e do rótulo foram descartados a pedido do responsável (risco assumido).


## Etapa 9 — passos (D-030)

Decisões fixadas em 11/12/2026 ("Aprovo 1 a 11"). O estado fino está no `PROGRESS.md`.

| Passo | O quê | Estado |
| --- | --- | --- |
| 9.1 | Decisões (D-030, itens 1 a 11) | Concluído (aprovado em 11/12/2026) |
| 9.2 | Página de auditoria: usuário (`select`) e alvo (linha 123 da view) | Concluído (por relato) |
| 9.3 | Política de fallback e `AutoValidateAntiforgeryToken` global | Concluído (3 `curl` com print; fluxo por relato) |
| 9.4 | Teste de autorização por reflexão (`AuthorizationRulesTests`) | Fornecido; **sem relato** do `dotnet test` e da prova de mutação |
| 9.5 | CSS (só o Flatly), remoção da `Privacy`, `GET Deactivate` | Concluído (por relato) |
| 9.6 | Cabeçalhos de segurança e roteiro manual (`LastFunctionalAdmin` incluído) | Concluído (por relato, sem detalhe por passo) |
| 9.7 | Documentos e `STEP-09.md` | Concluído (confirmado em 11/12/2026) |

A ressalva do `LastFunctionalAdmin` (Etapa 8) foi exercitada no roteiro do 9.6, por relato.

## Etapa 12 — passos (D-033)

| Passo | O quê | Estado |
| --- | --- | --- |
| 12.1 | Proposta de navbar e tela inicial | Concluído (aprovado em 13/12/2026) |
| 12.2 | Layout, navbar e CSS base | Concluído (por relato, 13/12/2026) |
| 12.3 | Tela inicial (balcão) e retorno a ela após a entrega | Concluído (por relato, 13/12/2026) |
| 12.4 | Listagem em cartões, com o motivo do cancelamento | Concluído (por relato, 13/12/2026) |
| 12.5 | Telas de entrega, cancelamento e cadastro | Concluído (por relato, 13/12/2026) |

## Etapa 13 — passos (D-034)

Escopo aprovado em 15/12/2026 ("Aprovo" aos itens 1 a 7 do D-034). Ramo `refactor/step-13-services`.

| Passo | O quê | Estado |
| --- | --- | --- |
| 13.1 | Escopo detalhado e aprovado (D-034, itens 1 a 7) | Concluído |
| 13.2 | `IUserAdministrationService` | Concluído (por relato, 15/12/2026) |
| 13.3 | `IDeliveryService` e `DeliveryService` com o cadastro | Concluído (por relato) |
| 13.4 | Entrega e cancelamento (`DeliverOutcome` e `CancelOutcome`) | Concluído (por relato) |
| 13.5 | Listagem e balcão no serviço; `HomeController` e `DeliveriesController` sem `AppDbContext` | Concluído (por relato) |
| 13.6 | Fim dos overrides de `ToString` (modelos de entrada com senha viram `class`) | Concluído (commit feito; verificado no roteiro final) |
| 13.7 | Roteiro manual final e documentos | Concluído (por relato, 15/12/2026) |

Fora do plano: a correção dos filtros globais que faltavam no `Program.cs` (ramo `fix/global-filters`, já integrado ao ramo da
etapa; ver `checkpoints/STEP-13.md`). Ressalva do critério: `UsersController` e `AuditController` ainda consultam o
`AppDbContext` (só leituras), fora do escopo aprovado.

## Etapa 14 — passos (D-035)

Escopo aprovado em 15/12/2026 ("Aprovo todas as decisões"). Mudança de escopo: a foto da assinatura de quem retira.
Retenção das imagens pendente de confirmação com o responsável pelo condomínio.

| Passo | O quê | Estado |
| --- | --- | --- |
| 14.1 | Decisões (D-035) | Concluído (aprovado em 15/12/2026) |
| 14.A.1 | `GetDetailsAsync` e `DeliveryDetails` | Concluído (por relato, 16/12/2026) |
| 14.A.2 | Ação `Details` e a tela somente leitura | Concluído (por relato, 16/12/2026) |
| 14.A.3 | Link "Detalhes" na listagem (tabela e cartões) | Concluído (por relato, 16/12/2026) |
| 14.B.1 | Migração da tabela `delivery_signatures` (script revisado antes de aplicar) | Concluído (por relato, 16/12/2026) |
| 14.B.2 | Validador da imagem (lógica pura) e testes unitários | Concluído (por relato, 16/12/2026) |
| 14.B.3 | `DeliverAsync` com `Stream` | Concluído (por relato, 16/12/2026) |
| 14.B.4 | Controller (`IFormFile`) e tela de entrega (multipart, campo obrigatório) | Concluído (por relato, 16/12/2026) |
| 14.B.5 | Exibição nos detalhes (`Operator` e `Admin` veem a imagem, revisão de 16/12/2026) | Concluído (por relato, 16/12/2026) |
| 14.B.6 | Roteiro manual e documentos | Concluído (por relato, 16/12/2026) |

Revisões do D-035 na implementação (16/12/2026): o `Operator` também vê a imagem; entrega e assinatura em dois `SaveChanges` na mesma transação; limite de 5 MiB mantido. Detalhes no `DECISIONS.md` e no `checkpoints/STEP-14.md`.

## Propostas (nenhuma aprovada; a 8B foi aprovada e concluída em 17/12/2026)

- **Ordem sugerida em 12/12/2026:** Etapas 11, 12 e 13 da tabela, um tipo de mudança por etapa (cumprida).

- **Etapa 8B — relatório mensal em `.xlsx`** (D-027) — **aprovada e concluída em 17/12/2026 (ver a seção da Etapa 8B acima); o texto abaixo é o histórico da proposta.** Posição sugerida depois da 8 e antes da 9. Em aberto: o critério do
  mês (recebidas, entregues ou com movimento), quem exporta, colunas e se incluem o funcionário. **Revisto em 16/12/2026 (ideia do responsável):** tela nova com filtro de status e intervalo de até 1 ano, arquivo gerado na hora e sem guardar; recomendada a ClosedXML (licença a confirmar); ver `PROGRESS.md`, Próxima ação, item 6. Será tratado **num chat novo**, logo depois da Etapa 14.
- **Módulo de chaves das áreas comuns** (08/12/2026; agora a Etapa 15): fora do escopo atual; exige aprovação explícita de mudança de
  escopo. Só depois do deploy do MVP; o responsável passa as regras quando chegar a hora. Terá também um relatório (16/12/2026).
- **Reorganização de pastas** (10/12/2026; **feita na Etapa 11**): refactor sem mudança de comportamento **depois do MVP**, com as nove travas
  do `DECISIONS.md`; inclui mover os 10 tipos de resultado de `Models/Users` para `Services/Users`.

- **Assinatura de quem retira** (13/12/2026): **aprovada em 15/12/2026 como a Etapa 14.B** (D-035), na forma de foto da assinatura anexada na entrega (não mesa digitalizadora nem desenho na tela). A retenção segue pendente de confirmação com o responsável. **Concluída em 16/12/2026** (Etapa 14).

- **Otimização das imagens de assinatura com Magick.NET** (16/12/2026; D-036): proposta do responsável, não aprovada. Processar no servidor (redimensionar, remover metadados e converter, de preferência para WebP) antes de gravar. Especificação e notas em `ImageMagick.md`. Antes de dados reais, o espaço das imagens (~3,5 MB por foto) precisa de solução: esta, a retenção ou mais espaço.
- **Ordem combinada em 16/12/2026:** relatório `.xlsx` (**feito em 17/12/2026**) → módulo de chaves (Etapa 15, com relatório) → otimização das imagens (D-036).

## Fora do escopo do MVP

Portal de moradores, notificações, app móvel, PWA e offline, visitantes e veículos, ocorrências gerais, reservas de áreas
comuns, QR Code, fotos (exceto a foto da assinatura de quem retira, D-035) e documentos, integrações com transportadoras, API REST separada, SPA, microsserviços, filas,
cache, CQRS e MediatR, event sourcing. Qualquer mudança de escopo exige aprovação explícita e registro no `DECISIONS.md`.
