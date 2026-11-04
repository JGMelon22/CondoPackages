# Handoff — retomada em nova conversa

> **ATUALIZAÇÃO INTERMEDIÁRIA — 03/11/2026 (Etapa 3 em andamento).** As seções 3, 4 e 11 abaixo descrevem o estado de 02/11/2026 e estão **desatualizadas**. Estado atual:
> - Passos 3.1 a 3.6 feitos. Build, `has-pending-model-changes` e `dotnet run` do 3.4 tiveram saída colada; o restante foi confirmado por relato.
> - Pacote `Microsoft.AspNetCore.Identity.EntityFrameworkCore` `[10.0.3]` (mesma versão exata de Npgsql e Design).
> - `Models/Users/ApplicationUser.cs`; `AppDbContext : IdentityDbContext<ApplicationUser>` (com `base.OnModelCreating`); `AddIdentity<ApplicationUser, IdentityRole>` com senha de no mínimo 10 caracteres, bloqueio de 5 tentativas por 5 min e cookie de 12 h; `UseAuthentication` antes de `UseAuthorization`.
> - Migração `AddIdentity` (`20261103221634`) revisada e aplicada no banco local (relato). Tabelas do Identity com nomes padrão `AspNet*` (D-017).
> - `AccountController` (Login, Logout, AccessDenied), `LoginViewModel`, views em `Views/Account/`, `_LoginPartial` e `HomeController` com `[Authorize]` (`Error` anônimo).
> - String de conexão local fora do User Secrets (`UserSecretsId` comentado no `.csproj`): revisão do D-012.
> - Decisões novas: D-016 a D-019 (ver `DECISIONS.md`).
> - **Falta:** Passo 3.7 (papéis `Operator`/`Admin` e primeiro administrador, opção A, D-019), testes de autenticação e autorização, e o fechamento da etapa (`STEP-03.md`, `ROADMAP`, `PROGRESS`, HANDOFF completo, README).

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

- **Etapa 1 concluída** (confirmada em 01/11/2026, por relato).
- **Etapa 2 concluída** (confirmada em 02/11/2026):
  - PostgreSQL em Docker (`localhost:5432`), banco `condopackages_dev`, usuário `postgres` (somente desenvolvimento).
  - Pacotes (`CondoPackages.Web.csproj`, conferido): `Npgsql.EntityFrameworkCore.PostgreSQL` `[10.0.3]` (EF Core 10.0.4 no log de build), `Microsoft.EntityFrameworkCore.Design` `[10.0.3]`, `EFCore.NamingConventions` `10.0.1` (snake_case). `dotnet-ef` 10.0.14, global, **sem manifest**.
  - User Secrets com a chave `ConnectionStrings:Default` (`UserSecretsId` presente no `.csproj`).
  - `Models/Packages/Package.cs`, `Models/Packages/PackageStatus.cs`, `Data/AppDbContext.cs` (configuração dentro do `OnModelCreating`), registro no `Program.cs` com `UseNpgsql` e `UseSnakeCaseNamingConvention`.
  - Modelo atual de `Package`: `Id`, `Apartment` (máx. 20), `RecipientName` (máx. 200), `ReceivedAtUtc`, `Status` (`Pending`/`Delivered`/`Cancelled`, gravado como texto, máx. 20).
  - Migração `InitialCreate` aplicada; `dotnet ef migrations has-pending-model-changes` informou que o modelo e a migração estão sincronizados (saída colada).
  - Aplicação acessando o banco: confirmado por relato (Passo 2.6); o bloco temporário foi removido.
- **Não existe:** Identity, regras de negócio, telas de encomendas. O `AppDbContext` ainda não é usado por nenhum controller.
- Comparação com o `PROMPT.md` feita em 02/11/2026: sem contradições (ver D-010 e D-015).

## 4. Etapa atual e critérios pendentes

Nenhuma etapa em andamento. Próxima: **Etapa 3 — Identity e autorização.** Critério: usuários autorizados conseguem entrar, e páginas protegidas não ficam acessíveis sem a permissão adequada.

Pendências que **não bloqueiam**: versão do PostgreSQL (Docker) não registrada; arquivos soltos de NUnit no projeto de testes (atribuídos ao Rider, não investigados); push ao GitHub não confirmado; commits da migração e da documentação não informados.

## 5. Estrutura de diretórios

Estrutura **no disco** (confirmada pelo `ls` da raiz em 02/11/2026). No `CondoPackages.slnx` e no Rider, os projetos aparecem agrupados nas **pastas de solução** `src/` e `tests/`, que **não existem como diretórios** (D-003 revisado). Caminhos e comandos usam o disco.

