# Progresso

Este arquivo registra o progresso **real**. Os itens "confirmados" foram **relatados pelo responsável** (sem a saída completa dos comandos colada na conversa, salvo quando indicado).

_Última atualização: 02/11/2026_

## Etapas concluídas e confirmadas

- **Etapa 1 — Fundação do projeto** (confirmada em 01/11/2026).

## Etapa atual

**Etapa 2 — PostgreSQL e EF Core: em andamento.** Passos 2.1 a 2.5 feitos. **Falta o Passo 2.6** (validar o acesso ao banco pela aplicação em execução). A etapa só passa a `Concluída` após essa validação e a confirmação do responsável.

## Situação dos itens da Etapa 2

| Item | Fornecido | Confirmado pelo responsável / evidência |
| --- | --- | --- |
| 2.1 PostgreSQL local em Docker; banco `condopackages_dev` criado | Sim | Sim (relato; porta padrão `5432` no `localhost`; usuário `postgres`) |
| 2.2 Pacote `Npgsql.EntityFrameworkCore.PostgreSQL` | Sim | Sim — log de build mostra Npgsql 10.0.3 e EF Core 10.0.4; **0 erros, 0 avisos** nos dois projetos |
| 2.2 Pacote `Microsoft.EntityFrameworkCore.Design` | Sim | Inferido (a migração foi criada, o que o exige); versão não registrada |
| 2.2 Ferramenta `dotnet-ef` | Sim (como ferramenta local com manifest) | Instalada **globalmente**, `dotnet ef --version` = 10.0.14. O responsável **optou por não usar o manifest** (D-013) |
| 2.3 User Secrets com a chave `ConnectionStrings:Default` | Sim | Sim (relato); a criação da migração confirma indiretamente que a configuração é lida |
| 2.4 Entidade `Package`, enum `PackageStatus`, `AppDbContext` (configuração no `OnModelCreating`), registro no `Program.cs` | Sim | Sim (relato); commit feito (relato) |
| 2.4 Pacote `EFCore.NamingConventions` (snake_case) | Sim | Adicionado (relato); **versão instalada não registrada** — conferir no `.csproj` |
| 2.5 Migração `InitialCreate` criada e revisada | Sim | Sim — conteúdo colado e revisado: tabela `packages`, colunas snake_case, `pk_packages` |
| 2.5 `dotnet ef database update` aplicado | Instrução fornecida | Sim — tabela vista no DBeaver; saída do comando **não** colada |
| 2.6 Aplicação executando e consultando o banco | Instrução fornecida | **Não executado** |
| Commit da migração | Sugestão: `feat: adiciona migração InitialCreate com a tabela packages` | Não informado |
| Commit da documentação (Etapas 1 e 2) | Sugestão no final deste arquivo | Não informado |

## Arquivos criados ou alterados na Etapa 2

- Novos: `Models/Package.cs`, `Data/AppDbContext.cs`, `Migrations/*_InitialCreate.cs`, `Migrations/*_InitialCreate.Designer.cs`, `Migrations/AppDbContextModelSnapshot.cs`, `docs/checkpoints/STEP-02.md` (caminhos relativos ao projeto Web).
- Alterados: `Program.cs` (registro do `DbContext` com `UseNpgsql` e `UseSnakeCaseNamingConvention`), `CondoPackages.Web.csproj` (pacotes e `UserSecretsId`), `README.md`, `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/ARCHITECTURE.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md`.
- **Não** versionado, por desenho: o `secrets.json` do User Secrets (fora do repositório).

## Comandos executados e resultados compartilhados

- `dotnet add package` (Npgsql, EF Core Design, NamingConventions) — relatado como OK; log de build compartilhado após os dois primeiros.
- `dotnet ef --version` — 10.0.14 (informado).
- `dotnet ef migrations add InitialCreate` — OK (conteúdo da migração compartilhado).
- `dotnet ef database update` — OK (relato; verificado no DBeaver).
- `dotnet build` — relatado como OK após as mudanças do Passo 2.4.
- Saídas completas de `dotnet ef database update`, `\dt` e `\d packages` **não** foram coladas.

## Testes executados e resultados informados

- Nenhum teste novo na Etapa 2. O teste de exemplo do template NUnit segue como o único (não reexecutado nesta etapa).
- O log de build mostra o projeto de testes compilando sem erros; `dotnet test` **não** foi reexecutado e informado.

## Problemas pendentes

- **Passo 2.6 não executado:** a aplicação ainda não consultou o banco. Primeira tarefa da próxima conversa.
- **Divergência de estrutura de pastas (não resolvida):** a documentação (D-003, `ARCHITECTURE.md`, `README.md`, `HANDOFF.md`) diz `src/CondoPackages.Web` e `tests/CondoPackages.Tests`, mas o log de build mostra os projetos em `CondoPackages.Web/` e `CondoPackages.Tests/` **na raiz** do repositório local, e o repositório aparece como `CondoPackages` (a documentação usa `condo-packages`). Verificar com `ls` na raiz e então corrigir a documentação **ou** mover os projetos.
- **`PROMPT.md` nunca foi enviado** nesta conversa: o modelo de dados do `Package` (campos e tamanhos) foi proposto sem compará-lo com o prompt. A pergunta sobre classes de configuração em `Data/Infra` também depende dele.
- **Versão do `EFCore.NamingConventions` e do `Microsoft.EntityFrameworkCore.Design`** não registradas.
- **Versão do PostgreSQL** da imagem Docker não informada.
- **Senha de desenvolvimento:** é reaproveitada de um projeto antigo e foi compartilhada em uma conversa. Não reutilizar fora do ambiente local; criar uma senha nova para qualquer ambiente acessível pela rede (Etapa 10).
- Herdados da Etapa 1: arquivos soltos de NUnit no projeto de testes (atribuídos ao Rider, não investigados; verificação opcional: `git ls-files | grep -Ei "nunit.engine|testcentric|NUnit3.TestAdapter"`); push ao GitHub não confirmado.
- **Resolvido:** versão do NUnit — **5.0.0** (com NUnit.Analyzers 4.15.0 e Microsoft.NET.Test.Sdk 18.11.0, segundo o log de build).

## Próxima ação

1. Salvar os documentos atualizados e commitar (sugestão: `docs: atualiza documentação com o progresso da Etapa 2`).
2. Abrir uma conversa nova, seguindo `docs/HANDOFF.md`, seção 12, e executar o Passo 2.6.
