# Checkpoint — Etapa 2: PostgreSQL e EF Core

**Estado:** 🟡 Em andamento — Passos 2.1 a 2.5 feitos (por relato e evidências abaixo); **Passo 2.6 pendente**. Atualizado em 02/11/2026.

## 1. Objetivo da etapa

Acesso ao PostgreSQL local, segredos de desenvolvimento, `DbContext`, primeiras entidades e migrações. **Critério:** a aplicação acessa o banco local e as migrações funcionam.

## 2. O que foi implementado ou proposto

- PostgreSQL em Docker (`localhost:5432`) com o banco `condopackages_dev` e o usuário `postgres` (D-011).
- Pacotes: `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3 (EF Core 10.0.4), `Microsoft.EntityFrameworkCore.Design` e `EFCore.NamingConventions` (D-008, D-009).
- `dotnet-ef` 10.0.14, instalado globalmente (D-013).
- User Secrets com a chave `ConnectionStrings:Default` (D-012).
- `Models/Package.cs` (entidade e enum `PackageStatus`), `Data/AppDbContext.cs` com configuração no `OnModelCreating` (D-010), registro no `Program.cs` com `UseNpgsql` e `UseSnakeCaseNamingConvention`.
- Migração `InitialCreate`: cria a tabela `packages` (`id`, `apartment`, `recipient_name`, `received_at_utc`, `status`; chave `pk_packages`), revisada antes de aplicar.
- Proposto e **não** executado: Passo 2.6 (ver seção 7).

## 3. Arquivos criados e alterados

- Novos (relativos ao projeto Web): `Models/Package.cs`, `Data/AppDbContext.cs`, `Migrations/*_InitialCreate.cs`, `Migrations/*_InitialCreate.Designer.cs`, `Migrations/AppDbContextModelSnapshot.cs`.
- Alterados: `Program.cs`, `CondoPackages.Web.csproj` (pacotes e `UserSecretsId`).
- Documentação atualizada: `README.md`, `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/ARCHITECTURE.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md`; novo `docs/checkpoints/STEP-02.md`.
- Fora do repositório, por desenho: `secrets.json` do User Secrets.

## 4. Decisões tomadas

D-008 a D-015 em [`../DECISIONS.md`](../DECISIONS.md): provedor Npgsql 10.x; snake_case (antes da primeira migração); configuração inline; PostgreSQL em Docker com `postgres` só em desenvolvimento; chave `ConnectionStrings:Default` no User Secrets; `dotnet-ef` global; commits em pt-BR; modelo inicial de `Package` (provisório).

## 5. Comandos fornecidos e estado

| Comando | Estado |
| --- | --- |
| `dotnet add package` (Npgsql, EF Core Design, EFCore.NamingConventions) | Feito (relato); log de build compartilhado após os dois primeiros |
| `dotnet ef --version` | 10.0.14 (informado) |
| `dotnet user-secrets init` / `set` | Feito (relato) |
| `dotnet build` | OK (log: 0 erros, 0 avisos; reconfirmado por relato após o Passo 2.4) |
| `dotnet ef migrations add InitialCreate` | OK (conteúdo colado e revisado) |
| `dotnet ef database update` | OK (relato; tabela vista no DBeaver; saída não colada) |
| `\dt` e `\d packages` no `psql` | Não colados (a verificação foi feita no DBeaver) |
| Validação pela aplicação (Passo 2.6) | **Não executado** |
| `git commit` do Passo 2.4 | Feito (relato; mensagem real não informada) |
| `git commit` da migração e da documentação | Não informado |

## 6. Testes fornecidos e resultados confirmados

- Nenhum teste novo. O projeto de testes compila sem erros (log). `dotnet test` não foi reexecutado e informado nesta etapa.

## 7. Problemas conhecidos ou pendências

- **Passo 2.6:** adicionar, **temporariamente**, logo após `var app = builder.Build();`, um bloco que cria um escopo, obtém o `AppDbContext`, imprime `CanConnectAsync()` e `Packages.CountAsync()`; rodar no ambiente `Development` e esperar `True` e `0`; **remover o bloco** e não commitá-lo.
- **Divergência `src/` versus raiz:** ver `PROGRESS.md` e D-003.
- **`PROMPT.md` não enviado:** modelo de `Package` e estrutura de configuração (D-010, D-015) sem comparação com o prompt.
- Versões do `EFCore.NamingConventions`, do `Microsoft.EntityFrameworkCore.Design` e do PostgreSQL (imagem Docker) não registradas.
- Senha de desenvolvimento reaproveitada de projeto antigo e compartilhada em conversa: não reutilizar fora do ambiente local (D-011).
- Herdados da Etapa 1: arquivos soltos de NUnit (não investigados) e push ao GitHub não confirmado.

## 8. Critérios de conclusão e estado real

| Critério | Estado |
| --- | --- |
| As migrações funcionam | ✅ Confirmado (relato; tabela vista no DBeaver) |
| A aplicação acessa o banco local | ⏳ Pendente — o Passo 2.6 ainda não foi executado (o `dotnet ef` acessou o banco, mas a aplicação em execução ainda não) |
| Documentação atualizada | ✅ Fornecida; **precisa ser salva e commitada** |

## 9. Próxima etapa sugerida

Concluir o Passo 2.6 e a verificação da estrutura de pastas; depois, com a sua confirmação, marcar a Etapa 2 como `Concluída`. A seguir: **Etapa 3 — Identity e autorização.**

## 10. Para continuar em uma conversa nova

Enviar o `PROMPT.md`, `docs/HANDOFF.md`, este checkpoint, `docs/PROGRESS.md`, `docs/ROADMAP.md`, o `.csproj` do projeto Web, o `Program.cs` e a saída de `ls` na raiz do repositório. Ver `docs/HANDOFF.md`, seção 12.
