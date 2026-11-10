# Checkpoint (PARCIAL) — Etapa 5: Listagem, pesquisa e filtros

**Estado:** 🟡 **Em andamento** (10/11/2026) — passos 1 a 4 de 7 feitos, **por relato** do responsável. A etapa **não** está
concluída e **não** deve ser marcada como concluída até o responsável confirmar os critérios (seção 8). Este é um
checkpoint parcial, criado para encerrar a conversa no meio da etapa; ao concluir, atualizar este arquivo.

## 1. Objetivo da etapa

Conforme o PROMPT: listar encomendas, pesquisar por apartamento e destinatário, filtrar por status e período, paginar no
banco de dados e melhorar as mensagens de estado vazio e de validação. **Ajuste do responsável (09/11/2026):** a listagem
mostra **todos os status** por padrão, com filtro por status (a "listagem de pendentes" do PROMPT passa a ser o filtro).

## 2. O que foi implementado

- **Passo 1 — `PagedResponseOffset<T>`:** record de paginação por offset (tipo do responsável), com guardas no construtor,
  `TotalPages`, `HasPreviousPage` e `HasNextPage`. _(No código o nome estava `PagedResponseOffSet`.)_
- **Passo 2 — correções:** label e `span` de validação do apartamento restaurados na view `Create`; `Add` no lugar de
  `AddRange`; `DbSet<Delivery> Deliveries` com `ToTable("packages")`; `CreatePackageViewModel` renomeado para
  `CreateDeliveryViewModel`.
- **Passo 3 — tipos da listagem:** `DeliveryStatusExtensions.ToLabel()` (Pendente, Entregue, Cancelada),
  `DeliveryListFilter` (classe com `set`: `Search`, `Status`, `From`, `To`, `Page`), `DeliveryListItem` e
  `DeliveryListViewModel` (records `init` com `required`).
- **Passo 4 — `Index`:** action com `AsNoTracking`, contagem, página normalizada com `Math.Clamp`, ordem por
  `ReceivedAtUtc` e `Id` decrescentes, `Skip((página - 1) * 20)`/`Take(20)` e projeção sem `Description`; view
  `Index.cshtml` mínima (tabela, status colorido, "Anterior/Próxima", estado vazio, data exibida em UTC).
- **Menu:** link "Encomendas" (para `Deliveries/Index`) entregue em 10/11/2026 — confirmar que foi aplicado.
- **Fora do escopo da etapa, mas feito aqui:** migração `AddPackageRegistrationFields` **refeita** (a original tinha o
  `Up()` vazio); ver `DECISIONS.md`, "Correção da migração".

## 3. Arquivos criados e alterados

Caminhos relativos a `CondoPackages.Web/`.

- **Novos:** `Models/Paging/PagedResponseOffset.cs`, `Models/Deliveries/DeliveryStatusExtensions.cs`,
  `DeliveryListFilter.cs`, `DeliveryListItem.cs`, `DeliveryListViewModel.cs`, `CreateDeliveryViewModel.cs` (renomeado),
  `Views/Deliveries/Index.cshtml`, e a migração refeita `Migrations/<data>_AddPackageRegistrationFields.cs`/`.Designer.cs`.
- **Alterados:** `Controllers/DeliveriesController.cs`, `Data/AppDbContext.cs`, `Views/Deliveries/Create.cshtml`,
  `Views/Shared/_Layout.cshtml`, `Migrations/AppDbContextModelSnapshot.cs`, `docs/DECISIONS.md`, `docs/HANDOFF.md`.
- **Não enviados ao assistente (a atualizar pelo responsável):** `docs/ROADMAP.md`, `docs/PROGRESS.md`, `README.md`,
  `docs/ARCHITECTURE.md`.

## 4. Decisões tomadas

- **D-023** — renomeação `Package` → `Delivery` (tabela continua `packages`).
- **D-024 (Proposta)** — listagem: itens 1, 2 e 8 são do responsável (todos os status com filtro; paginação por offset;
  convenção de tipos: saída em record `init` com `required`, filtro como classe). Itens 3 a 7 aguardam aprovação.
- Revisões: "Correção da migração `AddPackageRegistrationFields`" e "Correção do D-022 — faixa de andares".

## 5. Comandos fornecidos e estado

