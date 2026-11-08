# Progresso

Este arquivo registra o progresso **real**. Os itens "confirmados" foram **relatados pelo responsável** (sem a saída
completa dos comandos colada na conversa), salvo quando indicado que a saída ou o conteúdo foi colado.

_Última atualização: 08/11/2026_

## Etapas concluídas e confirmadas

- **Etapa 1 — Fundação do projeto** (confirmada em 01/11/2026).
- **Etapa 2 — PostgreSQL e EF Core** (confirmada em 02/11/2026).
- **Etapa 3 — Identity e autorização** (confirmada em 04/11/2026).

## Etapa atual

**Etapa 4 — Cadastro de encomendas: aguardando validação do responsável.** O critério ("um usuário autorizado registra
uma encomenda válida") foi atendido por relato. Os **testes automatizados foram adiados** por decisão do responsável
(D-021). A Etapa 5 ainda **não foi iniciada**.

## Situação dos itens da Etapa 4

| Item | Fornecido | Confirmado pelo responsável / evidência |
| --- | --- | --- |
| 4.1 Comparação com o prompt; campos, limites e 6 decisões de desenho | Sim (D-020) | Sim — aprovado na conversa |
| 4.2 `Package` e `AppDbContext` atualizados | Sim | Sim — relato. O `AppDbContext` que estava no disco **divergia** do aprovado (faltavam `HasMaxLength` e `Restrict`); corrigido |
| 4.2 Migração `AddPackageRegistrationFields` | Sim | A 1ª geração (**conteúdo colado**) foi **recusada**: `Cascade`, sem `maxLength`, `defaultValue: ""`. Removida antes de aplicar e regenerada. Versão final aplicada por relato; **conteúdo final não colado** |
| Tabela `packages` vazia antes da migração | Consulta fornecida | Sim — relato |
| 4.3 `CreatePackageViewModel` e `PackagesController` | Sim | Sim — build relatado. A action `GET` estava nomeada `Index` (print do Rider) e foi corrigida para `Create` |
| 4.3 `has-pending-model-changes` | Comando fornecido | **Não informado** |
| 4.4 View `Create`; validações; conferência no banco | Sim | Sim — relato ("as validações funcionaram e confirmei no banco") |
| 4.4b Link no menu e textos em pt-BR | Sim | Sim — relato ("deu certo"); saída não colada |
| Anônimo redirecionado ao login na nova rota; menu em tela estreita | Instrução fornecida | **Não informado individualmente** |
| Acesso de um usuário `Operator` | — | **Não exercitável** até a Etapa 8 |
| 4.5 Testes automatizados | Parcialmente fornecidos | **Removidos pelo responsável (D-021)** |
| Commit do código da etapa | Sugestão no final deste arquivo | Não informado |
| Commit da documentação de fechamento | Sugestão no final deste arquivo | Não informado |

## Observações

- **Limites duplicados** entre `CreatePackageViewModel` e `OnModelCreating` (a classe `PackageLimits` foi descartada).
- **Record posicional e MVC:** se o ViewModel for posicional, os atributos de validação ficam nos parâmetros do
  construtor, nunca em `[property: ...]`. Registrado no D-020.
- **Dado de teste** no banco de desenvolvimento (por exemplo, apartamento `101`), que pode ser apagado.
- **Postgres de desenvolvimento:** **18.6** (Alpine, em Docker). Resolve a pendência "versão não registrada".
- **Melhoria planejada (D-022, Proposta):** dropdown de apartamentos, 37 opções, validação no servidor, sem migração.
- A autorização continua **por papéis**; `Admin` não recebe o papel `Operator` (D-019).

## Arquivos criados ou alterados na Etapa 4

Caminhos relativos à raiz do repositório.

- Novos: `CondoPackages.Web/Models/Packages/CreatePackageViewModel.cs`,
  `CondoPackages.Web/Controllers/PackagesController.cs`, `CondoPackages.Web/Views/Packages/Create.cshtml`,
  `CondoPackages.Web/Migrations/<data>_AddPackageRegistrationFields.cs` e `.Designer.cs`,
  `docs/checkpoints/STEP-04.md`.
- Alterados: `CondoPackages.Web/Models/Packages/Package.cs`, `CondoPackages.Web/Data/AppDbContext.cs`,
  `CondoPackages.Web/Views/Shared/_Layout.cshtml`, `CondoPackages.Web/Migrations/AppDbContextModelSnapshot.cs`,
  `docs/DECISIONS.md`, `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/HANDOFF.md`.
- Projeto de testes: testes removidos; **conferir** o `.csproj` (`NSubstitute` 6.2.0 e `Testcontainers.PostgreSql`
  4.16.0 podem ter ficado sem uso).
- A atualizar pelo responsável (não enviados): `README.md`, `docs/ARCHITECTURE.md`.

## Comandos executados e resultados compartilhados

- `dotnet ef migrations add AddPackageRegistrationFields` — 1ª geração **colada e recusada**; regerada (relato).
- `dotnet ef database update` — OK (relato).
- `dotnet build` — OK (relato).
- `dotnet run --project CondoPackages.Web` — 404 em `/Packages/Create` por causa da action `Index` (print colado);
  corrigido e OK (relato).
- `dotnet test` (08/11/2026) — **saída colada:** 19 testes do ViewModel, 7 passaram e 12 falharam. Causa: record
  posicional com atributos nos parâmetros do construtor, que o `Validator.TryValidateObject` não lê. Testes removidos.
- `docker`: funcional (relato); `SELECT version()` do banco de desenvolvimento: PostgreSQL 18.6 (**saída colada**).

## Testes executados e resultados informados

- **Nenhum teste automatizado permanece no repositório** (D-021).
- Verificações manuais (relato): formulário vazio, limite de 20 caracteres, cadastro válido com `Trim`, opcionais
  `NULL`, `Status` `Pending`, usuário correto na FK, sem reenvio no F5, link no menu.

## Problemas pendentes (não bloqueiam)

- **Testes automatizados da Etapa 4 (D-021):** retomar, de preferência no início da Etapa 6 e, no mais tardar, antes da
  Etapa 9. Estratégia de banco de teste ainda a decidir (o provedor InMemory não cobre FK, limites de coluna nem
  migrações).
- **Melhoria dos apartamentos (D-022):** aguarda aprovação; rótulo da cobertura a confirmar.
- Pacotes `Npgsql`, `Design` e `Identity` com versão exata `[10.0.3]`: atualizar os três juntos antes da Etapa 9.
- Bootstrap exige migrações aplicadas antes da primeira execução; cuidado com testes de integração que subam o host
  (Etapa 9); procedimento de produção na Etapa 10.
- Sem política global de autorização nem `AutoValidateAntiforgeryToken` (Etapa 9); forwarded headers no Render
  (Etapa 10); `AddDefaultTokenProviders()` se a Etapa 8 precisar de tokens.
- Acesso do `Operator`, bloqueio por tentativas e logout isolados: não exercitados individualmente (Etapas 8 e 9).
- Página `Privacy` do template ainda em inglês e sem conteúdo real.
- Preferência por `IEntityTypeConfiguration<T>` registrada; reavaliar na Etapa 7.
- Possível service para as regras de entrega e cancelamento: avaliar entre as Etapas 6 e 7.
- Em aberto (futuro): retenção de dados/LGPD, fuso horário do condomínio, backup e plano de hospedagem.
- Pendências herdadas: recomendação de salvar o `PROMPT.md` em `docs/PROMPT.md`.

## Próxima ação

1. Salvar os documentos atualizados e commitar. Sugestões de mensagens:
   - código: `feat: adiciona cadastro de encomendas (modelo, migração, controller, view e menu)`
   - limpeza dos testes: `chore: remove testes provisórios da Etapa 4`
   - documentação: `docs: registra a Etapa 4 e atualiza a documentação`
2. Ajustar o `README.md` e o `ARCHITECTURE.md` (ver `docs/checkpoints/STEP-04.md`, seção 7).
3. **Confirmar (ou não) a Etapa 4**; se confirmar, trocar o estado para `Concluída` no `ROADMAP.md`, `PROGRESS.md`,
   `HANDOFF.md` e `STEP-04.md`.
4. Decidir o próximo passo (melhoria dos apartamentos ou Etapa 5) e seguir `docs/HANDOFF.md`, seção 12.
