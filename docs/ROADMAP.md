# Roadmap

Legenda de estado: `Pendente` · `Em andamento` · `Concluída` · `Proposta`.
Uma etapa só vira `Concluída` depois que o responsável confirmar que os critérios foram atendidos.

_Última atualização: 08/12/2026 (Etapa 8 em andamento: 8.1 a 8.7b; próximo 8.7c)._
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
| 8 | Gerenciamento de usuários | **Em andamento** (8.1 a 8.7b) | Administração funciona e é protegida por autorização no servidor |
| 8B | Relatório mensal de entregas (`.xlsx`) | **Proposta**, não aprovada (D-027) | O `Admin` baixa o `.xlsx` de um mês, sem `Description`, sem fórmula injetada |
| 9 | Revisão de segurança e testes | Pendente | Riscos e limitações identificados; testes relevantes executados |
| 10 | Preparação e implantação (Render) | Pendente | Procedimento documentado; custos, limites, riscos e recuperação compreendidos |

Os checkpoints das Etapas 1 a 7 estão em `docs/checkpoints/STEP-01.md` a `STEP-07.md`. As Etapas 5, 6 e 7 foram
confirmadas em grande parte por relato; a ressalva da 7 é que a falha da auditoria sem gravação parcial só foi provada no
`Create`, por relato, e não tem teste automatizado.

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
| 8.7b | Troca forçada da senha temporária (filtro global) | Aplicado (por relato, 08/12/2026) |
| 8.7c | Redefinição de senha pelo `Admin` | **Próximo** |
| 8.7d | Roteiro manual de ponta a ponta e documentos | Pendente |
| 8.8 | Testes, `STEP-08.md` e `ARCHITECTURE.md` atualizado | Pendente |

**Aviso:** nenhuma conta real antes de o 8.7 estar validado de ponta a ponta (a troca forçada só passa a valer nele).

## Propostas futuras (nenhuma aprovada)

- **Etapa 8B — relatório mensal em `.xlsx`** (D-027): posição sugerida depois da 8 e antes da 9. Em aberto: o critério do
  mês (recebidas, entregues ou com movimento), quem exporta, colunas e se incluem o funcionário.
- **Módulo de chaves das áreas comuns** (08/12/2026): fora do escopo atual; exige aprovação explícita de mudança de
  escopo. Só depois do deploy do MVP; o responsável passa as regras quando chegar a hora.

## Fora do escopo do MVP

Portal de moradores, notificações, app móvel, PWA e offline, visitantes e veículos, ocorrências gerais, reservas de áreas
comuns, QR Code, fotos e documentos, integrações com transportadoras, API REST separada, SPA, microsserviços, filas,
cache, CQRS e MediatR, event sourcing. Qualquer mudança de escopo exige aprovação explícita e registro no `DECISIONS.md`.
