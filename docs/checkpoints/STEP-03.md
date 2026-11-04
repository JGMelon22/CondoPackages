# Checkpoint — Etapa 3: Identity e autorização

**Estado:** ✅ Concluída — confirmada pelo responsável em 04/11/2026. A maior parte das verificações foi **relatada** (sem a saída colada); a seção 5 indica o que teve saída colada.

## 1. Objetivo da etapa

ASP.NET Core Identity, login/logout, papéis `Operator` e `Admin`, sem cadastro público, criação segura do primeiro administrador. **Critério:** usuários autorizados conseguem entrar, e páginas protegidas não ficam acessíveis sem a permissão adequada.

## 2. O que foi implementado

- **Abordagem (D-016):** núcleo do Identity (`AddIdentity<ApplicationUser, IdentityRole>` com stores do EF Core) e `AccountController` próprio, em MVC. Sem `Microsoft.AspNetCore.Identity.UI` (Razor Pages e cadastro público).
- **Pacote:** `Microsoft.AspNetCore.Identity.EntityFrameworkCore` `[10.0.3]`, na mesma versão exata de `Npgsql.EntityFrameworkCore.PostgreSQL` e `Microsoft.EntityFrameworkCore.Design`.
- **Modelo:** `ApplicationUser : IdentityUser` (classe vazia); `AppDbContext : IdentityDbContext<ApplicationUser>`, com `base.OnModelCreating` chamado primeiro; chaves `string`; papéis com `IdentityRole`.
- **Migração `AddIdentity` (`20261103221634`):** cria as 7 tabelas do Identity (`AspNetRoles`, `AspNetRoleClaims`, `AspNetUsers`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserRoles`, `AspNetUserTokens`). Colunas e constraints em snake_case; **nomes de tabela em PascalCase** (D-017). Sem tabela de passkeys (esquema versão 3 não habilitado). Não altera `packages`.
- **Opções (D-018):** login por **nome de usuário**; senha com mínimo de **10** caracteres e as exigências padrão de composição; bloqueio após **5** tentativas por **5** minutos; cookie com expiração de **12 horas** e renovação deslizante; `SecurePolicy = Always` fora de `Development` e `SameAsRequest` em `Development`.
- **Login/logout:** `AccountController` (`Login` GET/POST, `Logout` POST, `AccessDenied`), `LoginViewModel`, views `Login` e `AccessDenied`, `_LoginPartial` no layout. `PasswordSignInAsync` com `lockoutOnFailure: true`, `isPersistent: false`, mensagem única para credencial inválida e conta bloqueada, `Url.IsLocalUrl` no `returnUrl`, `[ValidateAntiForgeryToken]` em login e logout.
- **Autorização por papéis (não por claims):** `HomeController` com `[Authorize(Roles = Roles.OperatorOrAdmin)]` e `Error` com `[AllowAnonymous]`. `Roles` é uma classe estática de constantes (`Admin`, `Operator`, `OperatorOrAdmin`). `Admin` **não** recebe também o papel `Operator`.
- **Bootstrap (D-019):** `IdentityBootstrap.RunAsync`, chamado no `Program.cs` logo depois de `Build()`. Cria os papéis se não existirem e, **somente se não houver nenhum `Admin`**, cria o administrador inicial com `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword`, lidos via `IConfiguration` de fontes fora do repositório (User Secrets em desenvolvimento; variáveis de ambiente em produção). A senha nunca vai para o log.
- **Layout:** `lang="pt-BR"` e `<partial name="_LoginPartial" />`.

## 3. Arquivos criados e alterados

Caminhos relativos à raiz do repositório.

- Novos: `CondoPackages.Web/Models/Users/ApplicationUser.cs`, `CondoPackages.Web/Models/Users/Roles.cs`, `CondoPackages.Web/Models/Account/LoginViewModel.cs`, `CondoPackages.Web/Controllers/AccountController.cs`, `CondoPackages.Web/Views/Account/Login.cshtml`, `CondoPackages.Web/Views/Account/AccessDenied.cshtml`, `CondoPackages.Web/Views/Shared/_LoginPartial.cshtml`, `CondoPackages.Web/Data/IdentityBootstrap.cs`, `CondoPackages.Web/Migrations/20261103221634_AddIdentity.cs` e `.Designer.cs`.
- Alterados: `CondoPackages.Web/CondoPackages.Web.csproj` (pacote do Identity; `UserSecretsId` reativado), `CondoPackages.Web/Data/AppDbContext.cs`, `CondoPackages.Web/Program.cs`, `CondoPackages.Web/Controllers/HomeController.cs`, `CondoPackages.Web/Views/Shared/_Layout.cshtml`, `CondoPackages.Web/Migrations/AppDbContextModelSnapshot.cs`, `docs/DECISIONS.md`.
- Documentação de fechamento: `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/HANDOFF.md`, este `docs/checkpoints/STEP-03.md`. Ainda a atualizar pelo responsável: `README.md`, `docs/ARCHITECTURE.md`.
- Fora do repositório, por desenho: `secrets.json` do User Secrets.

## 4. Decisões tomadas

D-016 a D-019 em [`../DECISIONS.md`](../DECISIONS.md):

- **D-016** — Identity pelo núcleo (`AddIdentity` + EF Core) com `AccountController` próprio.
- **D-017** — tabelas do Identity mantêm os nomes padrão `AspNet*` (exceção ao D-009, só para nomes de tabela).
- **D-018** — login por nome de usuário, senha de 10+ caracteres, bloqueio de 5 tentativas por 5 minutos, cookie de 12 horas.
- **D-019** — papéis e primeiro administrador criados na inicialização, por configuração externa; autorização por **papéis**, não por claims.
- **Revisão do D-012** — a string de conexão local deixou de ficar no User Secrets por escolha do responsável; o `UserSecretsId` foi reativado em 03/11/2026 para o bootstrap.

## 5. Comandos fornecidos e estado

| Comando / ação | Estado |
| --- | --- |
| `dotnet add CondoPackages.Web package Microsoft.AspNetCore.Identity.EntityFrameworkCore` | Feito; `.csproj` colado (`[10.0.3]`) |
| `dotnet build` | OK (relato) |
| `dotnet ef migrations has-pending-model-changes` (Passo 3.2) | **Saída colada:** mudanças pendentes (esperado, antes da migração) |
| `dotnet ef migrations add AddIdentity` | OK; **conteúdo colado e revisado** |
| `dotnet ef database update` | OK (relato; tabelas no DBeaver não confirmadas individualmente) |
| `dotnet ef migrations has-pending-model-changes` (Passo 3.4) | **Saída colada:** nenhuma mudança pendente |
| `dotnet run` (Passo 3.4) | **Log colado:** aplicação em `Development`, `http://localhost:5254`; aviso inofensivo sobre a porta HTTPS |
| Login, validação e acesso negado (Passo 3.5) | OK (relato) |
| Redirecionamento de anônimo, menu e `Error` anônimo (Passo 3.6) | OK (relato) |
| Bootstrap: papéis e administrador criados; login com o administrador (Passo 3.7) | OK (relato) |
| Acesso negado por papel (teste temporário em `Privacy`), remoção da linha temporária, `dotnet build` (Passo 3.8) | OK (relato) |
| `dotnet ef migrations has-pending-model-changes` (final) | OK (relato: zero pendências) |
| `git commit` e `git push` do código da etapa | Feito (relato) |
| `git commit` da documentação de fechamento | Não informado |

## 6. Testes fornecidos e resultados confirmados

- Nenhum teste automatizado novo. As verificações foram manuais, no navegador e por comandos.
- `dotnet test` **não** foi reexecutado e informado nesta etapa.
- **Não informado individualmente:** o teste de bloqueio (5 tentativas erradas e, na 6ª, a senha correta) e o logout do administrador. Ficam para os testes da Etapa 9.

## 7. Problemas conhecidos ou pendências

Nenhuma bloqueia a Etapa 4.

- **Pacotes com versão exata `[10.0.3]`** (Npgsql, Design e Identity): não recebem correções automaticamente. Atualizar os três juntos para o patch atual antes da revisão de segurança (Etapa 9).
- **Bootstrap depende das migrações já aplicadas:** num banco vazio, a inicialização falha ao consultar os papéis. Aplicar `dotnet ef database update` antes da primeira execução; o procedimento de produção será definido na Etapa 10.
- **Bootstrap executa em qualquer inicialização do host**, inclusive em testes de integração que usem `WebApplicationFactory`. Considerar na Etapa 9.
- **Senha do administrador mantida no User Secrets local** (`Bootstrap:AdminPassword`), por decisão do responsável. Fica em texto no disco local, fora do repositório. Em qualquer ambiente acessível pela rede, usar senha nova e remover a variável após o primeiro acesso.
- **Meio atual da string de conexão local não registrado**, a pedido do responsável (revisão do D-012). Não foi verificado se há credencial em arquivo versionado.
- **Sem política global de autorização:** `[Authorize]` está só no `HomeController`. Cada controller novo precisa do seu atributo; avaliar `FallbackPolicy` e `AutoValidateAntiforgeryToken` na Etapa 9 (verificar a interação do `FallbackPolicy` com `MapStaticAssets`).
- **Produção:** configurar forwarded headers no Render (o cookie usa `SecurePolicy = Always`) — Etapa 10.
- **`AddDefaultTokenProviders()` não registrado:** necessário se a Etapa 8 usar tokens de redefinição de senha.
- **Acesso do `Operator` não exercitado:** ainda não existe usuário com esse papel (Etapa 8).
- **Textos do menu** ("Home", "Privacy") e a página `Privacy` do template ainda em inglês e fora do escopo do prompt.
- Pendências herdadas da Etapa 2: versão do PostgreSQL (Docker) não registrada; arquivos soltos de NUnit no projeto de testes; recomendação de salvar o `PROMPT.md` em `docs/PROMPT.md`.
- Em aberto (futuro): retenção de dados/LGPD, fuso horário do condomínio, backup e plano de hospedagem.

## 8. Critérios de conclusão e estado real

| Critério | Estado |
| --- | --- |
| Usuário autorizado entra | ✅ Administrador criado pelo bootstrap e logado (relato) |
| Página protegida inacessível sem a permissão adequada | ✅ Anônimo vai ao login (relato); conta sem o papel exigido vai a "Acesso negado" (relato, teste temporário já removido) |
| Sem cadastro público | ✅ Não existe rota nem view de cadastro; `Identity.UI` não instalado |
| Primeiro administrador sem senha no repositório | ✅ Valores vêm de configuração externa (User Secrets) |
| Migração revisada antes de aplicar | ✅ Conteúdo colado e revisado |
| Documentação atualizada | ✅ Fornecida; **precisa ser salva e commitada** |

## 9. Próxima etapa sugerida

**Etapa 4 — Cadastro de encomendas:** campos adiados do modelo (D-015), validações, formulário MVC, associação ao usuário autenticado e primeiros testes automatizados.

## 10. Para continuar em uma conversa nova

Enviar o `PROMPT.md`, `docs/HANDOFF.md`, este checkpoint, `docs/PROGRESS.md`, `docs/ROADMAP.md`, `docs/DECISIONS.md`, `CondoPackages.Web/CondoPackages.Web.csproj`, `CondoPackages.Web/Program.cs`, `CondoPackages.Web/Data/AppDbContext.cs`, `CondoPackages.Web/Models/Packages/Package.cs`, `CondoPackages.Web/Models/Packages/PackageStatus.cs` e a saída de `ls` na raiz. Ver `docs/HANDOFF.md`, seção 12.
