# Progresso

Este arquivo registra o progresso **real**. Os itens "confirmados" foram **relatados pelo responsável** (sem a saída completa dos comandos colada na conversa), salvo quando indicado que a saída ou o conteúdo foi colado.

_Última atualização: 04/11/2026_

## Etapas concluídas e confirmadas

- **Etapa 1 — Fundação do projeto** (confirmada em 01/11/2026).
- **Etapa 2 — PostgreSQL e EF Core** (confirmada em 02/11/2026).
- **Etapa 3 — Identity e autorização** (confirmada em 04/11/2026).

## Etapa atual

Nenhuma etapa em andamento. A próxima é a **Etapa 4 — Cadastro de encomendas**, ainda **não iniciada**.

## Situação dos itens da Etapa 3

| Item | Fornecido | Confirmado pelo responsável / evidência |
| --- | --- | --- |
| 3.1 Abordagem e documentação do .NET 10 | Sim (D-016) | Sim; conferência feita na conversa (Learn e artigos da comunidade; as páginas da versão 10.0 não puderam ser abertas diretamente) |
| 3.2 Pacote `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | Sim | Sim — `.csproj` colado: `[10.0.3]` |
| 3.2 `ApplicationUser`, `AppDbContext : IdentityDbContext<ApplicationUser>`, `AddIdentity`, `UseAuthentication` | Sim | Sim — relato de build sem erro; `has-pending-model-changes` **saída colada** (mudanças pendentes, esperado) |
| 3.3 Migração `AddIdentity` criada e revisada | Sim | Sim — **conteúdo colado e revisado**: 7 tabelas `AspNet*`, sem passkeys, sem alterar `packages`, `Down` só remove o que o `Up` cria |
| 3.3 `dotnet ef database update` | Instrução fornecida | Sim — relato ("deu certo"); verificação no DBeaver não detalhada |
| 3.4 Opções de senha, bloqueio e cookie | Sim (D-018) | Sim — `has-pending-model-changes` **saída colada** (nenhuma mudança) e `dotnet run` **log colado** |
| 3.5 `AccountController`, `LoginViewModel`, views | Sim | Sim — relato ("deu certo"); saída do `ls Views/Shared` não colada |
| 3.6 `[Authorize]`, `_LoginPartial`, layout | Sim | Sim — relato; saída não colada |
| 3.7 `Roles`, `IdentityBootstrap`, administrador inicial | Sim (D-019) | Sim — relato: administrador criado e logado |
| 3.8 Negação de acesso por papel (teste temporário), remoção da linha temporária | Instrução fornecida | Sim — relato ("tudo ok"); saída não colada |
| Modelo e migrações sincronizados (final) | Comando fornecido | Sim — relato ("zero pendências") |
| Commit e push do código da etapa | Sugestões fornecidas | Sim — relato |
| Teste de bloqueio por tentativas e logout isolado | Instrução fornecida | **Não informado individualmente** |
| Commit da documentação de fechamento | Sugestão no final deste arquivo | Não informado |

## Observações

- **Autorização por papéis, não por claims** (D-019). `Admin` **não** recebe também `Operator`; páginas operacionais usam `Roles.OperatorOrAdmin`.
- **Tabelas do Identity em PascalCase** (`AspNetUsers` etc.) e `packages` em snake_case: nomenclatura mista por escolha do responsável (D-017). Consultas SQL manuais precisam de aspas duplas nas tabelas do Identity.
- **Revisão do D-012:** a string de conexão local deixou de ficar no User Secrets por escolha do responsável; o `UserSecretsId` foi reativado em 03/11/2026 e o User Secrets passou a guardar `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword`. O responsável **manteve a senha do administrador no User Secrets local**, por decisão própria.
- **Não verificado:** onde está hoje a string de conexão local e se há credencial em arquivo versionado (o responsável informou que está sob controle; nenhum comando de verificação foi executado).
- **Hipótese do `dotnet ef` resolvida:** o comando `has-pending-model-changes` rodou sem travar com o `IdentityBootstrap` presente (relato).

## Arquivos criados ou alterados na Etapa 3

Caminhos relativos à raiz do repositório.

- Novos: `CondoPackages.Web/Models/Users/ApplicationUser.cs`, `CondoPackages.Web/Models/Users/Roles.cs`, `CondoPackages.Web/Models/Account/LoginViewModel.cs`, `CondoPackages.Web/Controllers/AccountController.cs`, `CondoPackages.Web/Views/Account/Login.cshtml`, `CondoPackages.Web/Views/Account/AccessDenied.cshtml`, `CondoPackages.Web/Views/Shared/_LoginPartial.cshtml`, `CondoPackages.Web/Data/IdentityBootstrap.cs`, `CondoPackages.Web/Migrations/20261103221634_AddIdentity.cs` e `.Designer.cs`, `docs/checkpoints/STEP-03.md`.
- Alterados: `CondoPackages.Web/CondoPackages.Web.csproj`, `CondoPackages.Web/Data/AppDbContext.cs`, `CondoPackages.Web/Program.cs`, `CondoPackages.Web/Controllers/HomeController.cs`, `CondoPackages.Web/Views/Shared/_Layout.cshtml`, `CondoPackages.Web/Migrations/AppDbContextModelSnapshot.cs`, `docs/DECISIONS.md`, `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/HANDOFF.md`.
- A atualizar pelo responsável (arquivos não enviados): `README.md`, `docs/ARCHITECTURE.md`.
- **Não** versionado, por desenho: o `secrets.json` do User Secrets (fora do repositório).

## Comandos executados e resultados compartilhados

- `dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore` — OK (`.csproj` colado).
- `dotnet build` — OK (relato).
- `dotnet ef migrations has-pending-model-changes` — **saídas coladas** nos Passos 3.2 (mudanças pendentes) e 3.4 (nenhuma mudança); resultado final relatado (zero pendências).
- `dotnet ef migrations add AddIdentity` — OK (conteúdo colado e revisado).
- `dotnet ef database update` — OK (relato).
- `dotnet run --project CondoPackages.Web` — **log colado** no Passo 3.4; execuções dos Passos 3.5 a 3.8 relatadas.
- `dotnet user-secrets set/remove` do bootstrap — feitos pelo responsável; os valores não foram colados.

## Testes executados e resultados informados

- Nenhum teste automatizado novo na Etapa 3. `dotnet test` **não** foi reexecutado e informado.
- Verificações manuais (relato): anônimo redirecionado ao login; formulário com validação e mensagem de erro; página de acesso negado; administrador entra e vê o menu com o nome; conta sem o papel exigido recebe "Acesso negado" (teste temporário, removido).

## Problemas pendentes (não bloqueiam)

- Pacotes `Npgsql`, `Design` e `Identity` com versão exata `[10.0.3]`: atualizar os três juntos antes da Etapa 9.
- Bootstrap exige migrações aplicadas antes da primeira execução; procedimento de produção na Etapa 10. Cuidado com testes de integração que subam o host (Etapa 9).
- Senha do administrador mantida em texto no User Secrets local (decisão do responsável); em ambientes acessíveis pela rede, usar senha nova e remover a variável após o primeiro acesso.
- Sem política global de autorização nem `AutoValidateAntiforgeryToken` (Etapa 9); forwarded headers no Render (Etapa 10); `AddDefaultTokenProviders()` se a Etapa 8 precisar de tokens.
- Acesso do `Operator`, bloqueio por tentativas e logout isolados: não exercitados individualmente; cobrir na Etapa 8 e nos testes da Etapa 9.
- Textos "Home" e "Privacy" do menu e a página `Privacy` do template ainda em inglês.
- Versão do PostgreSQL (Docker) não registrada; arquivos soltos de NUnit no projeto de testes; recomendação de salvar o `PROMPT.md` em `docs/PROMPT.md`.
- Em aberto (futuro): retenção de dados/LGPD, fuso horário do condomínio, backup e plano de hospedagem.

## Próxima ação

1. Salvar os documentos atualizados, acrescentar ao `DECISIONS.md` o D-019 e a revisão do D-012, ajustar o `README.md` e o `ARCHITECTURE.md`, e commitar (sugestão: `docs: conclui a Etapa 3 e atualiza a documentação`).
2. Abrir uma conversa nova, seguindo `docs/HANDOFF.md`, seção 12, e iniciar a Etapa 4.
