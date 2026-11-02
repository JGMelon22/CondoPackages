# Checkpoint — Etapa 2: PostgreSQL e EF Core

**Estado:** ✅ Concluída — confirmada pelo responsável em 02/11/2026 (o Passo 2.6 foi confirmado por relato, sem a saída colada).

## 1. Objetivo da etapa

Acesso ao PostgreSQL local, segredos de desenvolvimento, `DbContext`, primeiras entidades e migrações. **Critério:** a aplicação acessa o banco local e as migrações funcionam.

## 2. O que foi implementado ou proposto

- PostgreSQL em Docker (`localhost:5432`) com o banco `condopackages_dev` e o usuário `postgres` (D-011).
- Pacotes: `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 (EF Core 10.0.4), `Microsoft.EntityFrameworkCore.Design` 10.0.3 e `EFCore.NamingConventions` 10.0.1 (D-008, D-009).
- `dotnet-ef` 10.0.14, instalado globalmente (D-013).
- User Secrets com a chave `ConnectionStrings:Default` (D-012).
- `Models/Packages/Package.cs` (entidade) e `Models/Packages/PackageStatus.cs` (enum), `Data/AppDbContext.cs` com configuração no `OnModelCreating` (D-010) e registro no `Program.cs` com `UseNpgsql` e `UseSnakeCaseNamingConvention`.
- Modelo atual: `Id`, `Apartment` (máx. 20), `RecipientName` (máx. 200), `ReceivedAtUtc`, `Status` (`Pending`, `Delivered`, `Cancelled`, gravado como texto, máx. 20).
- Migração `InitialCreate`: cria a tabela `packages` (`id`, `apartment`, `recipient_name`, `received_at_utc`, `status`; chave `pk_packages`), revisada antes de aplicar.
- Passo 2.6: bloco temporário no `Program.cs` que cria um escopo, chama `CanConnectAsync()` e `Packages.CountAsync()`; executado em `Development` e removido em seguida.
- Comparação do modelo e da estrutura com o `PROMPT.md` (02/11/2026): sem contradição. Campos adiados registrados em D-015.

## 3. Arquivos criados e alterados

Caminhos relativos à raiz do repositório.

- Novos: `CondoPackages.Web/Models/Packages/Package.cs`, `CondoPackages.Web/Models/Packages/PackageStatus.cs`, `CondoPackages.Web/Data/AppDbContext.cs`, `CondoPackages.Web/Migrations/*_InitialCreate.cs`, `*_InitialCreate.Designer.cs`, `AppDbContextModelSnapshot.cs`.
- Alterados: `CondoPackages.Web/Program.cs`, `CondoPackages.Web/CondoPackages.Web.csproj` (pacotes e `UserSecretsId`).
- Documentação: `README.md`, `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/ARCHITECTURE.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md`; novo `docs/checkpoints/STEP-02.md`.
- Fora do repositório, por desenho: `secrets.json` do User Secrets.

## 4. Decisões tomadas

D-008 a D-015 em [`../DECISIONS.md`](../DECISIONS.md): provedor Npgsql 10.x; snake_case (antes da primeira migração); configuração inline; PostgreSQL em Docker com `postgres` só em desenvolvimento; chave `ConnectionStrings:Default` no User Secrets; `dotnet-ef` global; commits em pt-BR; modelo inicial de `Package`.

Revisões em 02/11/2026: **D-003** (`src/` e `tests/` são pastas de solução; os projetos ficam na raiz do disco; documentação corrigida) e **D-015** (modelo comparado com o prompt; campos adiados registrados).

## 5. Comandos fornecidos e estado

| Comando | Estado |
| --- | --- |
| `dotnet add package` (Npgsql, EF Core Design, EFCore.NamingConventions) | Feito (relato); log de build compartilhado após os dois primeiros |
| `dotnet ef --version` | 10.0.14 (informado) |
| `dotnet user-secrets init` / `set` | Feito (relato) |
| `dotnet build` | OK (relato) |
| `dotnet ef migrations add InitialCreate` | OK (conteúdo colado e revisado) |
| `dotnet ef database update` | OK (relato; tabela vista no DBeaver; saída não colada) |
| `dotnet run --project CondoPackages.Web` (Passo 2.6) | OK (relato; saída não colada) |
| `dotnet ef migrations has-pending-model-changes --project CondoPackages.Web` | OK (**saída colada**: nenhuma mudança pendente no modelo) |
| `git commit` do Passo 2.4 | Feito (relato; mensagem real não informada) |
| `git commit` da migração e da documentação | Não informado |

## 6. Testes fornecidos e resultados confirmados

- Nenhum teste novo. O projeto de testes compila sem erros (log). `dotnet test` não foi reexecutado e informado nesta etapa.

## 7. Problemas conhecidos ou pendências

Nenhuma bloqueia a Etapa 3.

- Versão do PostgreSQL (imagem Docker) não informada.
- Commits da migração e da documentação não informados; push ao GitHub não confirmado.
- Arquivos soltos de NUnit no projeto de testes (herdado da Etapa 1; não investigado).
- Senha de desenvolvimento reaproveitada de projeto antigo e compartilhada em conversa: não reutilizar fora do ambiente local (D-011).
- `Npgsql` e `Design` com versão exata (`[10.0.3]`): alinhar ao adicionar o Identity.
- Pontos de atenção para etapas futuras: usar `DateTime.UtcNow` ao preencher `ReceivedAtUtc` (o Npgsql rejeita `DateTime` não UTC em `timestamp with time zone`); definir o token de concorrência na Etapa 6; criar índices na Etapa 5.

## 8. Critérios de conclusão e estado real

| Critério | Estado |
| --- | --- |
| As migrações funcionam | ✅ Confirmado (relato; tabela vista no DBeaver; modelo e migração sincronizados, saída colada) |
| A aplicação acessa o banco local | ✅ Confirmado por relato (Passo 2.6; saída não colada) |
| Documentação atualizada | ✅ Fornecida; **precisa ser salva e commitada** |

## 9. Próxima etapa sugerida

**Etapa 3 — Identity e autorização:** integrar o ASP.NET Core Identity, login e logout, papéis `Operator` e `Admin`, sem cadastro público, criação segura do primeiro administrador, em passos pequenos.

## 10. Para continuar em uma conversa nova

Enviar o `PROMPT.md`, `docs/HANDOFF.md`, este checkpoint, `docs/PROGRESS.md`, `docs/ROADMAP.md`, `CondoPackages.Web/CondoPackages.Web.csproj`, `CondoPackages.Web/Program.cs`, `CondoPackages.Web/Data/AppDbContext.cs` e a saída de `ls` na raiz. Ver `docs/HANDOFF.md`, seção 12.
