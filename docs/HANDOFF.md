# Roadmap

Legenda de estado: `Pendente` · `Em andamento` · `Concluída` · `Proposta`.

Uma etapa só vira `Concluída` depois que o responsável confirmar que os critérios foram atendidos.

*Última atualização: 19/12/2026 (Etapas 1 a 14 e 8B concluídas; Etapa 15 em andamento).*

Pilha: **.NET 11 (STS) e EF Core 11** (D-002 revisado em 23/11/2026). O estado fino, as pendências e as decisões estão no `HANDOFF.md`.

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
| 11 | Reorganização de pastas | **Concluída** (13/12/2026, por relato) | Mesmo comportamento, respeitando as nove travas do `HANDOFF.md` (D-032) |
| 12 | Polimento visual | **Concluída** (13/12/2026, por relato) | Telas consistentes no celular e no computador |
| 13 | Serviços com interface (D-034) | **Concluída** (15/12/2026, por relato) | Mesmo comportamento, sem orquestração de negócio nos controllers |
| 14 | Ajustes em Encomendas: detalhes e assinatura de retirada (D-035) | **Concluída** (16/12/2026, por relato; D-035 revisto) | 14.A: tela de detalhes somente leitura; 14.B: foto da assinatura obrigatória na entrega, com armazenamento conforme o D-035; `Operator` e `Admin` veem a imagem (revisão de 16/12/2026) |
| 15 | Módulo de chaves das áreas comuns (D-037) | **Em andamento** (escopo aprovado em 18/12/2026; 15.1 a 15.3 feitos, por relato; 15.4.1 a 15.4.4 confirmadas em 19/12/2026; 15.4.5 pendente de relato) | 15.1 modelo e migração; 15.2 serviço, auditoria e testes de transição; 15.3 controller e telas; 15.4 relatório `.xlsx` (só `Admin`): 15.4.1 auditoria e tipos; 15.4.2 planilha `KeyLoanReportWorkbook`; 15.4.3 exportação e consulta no serviço; 15.4.4 controller, tela e link; 15.4.5 testes de `KeyLoanReportPeriod`. Uma chave ativa por área garantida pelo banco; auditoria na mesma transação |

Os checkpoints das Etapas 1 a 14 estão em `docs/checkpoints/STEP-01.md` a `STEP-14.md`; o da 8B, em `STEP-08B.md`. As tabelas de passos das Etapas 8 a 14 estão em `docs/archive/ROADMAP-ate-17-12-2026.md`. As Etapas 5 a 8 foram confirmadas em grande parte por relato. A ressalva da 7 é que a falha da auditoria sem gravação parcial só foi provada no `Create`, por relato, e não tem teste automatizado. A ressalva da 8 é que a recusa de desativar ou rebaixar o último administrador funcional não foi exercitada na prática (a regra pura tem teste; a contagem do serviço, não).

## Propostas (a Etapa 15 foi aprovada em 18/12/2026; as demais, não)

- **Módulo de chaves das áreas comuns** (Etapa 15): **aprovada em 18/12/2026 (D-037) e em andamento**. O relatório próprio segue o padrão da 8B (`ReportsController`, `ExportReportAsync`, classe pura com o ClosedXML), **sem generalizar antes da hora**.
  - **15.4.1 — Auditoria e tipos do relatório:** itens 1 a 8 aprovados em 19/12/2026. Implementação confirmada por relato na mesma data, com build OK, sem saída anexada.
  - **15.4.2 — Planilha (`KeyLoanReportWorkbook`):** arquivo fornecido e implementação confirmada por relato em 19/12/2026, com build e commit.
  - **15.4.3 — Exportação e consulta:** `ExportReportAsync` no `KeyLoanService`, confirmada por relato em 19/12/2026, com build.
  - **15.4.4 — Controller, tela e link:** implementação confirmada por relato em 19/12/2026 ("deu bom"). O detalhamento do roteiro de 8 itens não foi informado.
  - **15.4.5 — Testes de `KeyLoanReportPeriod`:** quatro casos previstos; arquivo fornecido, aguardando confirmação de implementação.
  - **Escopo de testes:** não será incluído teste de fórmula `=1+1`, pois não há texto livre no relatório. O teste de orquestração também foi dispensado, com risco assumido conforme a abordagem da Etapa 8B.
  - **Ordem de implementação:** planilha antes do serviço, pois o serviço depende dela.
- **Otimização das imagens de assinatura com Magick.NET** (D-036; `ImageMagick.md`): proposta do responsável, não aprovada. Processar no servidor (redimensionar, remover metadados e converter, de preferência para WebP) antes de gravar. Antes de dados reais, o espaço das imagens (~3,5 MB por foto) precisa de solução: esta, a retenção ou mais espaço.
- **Ordem combinada em 16/12/2026:** relatório `.xlsx` (**feito em 17/12/2026**) → módulo de chaves (Etapa 15, com relatório) → otimização das imagens (D-036).

As propostas já cumpridas (reorganização de pastas, assinatura de quem retira, relatório `.xlsx`) estão no histórico em `docs/archive/ROADMAP-ate-17-12-2026.md`.

## Fora do escopo do MVP

Portal de moradores, notificações, app móvel, PWA e offline, visitantes e veículos, ocorrências gerais, reservas de áreas comuns (a reserva por horário segue fora; o empréstimo da chave física foi aprovado, D-037), QR Code, fotos (exceto a foto da assinatura de quem retira, D-035) e documentos, integrações com transportadoras, API REST separada, SPA, microsserviços, filas, cache, CQRS e MediatR, event sourcing.

Qualquer mudança de escopo exige aprovação explícita e registro no `HANDOFF.md` (Decisões vigentes).