| Comando / ação | Estado |
| --- | --- |
| `dotnet build` | OK, **saída colada** (após os passos 2 e 3) |
| `dotnet ef migrations has-pending-model-changes` | Relato: sem pendências (**não prova nada sobre o banco**) |
| `dotnet ef migrations list` | **Saída colada:** 3 migrações, sem pendentes |
| `dotnet ef migrations script <de> <para>` | **Saída colada:** só o `INSERT` no histórico (`Up()` vazio) |
| `database update <anterior>`, `migrations remove`, `migrations add`, `database update` | Feitos (relato); **arquivo gerado colado e revisado**; `defaultValue: ""` removido à mão |
| Consulta em `information_schema.columns` | **Saída colada, antes da correção:** só 5 colunas. Depois: não informada |
| `INSERT` de 45 registros de teste | Feito (relato); `count(*)` = 45 informado |
| `GET /Deliveries` e `?page=N` | Relato: "funciona" (depois da correção da guarda). **SQL no console não informado** |

Os testes de bancada do assistente (app MVC mínimo e PostgreSQL local) **não são do projeto** e não substituem a sua
execução.

## 6. Testes

- **Automatizados:** nenhum no repositório (D-021, adiados).
- **Manuais (relato):** cadastro de encomenda (após a correção da migração); `/Deliveries` com paginação.
- **Não informados:** páginas 2, 3, 999 e -5 individualmente; redirecionamento do anônimo em `/Deliveries`; SQL gerado.

## 7. Problemas conhecidos, lições e pendências

- **Pendente na etapa:** filtros (passo 5), destino do redirect e links da paginação com filtros (passo 6), índices e
  limpeza dos dados de teste (passo 7).
- **Decisões a pedir ao responsável:** pesquisa em um campo ou dois; **fuso horário** do filtro de período; período
  inclusivo; aprovação do D-024; tamanho da página (20, assumido).
- **45 registros de teste** (`Teste N`) em `packages`: `DELETE FROM packages WHERE recipient_name LIKE 'Teste %';`.
- **Nome do tipo:** `PagedResponseOffSet` no código x `PagedResponseOffset` nos documentos.
- **Lição 1 — migração vazia:** `has-pending-model-changes` compara código com _snapshot_, não com o banco; conferir o
  conteúdo (`migrations script`) e as colunas (`information_schema`); nunca apagar migração à mão.
- **Lição 2 — guardas do construtor:** validar o **parâmetro** (`pageNumber`), não a propriedade (`PageNumber`).
- **Lição 3 — `git status` vazio:** pastas ignoradas não aparecem; evitar pastas chamadas `Packages` (D-023).
- **Lição 4 — trecho parcial:** o trecho do `<select>` mostrado na explicação levou à perda do label e do `span` de
  validação; entregar o bloco completo.
- **Lição 5 — nome da tabela:** vem do nome do `DbSet` (por isso `Packages` manteve `packages`), não da classe.
- **Pendências herdadas:** testes automatizados (D-021), pacotes `[10.0.3]`, política global de autorização, forwarded
  headers (Etapa 10), página `Privacy`, retenção/LGPD, backup e hospedagem.

## 8. Critérios de conclusão e estado real

| Critério (PROMPT) | Estado |
| --- | --- |
| Listar encomendas (todas, com filtro por status) | 🟡 lista e paginação por relato; **filtro de status pendente** |
| Pesquisa por apartamento e destinatário | ⏳ passo 5 |
| Filtros por status e período | ⏳ passo 5 (depende da decisão do fuso horário) |
| Paginação no banco | ✅ por relato (SQL do console não informado) |
| Mensagens de estado vazio e de validação | ⏳ estado vazio básico existe; validação do filtro no passo 5 |
| Testes automatizados | ❌ adiados (D-021) |

## 9. Próxima etapa sugerida

Continuar a **Etapa 5 pelo passo 5 (filtros)**, depois os passos 6 e 7. Só então a **Etapa 6 — Entrega ao morador**
(status e concorrência).

## 10. Para continuar em uma conversa nova

Enviar os arquivos listados em `docs/HANDOFF.md`, seção 12, e usar a mensagem sugerida lá. O assistente deve: ler o
estado, **não repetir as Etapas 1 a 4 nem os passos 1 a 4 da Etapa 5**, destacar contradições entre os documentos e o
código, e propor o passo 5 pedindo antes as decisões da seção 7.
