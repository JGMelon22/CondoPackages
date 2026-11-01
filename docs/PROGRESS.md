# Progresso

Este arquivo registra o progresso **real**. Itens só aparecem em "Confirmado" depois que o responsável executou os comandos e compartilhou os resultados.

_Última atualização: 01/11/2026_

## Etapas concluídas e confirmadas

Nenhuma.

## Etapa atual

**Etapa 1 — Fundação do projeto** — _aguardando validação._

## Situação dos itens da Etapa 1

| Item | Fornecido (sugerido/código) | Confirmado pelo responsável |
| --- | --- | --- |
| Verificação de pré-requisitos (.NET 10 SDK, Git) | Sim | **Não** |
| Comandos de criação da solução MVC + testes NUnit | Sim | **Não** |
| Execução local da aplicação | Instruções fornecidas | **Não** |
| Execução de `dotnet test` | Instruções fornecidas | **Não** |
| Documentação inicial (7 arquivos) | Sim | **Não** (precisa ser salva no repositório) |

## Arquivos criados ou alterados (fornecidos como conteúdo)

- `README.md` (novo)
- `docs/ROADMAP.md` (novo)
- `docs/PROGRESS.md` (novo)
- `docs/ARCHITECTURE.md` (novo)
- `docs/DECISIONS.md` (novo)
- `docs/HANDOFF.md` (novo)
- `docs/checkpoints/STEP-01.md` (novo)

Arquivos que serão gerados pelos comandos do `dotnet` (ainda não vistos por mim): `CondoPackages.slnx`, `.gitignore`, `src/CondoPackages.Web/**`, `tests/CondoPackages.Tests/**`.

## Comandos executados e resultados compartilhados

Nenhum até o momento.

## Testes executados e resultados informados

Nenhum até o momento.

## Problemas pendentes

- Confirmar o que o template `dotnet new nunit` do SDK instalado gera (versão do NUnit, arquivos criados).
- Confirmar que o Bootstrap está presente em `src/CondoPackages.Web/wwwroot/lib/bootstrap`.

## Próxima ação

Executar os comandos da Etapa 1, salvar os documentos nos caminhos indicados e compartilhar as saídas de `dotnet --list-sdks`, `dotnet build`, `dotnet test` e `dotnet run`.
