# Progresso

Este arquivo registra o progresso **real**. Os itens "confirmados" foram **relatados pelo responsável** (sem a saída completa dos comandos colada na conversa, salvo quando indicado).

_Última atualização: 01/11/2026_

## Etapas concluídas e confirmadas

- **Etapa 1 — Fundação do projeto** (confirmada em 01/11/2026).

## Etapa atual

Nenhuma em andamento. **Próxima: Etapa 2 — PostgreSQL e EF Core** (ainda não iniciada).

## Situação dos itens da Etapa 1

| Item | Fornecido | Confirmado pelo responsável |
| --- | --- | --- |
| .NET 10 SDK e Git disponíveis | Sim | Sim (projeto criado e compilado; target .NET 10 informado) |
| Solução MVC (Controllers + Views) e projeto NUnit criados | Sim | Sim (árvore de pastas mostrada em imagem) |
| Estrutura `src/` + `tests/` + `docs/` | Sim | Sim (imagem da árvore do Rider) |
| `dotnet build` | Instrução fornecida | Sim ("build ok", relato) |
| `dotnet test` | Instrução fornecida | Sim (relato "passou"; contagem exata não informada) |
| Aplicação executada no navegador | Instrução fornecida | Sim (relato) |
| Bootstrap presente e funcionando | Instrução fornecida | Sim (relato "os bootstraps estão aparecendo") |
| Documentação inicial salva em `docs/` | Sim (7 arquivos) | Sim (relato) |
| Commit da Etapa 1 | Sugestão: `chore: scaffold MVC web app, NUnit project and initial docs` | Sim (relato "commit feito"; mensagem real não informada) |
| Push para o GitHub | Instruções fornecidas | Não informado |

## Arquivos criados ou alterados

- Gerados pelos templates `dotnet`/Rider: `CondoPackages.slnx`, `.gitignore`, `src/CondoPackages.Web/**`, `tests/CondoPackages.Tests/**`.
- Fornecidos como conteúdo e salvos pelo responsável: `README.md`, `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/ARCHITECTURE.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md`, `docs/checkpoints/STEP-01.md`.
- Atualizados no fechamento da etapa (em 01/11/2026): `README.md`, `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/ARCHITECTURE.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md`, `docs/checkpoints/STEP-01.md`. **Precisam ser salvos e commitados.**

## Comandos executados e resultados compartilhados

- `dotnet build` — relatado como OK.
- `dotnet test` — relatado como aprovado.
- Execução da aplicação — relatada como funcionando, com Bootstrap visível.
- Saídas completas **não** foram coladas na conversa.

## Testes executados e resultados informados

- Teste de exemplo do template NUnit: aprovado (relato). Não há testes de negócio ainda.

## Problemas pendentes (não bloqueiam a Etapa 2)

- Versão exata do NUnit no `.csproj` de testes: **não registrada**.
- O Rider exibiu arquivos soltos (`nunit.engine*.dll`, `NUnit3.TestAdapter.*`, `testcentric*.dll`) e uma pasta `net8.0` no projeto de testes. O responsável os atribui ao comportamento do Rider. **Não investigado** e **não verificado** se foram para o commit. Verificação opcional: `git ls-files | grep -Ei "nunit.engine|testcentric|NUnit3.TestAdapter"` (no PowerShell: `git ls-files | Select-String -Pattern "nunit.engine|testcentric|NUnit3.TestAdapter"`); se algo aparecer, tratar com `git rm --cached` e ajuste do `.gitignore`.
- Push ao GitHub: não confirmado.

## Próxima ação

1. Salvar os documentos atualizados e commitar (sugestão: `docs: close step 1 and update handoff`).
2. Abrir uma conversa nova para a Etapa 2, seguindo `docs/HANDOFF.md`, seção 12.
