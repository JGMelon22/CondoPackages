# Checkpoint — Etapa 5: Listagem, pesquisa e filtros

**Estado:** ✅ **Concluída** — confirmada pelo responsável em **12/11/2026**, em grande parte **por relato** (as seções 5
e 6 dizem o que tem saída colada e o que não tem). Este arquivo **substitui** o checkpoint parcial de 10/11/2026.

## 1. Objetivo da etapa

Conforme o PROMPT: listar encomendas, pesquisar por apartamento e destinatário, filtrar por status e período, paginar no
banco de dados e melhorar as mensagens de estado vazio e de validação. **Ajuste do responsável (09/11/2026):** a listagem
mostra **todos os status** por padrão, com filtro por status (a "listagem de pendentes" do PROMPT passa a ser o filtro).

## 2. O que foi implementado

- **Passo 1 — `PagedResponseOffSet<T>`:** record de paginação por offset (tipo do responsável), com guardas no construtor,
  `TotalPages`, `HasPreviousPage` e `HasNextPage`. **O nome no código é `PagedResponseOffSet`** (S maiúsculo); os
  documentos passaram a seguir o código.
- **Passo 2 — correções:** label e `span` de validação do apartamento restaurados na view `Create`; `Add` no lugar de
  `AddRange`; `DbSet<Delivery> Deliveries`; `CreatePackageViewModel` renomeado para `CreateDeliveryViewModel` _(ver a
  pendência sobre o `grep` vazio, seção 7)_.
- **Passo 3 — tipos da listagem:** `DeliveryStatusExtensions.ToLabel()` (Pendente, Entregue, Cancelada),
  `DeliveryListFilter` (classe com `set`: `Search`, `Status`, `From`, `To`, `Page`), `DeliveryListItem` e
  `DeliveryListViewModel` (records `init` com `required`).
- **Passo 4 — `Index`:** `AsNoTracking`, contagem, página normalizada com `Math.Clamp`, ordem por `ReceivedAtUtc` e `Id`
  decrescentes, `Skip((página - 1) * 20)`/`Take(20)` e projeção sem `Description`.
