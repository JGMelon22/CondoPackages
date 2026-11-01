# Checkpoint — Etapa 1: Fundação do projeto

**Estado:** ✅ Concluída — confirmada pelo responsável em 01/11/2026 (por relato; saídas completas dos comandos não foram coladas).

## 1. Objetivo da etapa

Criar a base do projeto: aplicação ASP.NET Core 10 MVC (Controllers + Views) com Bootstrap padrão, projeto de testes NUnit, execução local e documentação inicial.

## 2. O que foi implementado ou proposto

- Implementado (via templates `dotnet`/Rider): solução, projeto Web MVC e projeto de testes NUnit.
- Fornecido e salvo: 7 documentos Markdown.
- Nenhuma regra de negócio, banco ou autenticação (fora do escopo da etapa). A autenticação do template foi deixada como **None**.

## 3. Arquivos criados e alterados

- Gerados: `CondoPackages.slnx`, `.gitignore`, `src/CondoPackages.Web/**`, `tests/CondoPackages.Tests/**` (inclui `UnitTest1.cs`, teste de exemplo).
- Documentação: `README.md`, `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/ARCHITECTURE.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md`, `docs/checkpoints/STEP-01.md`.
- Arquivos de IDE (`.idea/`, pastas `config` do Rider) não fazem parte do projeto.

## 4. Decisões tomadas

D-001 a D-007 em [`../DECISIONS.md`](../DECISIONS.md). Fixadas: MVC monolítico; .NET 10 LTS (suporte oficial até 14/11/2028); nome `CondoPackages` com `src/` e `tests/`; código em inglês e UI/docs em pt-BR; solução `.slnx`; testes referenciam o Web; Rider como IDE.

## 5. Comandos fornecidos e estado

| Comando | Estado |
| --- | --- |
| `git init`, `dotnet new gitignore`, `dotnet new sln`, `dotnet new mvc`, `dotnet new nunit`, `dotnet sln add`, `dotnet add reference` | Projetos criados (o responsável informou ter usado o Rider; a estrutura final corresponde ao plano) |
| `dotnet build` | Confirmado OK (relato) |
| `dotnet test` | Confirmado aprovado (relato) |
| `dotnet run --project src/CondoPackages.Web` ou execução pelo Rider | Confirmado: página abriu com Bootstrap (relato) |
| `git add` / `git commit` | Commit feito (relato) |
| `git push` para o GitHub | Não informado |

## 6. Testes fornecidos e resultados confirmados

- Teste de exemplo do template NUnit: aprovado (relato). Contagem exata não informada.

## 7. Problemas conhecidos ou pendências

- Versão do NUnit não registrada.
- Arquivos soltos de NUnit no projeto de testes (atribuídos ao Rider) não investigados; não verificado se foram commitados (comando de verificação em `PROGRESS.md`).
- Push ao GitHub não confirmado.

## 8. Critérios de conclusão e estado real

| Critério | Estado |
| --- | --- |
| Executo a aplicação localmente | ✅ Confirmado (relato) |
| Entendo a estrutura criada | ✅ Confirmado (responsável seguiu a estrutura e a validou na imagem) |
| `dotnet build` e `dotnet test` sem erros | ✅ Confirmado (relato) |

## 9. Próxima etapa sugerida

**Etapa 2 — PostgreSQL e EF Core.** Pré-requisito novo: PostgreSQL instalado localmente (ou em contêiner), com um usuário e um banco de desenvolvimento. O assistente deve orientar a instalação e **não** pedir a senha real.

## 10. Para continuar em uma conversa nova

Enviar o prompt do projeto, `docs/HANDOFF.md`, este checkpoint, `docs/PROGRESS.md`, `docs/ROADMAP.md`, os dois `.csproj` e `Program.cs`. Ver `docs/HANDOFF.md`, seção 12.
