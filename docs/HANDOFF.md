# Handoff — retomada em nova conversa

_Última atualização: 04/11/2026 — Etapas 1, 2 e 3 concluídas; Etapa 4 ainda não iniciada._

## 1. Objetivo do projeto

Sistema web simples de **controle de encomendas** recebidas na portaria de um condomínio, para substituir o caderno físico. Porteiros (`Operator`) e administradores (`Admin`) registram, consultam e marcam encomendas como entregues, com histórico de auditoria. Foco exclusivo em encomendas.

## 2. Stack e restrições obrigatórias

- C#, ASP.NET Core 10 (LTS), **MVC com Controllers + Views** (não Razor Pages), Bootstrap do template padrão.
- EF Core + PostgreSQL (provedor Npgsql); ASP.NET Core Identity com cookies; NUnit; Git; Render como opção de hospedagem (a avaliar na Etapa 10 com documentação oficial atual).
- **Ambiente:** somente Claude Web gratuito (claude.ai). O assistente **não** acessa meu computador, não executa comandos, não faz commits nem deploy. Eu crio os arquivos e rodo tudo localmente. IDE: JetBrains Rider.
- Sem frontend separado, API independente, microsserviços, filas, cache, CQRS/MediatR, abstrações sem necessidade.
- Responder em português brasileiro, em etapas pequenas, parando ao fim de cada etapa. Sugerir mensagens de commit em português (prefixo Conventional Commits em inglês, D-014).
- Nunca pedir senhas, tokens, strings de conexão reais ou dados reais de moradores.

## 3. Estado real da implementação

