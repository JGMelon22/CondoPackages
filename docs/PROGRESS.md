# Progresso

Este arquivo registra o progresso **real**. Os itens "confirmados" foram **relatados pelo responsável** (sem a saída completa dos comandos colada na conversa), salvo quando indicado que a saída foi colada.

_Última atualização: 02/11/2026_

## Etapas concluídas e confirmadas

- **Etapa 1 — Fundação do projeto** (confirmada em 01/11/2026).
- **Etapa 2 — PostgreSQL e EF Core** (confirmada em 02/11/2026).

## Etapa atual

Nenhuma etapa em andamento. A próxima é a **Etapa 3 — Identity e autorização**, ainda **não iniciada**.

## Situação dos itens da Etapa 2

| Item | Fornecido | Confirmado pelo responsável / evidência |
| --- | --- | --- |
| 2.1 PostgreSQL local em Docker; banco `condopackages_dev` criado | Sim | Sim (relato; porta padrão `5432` no `localhost`; usuário `postgres`) |
| 2.2 Pacote `Npgsql.EntityFrameworkCore.PostgreSQL` | Sim | Sim — `.csproj` enviado: versão `[10.0.3]`; log de build: EF Core 10.0.4, 0 erros e 0 avisos |
| 2.2 Pacote `Microsoft.EntityFrameworkCore.Design` | Sim | Sim — `.csproj` enviado: versão `[10.0.3]` |
| 2.2 Ferramenta `dotnet-ef` | Sim (como ferramenta local com manifest) | Instalada **globalmente**, `dotnet ef --version` = 10.0.14; o responsável **optou por não usar o manifest** (D-013) |
| 2.3 User Secrets com a chave `ConnectionStrings:Default` | Sim | Sim (relato); `UserSecretsId` presente no `.csproj` |
| 2.4 Entidade `Package`, enum `PackageStatus`, `AppDbContext`, registro no `Program.cs` | Sim | Sim — conteúdo dos arquivos e do `Program.cs` enviado e conferido em 02/11/2026 |
| 2.4 Pacote `EFCore.NamingConventions` (snake_case) | Sim | Sim — `.csproj` enviado: versão `10.0.1` |
| 2.5 Migração `InitialCreate` criada e revisada | Sim | Sim — conteúdo colado e revisado: tabela `packages`, colunas snake_case, `pk_packages` |
| 2.5 `dotnet ef database update` aplicado | Instrução fornecida | Sim — tabela vista no DBeaver; saída do comando **não** colada |
| 2.6 Aplicação executando e consultando o banco | Instrução fornecida | Sim — **relato** do responsável em 02/11/2026 ("já está com acesso ao banco"); saída **não** colada |
| Remoção do bloco temporário do 2.6 | Instrução fornecida | **Relato** ("nada pendente"); saída do `git status --short` **não** colada |
| Modelo e migração sincronizados | Comando fornecido | Sim — **saída colada**: "No changes have been made to the model since the last migration" |
| Comparação do modelo com o `PROMPT.md` | Feita em 02/11/2026 | Sem contradição; campos adiados (ver D-015 e seção "Observações") |
| Divergência de estrutura de pastas | Esclarecida em 02/11/2026 | `ls` colado: projetos na raiz do disco; `.slnx` colado: `src/` e `tests/` são pastas de solução (lógicas). Responsável **confirmou** manter e documentar a distinção (D-003 revisado) |
| Commit da migração | Sugestão: `feat: adiciona migração InitialCreate com a tabela packages` | Não informado |
| Commit da documentação | Sugestão no final deste arquivo | Não informado |

## Observações da comparação com o PROMPT.md (02/11/2026)