- **Passo 5a — consulta com filtros (11/11/2026):** `ApplyFilter` (método privado `static` que recebe e devolve
  `IQueryable<Delivery>`): busca única com `EF.Functions.ILike` em `Apartment` **ou** `RecipientName` ("contém"; só `Trim`;
  `%`, `_` e `\` escapados); filtro de `Status`; período em **dias do horário de Brasília** (`America/Sao_Paulo`),
  convertido para UTC por `CondominiumTime.StartOfDayUtc`: `ReceivedAtUtc >= início do dia "de"` e
  `ReceivedAtUtc < início do dia seguinte a "até"` (as duas pontas inclusivas). `From` maior que `To` ignora o período e
  registra um erro do formulário. Correção da guarda do `PagedResponseOffSet` (a linha duplicada de `pageSize`
  passou a validar `pageNumber`).
- **Passo 5b — tela (12/11/2026):** `Index.cshtml` com formulário **GET** (`search`, `status` com "Todos os status", `from`,
  `to`; botões Filtrar e Limpar); links "Anterior/Próxima" **preservando os filtros**; alertas de período inválido e de
  valor ignorado (em português); dois estados vazios ("Nenhuma encomenda registrada ainda" × "Nenhuma encomenda
  encontrada com esses filtros", com link para limpar); coluna "Recebida em (Brasília)" via `CondominiumTime.ToLocal`.
- **Passo 6 — decisão:** o redirect após o cadastro **continua voltando ao `Create`** (registro em sequência). Sem
  alteração de código.
- **Passo 7 — decisões:** **índices adiados** (a busca `ILIKE '%texto%'` não usa um índice B-tree comum e o volume é
  baixo; reavaliar com `EXPLAIN`); **limpeza dos 45 registros de teste autorizada**, com execução pelo responsável
  (**não confirmada**): `DELETE FROM deliveries WHERE recipient_name LIKE 'Teste %';`.
- **Menu:** link "Encomendas" (para `Deliveries/Index`) entregue em 10/11/2026 — **confirmar que foi aplicado**.
- **Fora do escopo da etapa, mas feito durante ela:** migração `AddPackageRegistrationFields` **refeita** (a original tinha
  o `Up()` vazio) e migração `RenamePackagesTableToDeliveries` (10/11/2026), que renomeou a tabela para `deliveries`
  (ver "Correção do D-023" em `DECISIONS.md`).

## 3. Arquivos criados e alterados

Caminhos relativos a `CondoPackages.Web/`.

- **Novos:** `Models/Paging/PagedResponseOffSet.cs`, `Models/Deliveries/DeliveryStatusExtensions.cs`,
  `DeliveryListFilter.cs`, `DeliveryListItem.cs`, `DeliveryListViewModel.cs`, `CondominiumTime.cs`,
  `CreateDeliveryViewModel.cs` (renomeado), `Views/Deliveries/Index.cshtml`, a migração refeita
  `Migrations/<data>_AddPackageRegistrationFields.cs`/`.Designer.cs` e
  `Migrations/20261110223256_RenamePackagesTableToDeliveries.cs`/`.Designer.cs`.
- **Alterados:** `Controllers/DeliveriesController.cs`, `Data/AppDbContext.cs`, `Views/Deliveries/Create.cshtml`,
  `Views/Shared/_Layout.cshtml`, `Migrations/AppDbContextModelSnapshot.cs`, `docs/DECISIONS.md`, `docs/HANDOFF.md`,
  `docs/ROADMAP.md`, `docs/PROGRESS.md`.
- **Não enviados ao assistente (a atualizar pelo responsável):** `README.md`, `docs/ARCHITECTURE.md`.

## 4. Decisões tomadas

- **D-023** — renomeação `Package` → `Delivery`; **corrigido em 12/11/2026:** a tabela **é `deliveries`** (havia
  migração de renomeação).
- **D-024** — listagem: **Fixada em 12/11/2026** (itens 3 a 7 aprovados) e **revisada** com os itens 9 a 17 (busca única,
  período em horário de Brasília, exibição, validação, estados vazios, redirect, índices adiados, guarda, nome do tipo).
- Revisões anteriores da etapa: "Correção da migração `AddPackageRegistrationFields`" e "Correção do D-022 — faixa de
  andares".

## 5. Comandos fornecidos e estado

| Comando / ação | Estado |
| --- | --- |
| `dotnet build` | OK, **saída colada** em 09/11 e em 11/11/2026 (projetos Web e Tests); OK por relato depois do 5a e do 5b |
| `grep -n "ToTable"` no `AppDbContext.cs` | **Saída colada:** `e.ToTable("deliveries")` |
| `dotnet ef migrations has-pending-model-changes` | **Saída colada (11/11):** "No changes have been made to the model since the last migration." (compara com o _snapshot_; não prova nada sobre o banco) |
| `grep` por `RenameTable`/`"packages"`/`"deliveries"` em `Migrations/` | **Saída colada (11/11):** 4 migrações; `RenameTable` de `packages` para `deliveries` em `20261110223256_RenamePackagesTableToDeliveries` |
| Consulta a `information_schema.tables` | **Saída colada (11/11):** lista com `deliveries` e **sem** `packages` |
| `dotnet ef migrations list`, `migrations script`, consulta a `information_schema.columns` (10/11) | **Saídas coladas**, anteriores à migração de renomeação |
| `INSERT` de 45 registros de teste | Feito (relato); `count(*)` = 45 informado |
| `grep -rnE "CreatePackageViewModel\|CreateDeliveryViewModel"` | Relato: **sem saída**. **Não esclarecido** (ver seção 7) |
| URLs de teste do passo 5a (busca, status, período, bordas) e SQL do console | Relato: "deu bom". **Sem saída e SQL do console não informado** |
| Tela do passo 5b no navegador | Relato: "deu bom" |
| Commit do código da Etapa 5 | Sugerido; execução não confirmada explicitamente |

**Bancada do assistente (não é o projeto):** (a) o `CondominiumTime` num console .NET 8 no Linux com `tzdata`: 09/11 começa
às 03:00 UTC; 23:30 de Brasília do dia 09 é 02:30 UTC do dia 10; `2018-11-04` **sem** a guarda lança `ArgumentException`
e `DateOnly.MaxValue.AddDays(1)` estoura; (b) a `Index.cshtml` renderizada num app MVC mínimo com controller em memória:
filtros preservados nos links, valores pré-preenchidos, alertas e estados vazios corretos, sem erro 500 nas datas de
borda. Nada disso substitui a execução no projeto real; o controller real (EF Core + Npgsql) **não** foi compilado pelo
assistente.

## 6. Testes

- **Automatizados:** nenhum no repositório (D-021, adiados).
- **Manuais (relato):** listagem e paginação; filtros do passo 5a; tela do passo 5b.
- **Não informados individualmente:** cada URL de teste do 5a, o SQL gerado (`ILIKE ... ESCAPE`, `received_at_utc >=`,
  `LIMIT 20 OFFSET 20`), o redirecionamento do anônimo em `/Deliveries`, a tela em largura estreita.

## 7. Problemas conhecidos, lições e pendências

- **Pendências a esclarecer (início da Etapa 6):**
  - **`DeliveriesController` e ViewModel:** o arquivo enviado ao assistente em 11/11/2026 ainda usava
    `CreatePackageViewModel` e `AddRange` (contra o passo 2 e o D-023), e o `grep` pelos dois nomes de ViewModel
    **não retornou nada** (relato). O build passa. O nome real do ViewModel do `Create` **não foi confirmado**. Conferir
    com `grep -n "ViewModel" CondoPackages.Web/Controllers/DeliveriesController.cs`.
  - **Menu:** confirmar o link "Encomendas".
  - **Dados de teste:** executar o `DELETE` (seção 2, passo 7).
  - **Conteúdo da migração `RenamePackagesTableToDeliveries`:** não foi colado nesta conversa; conferir com
    `dotnet ef migrations script AddPackageRegistrationFields RenamePackagesTableToDeliveries --project CondoPackages.Web`.
  - **Evidência do SQL:** colar uma vez o SQL de uma requisição filtrada, se quiser transformar o relato em evidência.
- **Nome do tipo:** o código usa `PagedResponseOffSet`; renomear para `PagedResponseOffset` (Shift+F6 no Rider) é opcional e
  deve ir num commit próprio.
- **Fuso do condomínio:** fixo em `CondominiumTime` (`America/Sao_Paulo`, UTC−3, sem horário de verão desde 2019).
  Tornar configurável se necessário. **Etapa 10:** garantir o banco de fusos (`tzdata`) no ambiente de produção.
- **"Registrado por":** a listagem não mostra quem registrou; avaliar a propriedade de navegação nas Etapas 6 e 7.
- **Lição 1 — migração vazia:** `has-pending-model-changes` compara código com _snapshot_, não com o banco; conferir o
  conteúdo (`migrations script`) e as colunas (`information_schema`); nunca apagar migração à mão.
- **Lição 2 — guardas do construtor:** validar o **parâmetro** (`pageNumber`), não a propriedade (`PageNumber`); e
  desconfiar de duas linhas idênticas seguidas (a guarda de `pageNumber` tinha virado uma cópia da de `pageSize`).
- **Lição 3 — `git status` vazio:** pastas ignoradas não aparecem; evitar pastas chamadas `Packages` (D-023).
- **Lição 4 — trecho parcial:** o trecho do `<select>` levou à perda do label e do `span` de validação; entregar o bloco
  completo.
- **Lição 5 — nome da tabela:** vem do nome do `DbSet` ou do `ToTable`, não da classe.
- **Lição 6 — documento não é estado real:** o D-023, o HANDOFF e o checkpoint parcial diziam que a tabela continuava
  `packages`, mas o banco já tinha `deliveries`. Conferir com `information_schema.tables` e a pasta `Migrations/`.
- **Lição 7 — datas e fuso:** `timestamptz` exige `DateTime` com `Kind = Utc`; filtrar por intervalo semiaberto
  (`>=` início, `<` início do dia seguinte); tratar bordas (dia sem meia-noite, `DateOnly.MaxValue`).
- **Lição 8 — `asp-validation-summary`:** a `<div>` é renderizada mesmo sem erros; num `.alert` do Bootstrap isso vira uma
  caixa vazia. Ler o `ModelState` direto.
- **Lição 9 — saída vazia:** a saída vazia de um `grep` pode significar "sem ocorrências" ou "comando ou diretório
  errado"; distinguir antes de concluir.
- **Pendências herdadas:** testes automatizados (D-021), pacotes `[10.0.3]`, política global de autorização, forwarded
  headers (Etapa 10), página `Privacy`, retenção/LGPD, backup e hospedagem, salvar o `PROMPT.md` em `docs/PROMPT.md`.

## 8. Critérios de conclusão e estado real

| Critério (PROMPT) | Estado |
| --- | --- |
| Listar encomendas (todas, com filtro por status) | ✅ por relato |
| Pesquisa por apartamento e destinatário | ✅ por relato (busca única, `ILike`) |
| Filtros por status e período | ✅ por relato (período em horário de Brasília) |
| Paginação no banco | ✅ por relato (SQL do console não informado) |
| Mensagens de estado vazio e de validação | ✅ por relato |
| Testes automatizados | ❌ adiados (D-021) |

## 9. Próxima etapa sugerida

**Etapa 6 — Entrega e cancelamento** (entrega com o nome de quem retirou, cancelamento com justificativa, transições
validadas e concorrência). O cancelamento é a "exclusão" do sistema: o registro **não** é apagado (PROMPT, seção 6.2), e o
responsável, o horário e a justificativa ficam gravados. Começar pelo passo **6.1 (decisões)**; ver `docs/HANDOFF.md`,
seção 11.

## 10. Para continuar em uma conversa nova

Enviar os arquivos listados em `docs/HANDOFF.md`, seção 12, e usar a mensagem sugerida lá. O assistente deve: ler o
estado, **não repetir as Etapas 1 a 5**, destacar contradições entre os documentos e o código e começar pelo 6.1.

## 11. Nota de correção (21/11/2026, durante a Etapa 6)

Este checkpoint é o registro da Etapa 5 e **não foi reescrito**. Duas correções, para ninguém tomar o texto acima pelo
estado do código:

- **Itens descritos como feitos, mas que o código só passou a ter no 6.5c (21/11/2026, por relato):** o label e o `span`
  de validação do apartamento na view `Create` (seção 2, passo 2); a data da listagem em horário de Brasília com o
  cabeçalho "Recebida em (Brasília)" (passo 5b); os textos dos dois estados vazios, com o link "Limpar filtros" dentro do
  alerta (passo 5b); e o `Trim` da busca, que o controller não aplicava (passo 5a). O 6.5c também corrigiu o formato das
  datas dos filtros (`yyyy-MM-dd`) e o `max` do campo de busca (`maxlength`). É a Lição 6 acima de novo: documento não é
  estado real.
- **Pendências da seção 7 resolvidas depois:** o ViewModel do `Create` e o `Add` foram confirmados no 6.3a (o controller usa
  `CreateDeliveryViewModel`); o link do menu está aplicado (rótulo "Listar encomendas"); o `DELETE` dos dados de teste foi
  executado em 15/11/2026 (restou 1 registro). Seguem em aberto o conteúdo da migração `RenamePackagesTableToDeliveries` e
  o SQL do console da listagem.

Ver `PROGRESS.md`, `HANDOFF.md` (seção 10) e o adendo do 6.5c no `DECISIONS.md`.