```text
CondoPackages/                 # raiz do repositório local
├── CondoPackages.slnx        # agrupa os projetos nas pastas de solução src/ e tests/ (lógicas)
├── .gitignore  LICENSE  README.md
├── docs/
│   ├── ROADMAP.md  PROGRESS.md  ARCHITECTURE.md  DECISIONS.md  HANDOFF.md
│   └── checkpoints/STEP-01.md  STEP-02.md
├── CondoPackages.Web/         # MVC
│   ├── Controllers/  Views/  wwwroot/        # do template
│   ├── Data/AppDbContext.cs
│   ├── Models/Packages/Package.cs  PackageStatus.cs
│   ├── Migrations/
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
| `docs/DECISIONS.md` | Decisões D-001 a D-015 (com revisões) e pendências de negócio. |
| `docs/ARCHITECTURE.md` | Arquitetura e modelo de dados atuais. |
| `docs/checkpoints/STEP-01.md`, `STEP-02.md` | Registro de cada etapa. |
| `CondoPackages.Web/Program.cs` | Configuração da aplicação (será alterado na Etapa 3). |
| `CondoPackages.Web/Data/AppDbContext.cs`, `Models/Packages/`, `Migrations/` | Camada de dados. |

## 7. Decisões já tomadas (não rediscutir sem motivo)

D-001 MVC monolítico · D-002 .NET 10 LTS · D-003 nome `CondoPackages`; `src/` e `tests/` são só pastas de solução, com os projetos na raiz do disco (**esclarecido em 02/11/2026**) · D-004 código em inglês, UI/docs em pt-BR · D-005 `.slnx` · D-006 testes referenciam o Web · D-007 Rider · D-008 provedor Npgsql 10.x · D-009 snake_case via `EFCore.NamingConventions` · D-010 configuração inline no `OnModelCreating` (compatível com o prompt; reavaliar `IEntityTypeConfiguration<T>` na Etapa 7) · D-011 PostgreSQL em Docker, `postgres` só em desenvolvimento · D-012 `ConnectionStrings:Default` no User Secrets · D-013 `dotnet-ef` global, sem manifest · D-014 commits em pt-BR · D-015 modelo inicial de `Package` (**comparado com o prompt; campos adiados registrados; provisório até as Etapas 4–6**). Detalhes em `DECISIONS.md`.

## 8. Comandos relevantes

Na raiz do repositório:

```bash
dotnet build
dotnet test
dotnet run --project CondoPackages.Web
dotnet ef migrations has-pending-model-changes --project CondoPackages.Web   # confirmado da raiz
dotnet ef migrations add <Nome> --project CondoPackages.Web                  # executado antes na pasta do Web; da raiz com --project não confirmado
dotnet ef database update --project CondoPackages.Web                        # idem
dotnet user-secrets list --project CondoPackages.Web                         # imprime a senha: não colar a saída na conversa
```

Os User Secrets só são carregados no ambiente `Development`.

## 9. Resultados de testes confirmados por mim

- `dotnet build`: OK (relato).
- `dotnet test`: o teste de exemplo passou na Etapa 1 (relato); **não** reexecutado e informado na Etapa 2.
- `dotnet ef database update`: OK; tabela `packages` vista no DBeaver.
- `dotnet ef migrations has-pending-model-changes`: OK (saída colada).
- Aplicação lendo o banco em execução: OK (relato; saída não colada).

## 10. Erros conhecidos e questões em aberto

- Nenhum erro conhecido.
- Senha de desenvolvimento reaproveitada de um projeto antigo e já compartilhada em uma conversa: não reutilizar fora da máquina local; usar senha nova em qualquer ambiente acessível pela rede (Etapa 10).
- Em aberto (futuro): retenção de dados/LGPD, fuso horário do condomínio, backup e plano de hospedagem.
- Recomendação ainda não aplicada: salvar o `PROMPT.md` em `docs/PROMPT.md`, para versioná-lo junto com o projeto.
- `Npgsql` e `Design` estão com versão exata (`[10.0.3]`): alinhar as versões ao adicionar os pacotes do Identity.
- Pontos de atenção futuros: `DateTime.UtcNow` ao preencher `ReceivedAtUtc` (Etapa 4); índices (Etapa 5); token de concorrência (Etapa 6).

## 11. Próxima tarefa concreta

Iniciar a **Etapa 3 — Identity e autorização**, em passos pequenos, parando ao final de cada um.

**Passo 3.1 (abordagem acordada em 02/11/2026, ainda **não** registrada em `DECISIONS.md`):** usar o **núcleo do Identity** (`AddIdentity` com os stores do EF Core) e escrever um `AccountController` próprio, com view de login em MVC. **Não** usar a interface pronta do Identity (`Microsoft.AspNetCore.Identity.UI`), porque ela é baseada em Razor Pages (o projeto exige MVC) e traz páginas de cadastro público (proibido pelo prompt). Resultado esperado: só login e logout, sem cadastro público.

Antes de qualquer código ou versão de pacote, o assistente deve **conferir a documentação oficial atual do .NET 10** (o Identity mudou em versões recentes; o `.csproj` tem `Npgsql` e `Design` com versão exata `[10.0.3]`, que devem ser alinhados às versões do Identity). Depois de confirmar, registrar a abordagem como **D-016** em `DECISIONS.md`.

**Passo 3.2 (proposta):** classe de usuário e mudança do `AppDbContext` (herdar de `IdentityDbContext`, com chamada a `base.OnModelCreating`), manter snake_case (D-009), criar a migração e **revisá-la antes de aplicar**. Parar ao final de cada passo.

## 12. Como continuar em uma conversa nova

1. Enviar ao assistente: o `PROMPT.md` completo, este `HANDOFF.md`, `docs/checkpoints/STEP-02.md`, `docs/PROGRESS.md`, `docs/ROADMAP.md`, `CondoPackages.Web/CondoPackages.Web.csproj`, `CondoPackages.Web/Program.cs`, `CondoPackages.Web/Data/AppDbContext.cs`, `docs/DECISIONS.md` (para registrar o D-016) e a saída de `ls` na raiz do repositório.
2. Pedir que leia o estado documentado, identifique a próxima tarefa, **não repita as Etapas 1 e 2** e destaque qualquer contradição entre os documentos e o código enviado.
3. Mensagem sugerida: "Leia o PROMPT.md e o HANDOFF.md. As Etapas 1 e 2 estão concluídas. Na Etapa 3 já acordamos usar o núcleo do Identity com AccountController próprio (seção 11). Confira a documentação atual do .NET 10, registre o D-016 e comece pelo Passo 3.2, em passos pequenos, parando ao final de cada passo para minha confirmação."
4. Nunca enviar senhas, tokens ou strings de conexão reais.