- `Package` atual: `Id`, `Apartment` (20), `RecipientName` (200), `ReceivedAtUtc`, `Status` (gravado como texto, 20). É um subconjunto coerente do §6.1 do prompt. O prompt não define tamanhos.
- Campos adiados: `Carrier`, `TrackingCode`, `Description` (Etapa 4); `ReceivedByUserId` (depende do Identity, Etapas 3 e 4); `DeliveredAt`, `DeliveredByUserId`, `CollectedByName` e token de concorrência (Etapa 6). Índices: Etapa 5.
- O prompt **não** menciona `Data/Infra` nem classes de configuração: a configuração inline (D-010) é compatível. Reavaliar `IEntityTypeConfiguration<T>` na Etapa 7.

## Arquivos criados ou alterados na Etapa 2

Caminhos relativos à raiz do repositório.

- Novos: `CondoPackages.Web/Models/Packages/Package.cs`, `CondoPackages.Web/Models/Packages/PackageStatus.cs`, `CondoPackages.Web/Data/AppDbContext.cs`, `CondoPackages.Web/Migrations/*_InitialCreate.cs`, `*_InitialCreate.Designer.cs`, `AppDbContextModelSnapshot.cs`, `docs/checkpoints/STEP-02.md`.
- Alterados: `CondoPackages.Web/Program.cs` (registro do `DbContext` com `UseNpgsql` e `UseSnakeCaseNamingConvention`), `CondoPackages.Web/CondoPackages.Web.csproj` (pacotes e `UserSecretsId`), `README.md`, `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/ARCHITECTURE.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md`.
- **Não** versionado, por desenho: o `secrets.json` do User Secrets (fora do repositório).

## Comandos executados e resultados compartilhados

- `dotnet add package` (Npgsql, EF Core Design, NamingConventions) — OK (relato; log de build compartilhado após os dois primeiros).
- `dotnet ef --version` — 10.0.14 (informado).
- `dotnet ef migrations add InitialCreate` — OK (conteúdo da migração compartilhado).
- `dotnet ef database update` — OK (relato; verificado no DBeaver).
- `dotnet build` — OK (relato).
- Passo 2.6 (`dotnet run --project CondoPackages.Web` com bloco temporário) — OK (relato; saída não colada).
- `dotnet ef migrations has-pending-model-changes --project CondoPackages.Web` — **saída colada**: build com sucesso e nenhuma mudança pendente no modelo. Confirma também que esse comando funciona a partir da raiz com `--project`.

## Testes executados e resultados informados

- Nenhum teste novo na Etapa 2. O teste de exemplo do template NUnit segue como o único; `dotnet test` **não** foi reexecutado e informado nesta etapa.

## Problemas pendentes (não bloqueiam)

- Versão do PostgreSQL da imagem Docker não informada.
- Commits da migração e da documentação não informados; push ao GitHub não confirmado.
- Arquivos soltos de NUnit no projeto de testes (atribuídos ao Rider, não investigados; verificação opcional: `git ls-files | grep -Ei "nunit.engine|testcentric|NUnit3.TestAdapter"`).
- Senha de desenvolvimento reaproveitada de um projeto antigo e compartilhada em uma conversa: não reutilizar fora do ambiente local; criar senha nova para qualquer ambiente acessível pela rede (Etapa 10).
- `Npgsql` e `Design` estão com versão exata (`[10.0.3]`); alinhar versões ao adicionar os pacotes do Identity (Etapa 3).
- Recomendação ainda não aplicada: salvar o `PROMPT.md` em `docs/PROMPT.md`.
- Em aberto (futuro): retenção de dados/LGPD, fuso horário do condomínio, backup e plano de hospedagem.
- **Resolvido na Etapa 2:** versão do NUnit (5.0.0, NUnit.Analyzers 4.15.0, Microsoft.NET.Test.Sdk 18.11.0); versões do `EFCore.NamingConventions` (10.0.1) e do `Design` (10.0.3); estrutura de pastas; comparação com o `PROMPT.md`.

## Próxima ação

1. Salvar os documentos atualizados e commitar (sugestão: `docs: atualiza documentação e conclui a Etapa 2`).
2. Abrir uma conversa nova, seguindo `docs/HANDOFF.md`, seção 12, e iniciar a Etapa 3.
