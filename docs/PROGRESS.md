# Progresso

Este arquivo registra o progresso **real**. Os itens "confirmados" foram **relatados pelo responsável** (sem a saída
completa dos comandos colada na conversa), salvo quando indicado que a saída ou o conteúdo foi colado.

_Última atualização: 12/11/2026_

## Etapas concluídas e confirmadas

- **Etapa 1 — Fundação do projeto** (confirmada em 01/11/2026).
- **Etapa 2 — PostgreSQL e EF Core** (confirmada em 02/11/2026).
- **Etapa 3 — Identity e autorização** (confirmada em 04/11/2026).
- **Etapa 4 — Cadastro de encomendas** (confirmada em 08/11/2026; testes automatizados adiados, D-021).
- **Etapa 5 — Listagem, pesquisa e filtros** (confirmada em 12/11/2026, em grande parte por relato; ver
  `checkpoints/STEP-05.md`).

## Etapa atual

**Etapa 6 — Entrega e cancelamento: ainda não iniciada.** Começar pelo passo 6.1 (decisões), numa conversa nova, conforme
`docs/HANDOFF.md`, seções 11 e 12.

## Etapa 5 — situação dos itens

| Item | Fornecido | Confirmado pelo responsável / evidência |
| --- | --- | --- |
| 5.1 `PagedResponseOffSet<T>` | Sim | Sim — relato (10/11). Guarda corrigida em 11/11 (a linha duplicada de `pageSize` passou a validar `pageNumber`) |
| 5.2 Correções (view `Create`, `Add`, `DbSet`, ViewModel) | Sim | Relato. O controller enviado em 11/11 ainda mostrava `CreatePackageViewModel` e `AddRange`; o `grep` pelos nomes de ViewModel não retornou nada (**não esclarecido**) |
| 5.3 Tipos da listagem | Sim | Sim — `dotnet build` com saída colada (09/11) |
| 5.4 `Index` com paginação no banco e view mínima | Sim | Relato (10/11). **SQL do console não informado** |
| Migração `AddPackageRegistrationFields` refeita | Sim | Conteúdo colado e revisado (09/11); consulta a `information_schema.columns` colada antes da correção |
| Migração `RenamePackagesTableToDeliveries` (10/11) | — | Aplicada: `information_schema.tables` (saída colada, 11/11) lista `deliveries` e não `packages`. **Conteúdo não revisado nesta conversa** |
| `has-pending-model-changes` (11/11) | Sim | **Saída colada:** sem mudanças pendentes |
| 5.5a Consulta com filtros (`ApplyFilter`, `CondominiumTime`) | Sim | Relato ("deu bom"); **sem saída das URLs de teste e sem SQL do console** |
| 5.5b `Index.cshtml` com formulário e links com filtros | Sim | Relato ("deu bom"). O assistente renderizou a view num app MVC mínimo (não é o projeto) |
| 5.6 Destino do redirect | — | Decisão: continua voltando ao `Create` |
| 5.7 Índices | — | Decisão: adiados |
| 5.7 Limpeza dos 45 registros de teste | Comando fornecido | **Autorizada; execução não confirmada:** `DELETE FROM deliveries WHERE recipient_name LIKE 'Teste %';` |
| Link "Encomendas" no menu | Sim (10/11) | **Aplicação não confirmada** |
| Commit do código da Etapa 5 | Sugestão | Execução não confirmada explicitamente |
| Commit da documentação de fechamento | Sugestão no final deste arquivo | Não informado |

**Arquivos da Etapa 5:** ver `docs/checkpoints/STEP-05.md`, seção 3. A atualizar pelo responsável (não enviados):
`README.md`, `docs/ARCHITECTURE.md`.

**Testes da Etapa 5:** nenhum automatizado (D-021). Manuais, por relato: listagem, filtros e tela. Bancada do assistente
(app MVC mínimo e console, **não** o projeto): fuso, bordas de data e renderização da view.

# Histórico da Etapa 4 (nomes da época: `Package`, anteriores ao D-023)

## Etapa 4 — situação dos itens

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

## Etapa 4 — observações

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

## Etapa 4 — comandos executados e resultados compartilhados

- `dotnet ef migrations add AddPackageRegistrationFields` — 1ª geração **colada e recusada**; regerada (relato).
- `dotnet ef database update` — OK (relato).
- `dotnet build` — OK (relato).
- `dotnet run --project CondoPackages.Web` — 404 em `/Packages/Create` por causa da action `Index` (print colado);
  corrigido e OK (relato).
