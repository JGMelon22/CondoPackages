# Checkpoint — Etapa 1: Fundação do projeto

**Estado:** ⏳ Aguardando validação (nada foi confirmado como executado).
_Data: 01/11/2026_

## 1. Objetivo da etapa

Criar a base do projeto: aplicação ASP.NET Core 10 MVC (Controllers + Views) com Bootstrap padrão, projeto de testes NUnit, execução local e documentação inicial.

## 2. O que foi implementado ou proposto

Proposto/fornecido: sequência de comandos, estrutura de pastas e 7 documentos Markdown. **Nada foi implementado no código além do que os templates do `dotnet` geram.**

## 3. Arquivos criados e alterados

Fornecidos como conteúdo: `README.md`, `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/ARCHITECTURE.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md`, `docs/checkpoints/STEP-01.md`.

Gerados pelos comandos (a confirmar): `CondoPackages.slnx`, `.gitignore`, `src/CondoPackages.Web/`, `tests/CondoPackages.Tests/`.

## 4. Decisões tomadas

D-001 a D-006 em [`../DECISIONS.md`](../DECISIONS.md). Verificado em fonte oficial: .NET 10 é LTS com suporte até 14/11/2028.

## 5. Comandos fornecidos (execução ainda NÃO confirmada)

Na pasta onde ficará o repositório:

```bash
mkdir condo-packages
cd condo-packages
git init
dotnet new gitignore
dotnet new sln --name CondoPackages
dotnet new mvc --name CondoPackages.Web --output src/CondoPackages.Web --framework net10.0
dotnet new nunit --name CondoPackages.Tests --output tests/CondoPackages.Tests --framework net10.0
dotnet sln add src/CondoPackages.Web/CondoPackages.Web.csproj tests/CondoPackages.Tests/CondoPackages.Tests.csproj
dotnet add tests/CondoPackages.Tests/CondoPackages.Tests.csproj reference src/CondoPackages.Web/CondoPackages.Web.csproj
dotnet build
dotnet test
dotnet run --project src/CondoPackages.Web
```

## 6. Testes fornecidos e resultados confirmados

- Fornecido: teste de exemplo do template NUnit, executado por `dotnet test`.
- **Resultado confirmado pelo responsável:** nenhum até o momento.

## 7. Problemas conhecidos ou pendências

- Conferir o `.csproj` gerado pelo template NUnit (versão do NUnit e pacotes).
- Confirmar presença do Bootstrap em `wwwroot/lib/bootstrap`.

## 8. Critérios de conclusão e estado real

| Critério | Estado |
| --- | --- |
| Executo a aplicação localmente | Pendente |
| Entendo a estrutura criada | Pendente |
| `dotnet build` e `dotnet test` sem erros | Pendente |

## 9. Próxima etapa sugerida

Etapa 2 — PostgreSQL e EF Core (somente após a validação desta etapa).

## 10. Para continuar em uma conversa nova

Enviar o prompt do projeto, `docs/HANDOFF.md`, este checkpoint, `docs/PROGRESS.md`, `docs/ROADMAP.md` e as saídas dos comandos acima. Veja `docs/HANDOFF.md`, seção 12.