- **Etapas 1, 2 e 3 concluídas** (confirmadas em 01/11, 02/11 e 04/11/2026; a maior parte por relato).
- **Banco:** PostgreSQL em Docker (`localhost:5432`), banco `condopackages_dev`, usuário `postgres` (somente desenvolvimento). Migrações aplicadas: `InitialCreate` e `AddIdentity`.
- **Pacotes** (`CondoPackages.Web.csproj`): `Npgsql.EntityFrameworkCore.PostgreSQL` `[10.0.3]`, `Microsoft.EntityFrameworkCore.Design` `[10.0.3]`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore` `[10.0.3]`, `EFCore.NamingConventions` `10.0.1` (snake_case). `dotnet-ef` 10.0.14, global, sem manifest.
- **User Secrets:** `UserSecretsId` ativo no `.csproj`. A string de conexão local **não** está documentada aqui, por escolha do responsável (revisão do D-012). O User Secrets guarda também `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword`; o responsável manteve a senha do administrador lá, por decisão própria.
- **Modelo de dados:**
  - `Package`: `Id`, `Apartment` (máx. 20), `RecipientName` (máx. 200), `ReceivedAtUtc`, `Status` (`Pending`/`Delivered`/`Cancelled`, gravado como texto, máx. 20). Provisório até as Etapas 4–6 (D-015).
  - Identity: `ApplicationUser : IdentityUser` (classe vazia, chave `string`), `IdentityRole`; 7 tabelas `AspNet*` em PascalCase (D-017).
- **`AppDbContext : IdentityDbContext<ApplicationUser>`**, com `base.OnModelCreating` chamado primeiro e a configuração de `Package` inline (D-010).
- **Identity (`Program.cs`):** `AddIdentity<ApplicationUser, IdentityRole>` com senha de no mínimo 10 caracteres, bloqueio de 5 tentativas por 5 minutos, cookie de 12 horas com renovação deslizante (`SecurePolicy = Always` fora de `Development`). Login por **nome de usuário**. Sem `AddDefaultTokenProviders()`. `UseAuthentication()` antes de `UseAuthorization()`.
- **Login/logout:** `AccountController` (`Login`, `Logout` por POST, `AccessDenied`), `LoginViewModel`, views e `_LoginPartial`. Sem cadastro público.
- **Autorização por papéis, não por claims:** `Roles` (constantes `Admin`, `Operator`, `OperatorOrAdmin`). `Admin` **não** recebe também o papel `Operator`. `HomeController` com `[Authorize(Roles = Roles.OperatorOrAdmin)]` e `Error` com `[AllowAnonymous]`. **Todo controller novo precisa do seu próprio `[Authorize]`** (não há política global).
- **Bootstrap (`Data/IdentityBootstrap.cs`):** chamado logo depois de `Build()`. Cria os papéis e, só se não houver nenhum `Admin`, o administrador inicial a partir de `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword` (configuração externa; nunca em arquivo versionado).
- **Não existe:** telas de encomendas, regras de negócio, auditoria, gerenciamento de usuários, testes automatizados além do exemplo do template. O `AppDbContext` ainda não é usado por nenhum controller de encomendas.

## 4. Etapa atual e critérios pendentes

Nenhuma etapa em andamento. Próxima: **Etapa 4 — Cadastro de encomendas.** Critério: um usuário autorizado registra uma encomenda válida.

Pendências que **não bloqueiam**: ver seção 10.

## 5. Estrutura de diretórios

Estrutura **no disco**. No `CondoPackages.slnx` e no Rider, os projetos aparecem agrupados nas **pastas de solução** `src/` e `tests/`, que **não existem como diretórios** (D-003 revisado). Caminhos e comandos usam o disco.

```text
CondoPackages/                 # raiz do repositório local
├── CondoPackages.slnx
├── .gitignore  LICENSE  README.md
├── docs/
│   ├── ROADMAP.md  PROGRESS.md  ARCHITECTURE.md  DECISIONS.md  HANDOFF.md
│   └── checkpoints/STEP-01.md  STEP-02.md  STEP-03.md
├── CondoPackages.Web/         # MVC
│   ├── Controllers/           # Home, Account
│   ├── Views/                 # Home, Account, Shared (_Layout, _LoginPartial)
│   ├── Data/                  # AppDbContext.cs, IdentityBootstrap.cs
│   ├── Models/
│   │   ├── Packages/          # Package.cs, PackageStatus.cs
│   │   ├── Users/             # ApplicationUser.cs, Roles.cs
│   │   └── Account/           # LoginViewModel.cs
│   ├── Migrations/            # InitialCreate, AddIdentity
│   ├── wwwroot/
│   ├── Program.cs
│   └── CondoPackages.Web.csproj
└── CondoPackages.Tests/       # NUnit; referencia o projeto Web
```

`.idea/` aparece por causa do Rider e não faz parte da arquitetura.

## 6. Arquivos importantes

| Arquivo | Propósito |
| --- | --- |
| `docs/HANDOFF.md` | Este arquivo. |
| `docs/ROADMAP.md` | Etapas, estados, critérios. |
| `docs/PROGRESS.md` | Progresso real e pendências. |
| `docs/DECISIONS.md` | Decisões D-001 a D-019 (com revisões) e pendências de negócio. |
| `docs/ARCHITECTURE.md` | Arquitetura e modelo de dados (a atualizar com o Identity). |
| `docs/checkpoints/STEP-01.md`, `STEP-02.md`, `STEP-03.md` | Registro de cada etapa. |
| `CondoPackages.Web/Program.cs` | Configuração da aplicação (Identity, cookie, bootstrap). |
| `CondoPackages.Web/Data/AppDbContext.cs`, `Data/IdentityBootstrap.cs` | Camada de dados e bootstrap. |
| `CondoPackages.Web/Models/Packages/`, `Models/Users/`, `Migrations/` | Modelos e migrações. |

## 7. Decisões já tomadas (não rediscutir sem motivo)

D-001 MVC monolítico · D-002 .NET 10 LTS · D-003 nome `CondoPackages`; `src/` e `tests/` são só pastas de solução · D-004 código em inglês, UI/docs em pt-BR · D-005 `.slnx` · D-006 testes referenciam o Web · D-007 Rider · D-008 provedor Npgsql 10.x · D-009 snake_case via `EFCore.NamingConventions` (exceção de nomes de tabela do Identity, D-017) · D-010 configuração inline no `OnModelCreating` (reavaliar `IEntityTypeConfiguration<T>` na Etapa 7) · D-011 PostgreSQL em Docker, `postgres` só em desenvolvimento · D-012 string de conexão fora de arquivo versionado, chave `ConnectionStrings:Default` (**revisado em 03/11/2026**: não fica mais no User Secrets por escolha do responsável) · D-013 `dotnet-ef` global, sem manifest · D-014 commits em pt-BR · D-015 modelo inicial de `Package`, provisório · **D-016** Identity pelo núcleo (`AddIdentity` + EF Core) com `AccountController` próprio · **D-017** tabelas do Identity mantêm os nomes `AspNet*` · **D-018** login por nome de usuário, senha de 10+ caracteres, bloqueio de 5 tentativas por 5 minutos, cookie de 12 horas · **D-019** papéis e primeiro administrador na inicialização por configuração externa; autorização por **papéis**, não por claims. Detalhes em `DECISIONS.md`.

## 8. Comandos relevantes

Na raiz do repositório:

```bash
dotnet build
dotnet test
dotnet run --project CondoPackages.Web
dotnet ef migrations has-pending-model-changes --project CondoPackages.Web
dotnet ef migrations add <Nome> --project CondoPackages.Web
dotnet ef database update --project CondoPackages.Web
dotnet user-secrets list --project CondoPackages.Web | cut -d= -f1   # só os nomes das chaves; sem o valor
```

Os User Secrets só são carregados no ambiente `Development`. Aplicar as migrações **antes** de executar a aplicação: o bootstrap consulta os papéis na inicialização.

## 9. Resultados de testes confirmados por mim

- `dotnet build`: OK (relato).
- `dotnet test`: o teste de exemplo passou na Etapa 1 (relato); **não** reexecutado e informado nas Etapas 2 e 3.
- Migrações: `InitialCreate` e `AddIdentity` aplicadas; `has-pending-model-changes` sem pendências (relato).
- Manuais, por relato: anônimo vai ao login; administrador criado pelo bootstrap entra e sai; conta sem o papel exigido recebe "Acesso negado".
- **Não informados individualmente:** teste de bloqueio por tentativas; acesso de um usuário `Operator` (ainda não existe).

## 10. Erros conhecidos e questões em aberto

- Nenhum erro conhecido.
- **Pacotes com versão exata `[10.0.3]`** (Npgsql, Design, Identity): atualizar os três juntos para o patch atual antes da Etapa 9.
- **Bootstrap:** exige migrações aplicadas e roda em qualquer inicialização do host (incluindo testes de integração com `WebApplicationFactory`); considerar na Etapa 9. Procedimento de produção na Etapa 10 (variáveis de ambiente, removidas após o primeiro acesso).
- **Sem política global de autorização:** avaliar `FallbackPolicy` (verificar a interação com `MapStaticAssets`) e `AutoValidateAntiforgeryToken` na Etapa 9.
- **Produção (Etapa 10):** forwarded headers no Render, porque o cookie usa `SecurePolicy = Always`; senha nova para qualquer ambiente acessível pela rede.
- **Etapa 8:** `AddDefaultTokenProviders()` se houver tokens de redefinição de senha; ativar/desativar usuários; testar o acesso do `Operator`.
- Senha de desenvolvimento reaproveitada de um projeto antigo e já compartilhada em conversa: não reutilizar fora da máquina local.
- Textos "Home" e "Privacy" do menu e a página `Privacy` do template ainda em inglês.
- Em aberto (futuro): retenção de dados/LGPD, fuso horário do condomínio, backup e plano de hospedagem.
- Pendências herdadas: versão do PostgreSQL (Docker) não registrada; arquivos soltos de NUnit no projeto de testes; salvar o `PROMPT.md` em `docs/PROMPT.md`.
- Pontos de atenção da Etapa 4 em diante: `DateTime.UtcNow` ao preencher `ReceivedAtUtc`; `ReceivedByUserId` deve ser `string` (a chave do usuário é `string`) com relacionamento para `ApplicationUser`; índices (Etapa 5); token de concorrência (Etapa 6).

## 11. Próxima tarefa concreta

Iniciar a **Etapa 4 — Cadastro de encomendas**, em passos pequenos, parando ao final de cada um. Escopo: campos adiados de `Package` (D-015: `Carrier`, `TrackingCode`, `Description` e `ReceivedByUserId`), validações, formulário MVC, associação ao usuário autenticado e primeiros testes automatizados. Antes de qualquer código, comparar com o `PROMPT.md` (seção do modelo de dados) e propor os campos e os limites para minha aprovação. As actions devem usar `[Authorize(Roles = Roles.OperatorOrAdmin)]`. Toda mudança de modelo gera uma migração revisada **antes** de aplicar.

## 12. Como continuar em uma conversa nova

1. Enviar ao assistente: o `PROMPT.md` completo, este `HANDOFF.md`, `docs/checkpoints/STEP-03.md`, `docs/PROGRESS.md`, `docs/ROADMAP.md`, `docs/DECISIONS.md`, `CondoPackages.Web/CondoPackages.Web.csproj`, `CondoPackages.Web/Program.cs`, `CondoPackages.Web/Data/AppDbContext.cs`, `CondoPackages.Web/Models/Packages/Package.cs`, `CondoPackages.Web/Models/Packages/PackageStatus.cs` e a saída de `ls` na raiz do repositório.
2. Pedir que leia o estado documentado, identifique a próxima tarefa, **não repita as Etapas 1 a 3** e destaque qualquer contradição entre os documentos e o código enviado.
3. Mensagem sugerida: "Leia o PROMPT.md e o HANDOFF.md. As Etapas 1, 2 e 3 estão concluídas. Comece a Etapa 4 (cadastro de encomendas): compare o modelo atual de `Package` com o prompt, proponha os campos e limites para minha aprovação e siga em passos pequenos, parando ao final de cada passo para minha confirmação."
4. Nunca enviar senhas, tokens ou strings de conexão reais.