- `dotnet test` (08/11/2026) — **saída colada:** 19 testes do ViewModel, 7 passaram e 12 falharam. Causa: record
  posicional com atributos nos parâmetros do construtor, que o `Validator.TryValidateObject` não lê. Testes removidos.
- `docker`: funcional (relato); `SELECT version()` do banco de desenvolvimento: PostgreSQL 18.6 (**saída colada**).

## Etapa 4 — testes executados e resultados informados

- **Nenhum teste automatizado permanece no repositório** (D-021).
- Verificações manuais (relato): formulário vazio, limite de 20 caracteres, cadastro válido com `Trim`, opcionais
  `NULL`, `Status` `Pending`, usuário correto na FK, sem reenvio no F5, link no menu.

## Problemas pendentes (não bloqueiam)

- **A esclarecer no início da Etapa 6:** (1) o `DeliveriesController` enviado em 11/11 usava `CreatePackageViewModel` e
  `AddRange`, e o `grep` pelos nomes de ViewModel não retornou nada — conferir com
  `grep -n "ViewModel" CondoPackages.Web/Controllers/DeliveriesController.cs`; (2) aplicação do link "Encomendas" no menu;
  (3) execução do `DELETE` dos dados de teste; (4) conteúdo da migração `RenamePackagesTableToDeliveries`
  (`dotnet ef migrations script AddPackageRegistrationFields RenamePackagesTableToDeliveries --project CondoPackages.Web`).
- **Testes automatizados (D-021):** retomar **no início da Etapa 6** (transições de estado e concorrência pedem
  PostgreSQL real; o provedor InMemory não cobre FK, limites de coluna, migrações nem concorrência). Estratégia a decidir.
- **Índices da listagem:** adiados; reavaliar com `EXPLAIN` se o volume crescer (a busca `ILIKE '%texto%'` não usa um
  índice B-tree comum).
- **Fuso do condomínio:** fixo em `CondominiumTime` (`America/Sao_Paulo`); tornar configurável se necessário; garantir
  `tzdata` na produção (Etapa 10).
- **Nome do tipo de paginação:** o código usa `PagedResponseOffSet`; renomear para `Offset` é opcional (commit próprio).
- Pacotes `Npgsql`, `Design` e `Identity` com versão exata `[10.0.3]`: atualizar os três juntos antes da Etapa 9.
- Bootstrap exige migrações aplicadas antes da primeira execução; cuidado com testes de integração que subam o host
  (Etapa 9); procedimento de produção na Etapa 10.
- Sem política global de autorização nem `AutoValidateAntiforgeryToken` (Etapa 9); forwarded headers no Render
  (Etapa 10); `AddDefaultTokenProviders()` se a Etapa 8 precisar de tokens.
- Acesso do `Operator`, bloqueio por tentativas e logout isolados: não exercitados individualmente (Etapas 8 e 9). Hoje só
  existe o administrador; **cada porteiro precisa de conta própria** para o rastreio por usuário fazer sentido (Etapa 8).
- Página `Privacy` do template ainda em inglês e sem conteúdo real.
- Preferência por `IEntityTypeConfiguration<T>` registrada; reavaliar na Etapa 7.
- Possível service para as regras de entrega e cancelamento: **avaliar no início da Etapa 6** (classe concreta, sem
  interface). A auditoria da Etapa 7 precisa ser gravada na mesma transação da operação.
- A listagem não mostra "registrado por"; avaliar a propriedade de navegação nas Etapas 6 e 7.
- Em aberto (futuro): retenção de dados/LGPD, backup e plano de hospedagem.
- Pendência herdada: salvar o `PROMPT.md` em `docs/PROMPT.md`; conferir pacotes sem uso no `.csproj` de testes.

## Próxima ação

1. Salvar os documentos atualizados e commitar. Sugestão de mensagem:
   - documentação: `docs: fecha a Etapa 5 e atualiza a documentação (tabela deliveries, D-024 e próxima etapa)`
2. Executar o `DELETE` dos dados de teste (autorizado) e conferir o link "Encomendas" no menu.
3. Ajustar o `README.md` e o `ARCHITECTURE.md` (ver `docs/checkpoints/STEP-05.md`, seção 3).
4. Abrir uma **conversa nova** e seguir `docs/HANDOFF.md`, seção 12: Etapa 6, passo 6.1 (decisões).
