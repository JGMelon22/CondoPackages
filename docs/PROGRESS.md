# Progresso

Este arquivo registra o progresso **real**. Os itens "confirmados" foram **relatados pelo responsável** (sem a saída
completa dos comandos colada na conversa), salvo quando indicado que a saída ou o conteúdo foi colado.

_Última atualização: 20/11/2026_

## Etapas concluídas e confirmadas

- **Etapa 1 — Fundação do projeto** (confirmada em 01/11/2026).
- **Etapa 2 — PostgreSQL e EF Core** (confirmada em 02/11/2026).
- **Etapa 3 — Identity e autorização** (confirmada em 04/11/2026).
- **Etapa 4 — Cadastro de encomendas** (confirmada em 08/11/2026; testes automatizados adiados, D-021).
- **Etapa 5 — Listagem, pesquisa e filtros** (confirmada em 12/11/2026, em grande parte por relato; ver
  `checkpoints/STEP-05.md`).

## Etapa atual

**Etapa 6 — Entrega e cancelamento: em andamento** (iniciada em 15/11/2026). **Concluídos por relato:** 6.1 (decisões,
D-025), 6.2 (modelo e migração), 6.3 (entrega), 6.4 (cancelamento), 6.5a (botões na listagem) e 6.5b (bloqueio de duplo
envio). Próximo: **6.5c (correção das divergências das views)**, depois 6.5d (o que mostrar de quem retirou, a decidir) e
6.6 (4 testes unitários e fechamento, `STEP-06.md`), conforme `docs/HANDOFF.md`, seção 11.

## Etapa 6 — situação dos itens

| Item | Fornecido | Confirmado pelo responsável / evidência |
| --- | --- | --- |
| 6.1 Decisões (a) a (g) | Sim (D-025) | Sim — aprovadas na conversa (15/11); registro em `DECISIONS.md` **a salvar pelo responsável** |
| Limpeza dos dados de teste | Comando fornecido | Executada: consulta `GROUP BY status` (imagem colada, 15/11) mostra **1** registro, `Pending` (id 46). Quantidade apagada não informada |
| 6.2 `Delivery` e `AppDbContext` | Sim | Aplicados pelo responsável. O `DeliveredAtUtc` foi digitado como `DeliveredAt` e corrigido (Shift+F6) antes de aplicar |
| 6.2 Migração, 1ª geração | Script colado | **Recusada:** `IsRowVersion()` gerou `version bigint NOT NULL DEFAULT 0` (coluna real, nunca atualizada) e a coluna saiu `delivered_at`. Removida com `migrations remove` (não aplicada) |
| 6.2 Migração, 2ª geração | Script colado | `[Timestamp]` na `Version`: sem coluna `version`; mas `delivered_at` ainda sem `Utc`. Removida e regerada |
| 6.2 Migração `AddDeliveryAndCancellationFields` (`20261115131647`) | Script colado e revisado | **Aplicada.** Script: 6 colunas anuláveis, 2 índices, 2 FKs `RESTRICT`, sem `version` nem `xmin` |
| 6.2 Snapshot (`grep "Version"`) | Comando fornecido | **Saída colada:** `Version` com `IsConcurrencyToken()`, `ValueGeneratedOnAddOrUpdate()`, `HasColumnType("xid")`, `HasColumnName("xmin")` |
| 6.2 `information_schema.columns` | Consulta fornecida | **Imagem colada:** 15 colunas; as 6 novas `YES`; sem `version` |
| 6.2 `SELECT id, status, xmin FROM deliveries` | Consulta fornecida | **Imagem colada:** registro 46, `Pending`, `xmin` = 800 |
| 6.2 `has-pending-model-changes` | Comando fornecido | **Não informado** |
| 6.2 saída do `database update` | — | Não colada (a aplicação foi comprovada pelo `information_schema`) |
| Código do 6.2 compilado pelo assistente | — | **Não:** o ambiente do assistente não tem o SDK; o build e a migração rodaram na máquina do responsável |
| Commit do código do 6.2 e da documentação | Sugestão (mensagens na conversa) | **Feito** — relato do responsável (15/11/2026, "Versionado"). O `git status` e o histórico não foram colados; não se sabe se os commits da Etapa 5 estavam entre eles |
| 6.3a `DeliverViewModel`, `GET Deliver`, view `Deliver.cshtml`; `Add` no `Create`; linha duplicada de `CollectedByName` removida do `AppDbContext` | Sim | Sim — relato ("funcionou certinho"). Saída do `build` e prints **não** colados |
| 6.3b `POST Deliver` (`FindAsync`, `Trim`, `TryMarkAsDelivered`, `DbUpdateConcurrencyException`), helper `SetDeliverySummary`, alertas de `TempData` no `Index` | Sim | Relato: reabrir a rota de uma encomenda já entregue é bloqueado "como o esperado". **Log do console colado:** `SELECT` da entidade com `xmin`; `UPDATE deliveries SET collected_by_name, delivered_at_utc, delivered_by_user_id, status WHERE id = @p4 AND xmin = @p5 RETURNING xmin` |
| 6.3 Token `xmin` no `UPDATE` (confirmação definitiva do 6.2) | — | **Sim — log colado** |
| 6.3 Conferência no banco | Consulta fornecida | **Sim — resultado colado:** registro 46 `Delivered`, `collected_by_name = Maria`, `delivered_at_utc = 2026-11-17 23:43:04 UTC` (20:43 em Brasília), id do usuário preenchido. O `Trim` não ficou provado (não se sabe se havia espaços nas pontas) |
| 6.3 Validação com nome vazio e só com espaços | Instrução | **Não informada** |
| 6.3 Duas abas (a segunda cai no alerta de conflito) | Instrução | **Não informada**; a aparência do alerta vermelho também não foi descrita |
| Commit do 6.3 | Sugestão de mensagem | **Não informado individualmente**; entra no commit único pedido ao fim do 6.5b |
| 6.4a `CancelViewModel`, `GET Cancel`, view `Cancel.cshtml` | Sim | Sim — build verde; tela com apartamento, destinatário, aviso e justificativa (print); `Delivered` redireciona com alerta vermelho (o que também confirmou os alertas do `Index`); 9999 dá 404; anônimo vai ao login |
| 6.4 Cartão de apartamento/destinatário desalinhado | — | Causa: valor de coluna trocado pelo próprio responsável no `dt`/`dd`; corrigido por ele. A suspeita inicial sobre o `flatly.min.css` foi descartada |
| 6.4b `POST Cancel` (`FindAsync`, `Trim`, `TryCancel`, `DbUpdateConcurrencyException`) | Sim (pelo responsável, a partir do molde do `POST Deliver`) | Relato: "build limpo e testes manuais passaram"; print da listagem com a linha "Cancelada". Resultado do `SELECT` e do `UPDATE` **não** colados |
| 6.5a Botões "Entregar" e "Cancelar" nas linhas pendentes (`Index.cshtml`, coluna "Ações") | Sim | Relato: "ok e funcionais" |
| 6.5b Bloqueio de duplo envio (`site.js` em jQuery, `data-prevent-double-submit` em `Deliver`, `Cancel` e, conforme enviado, `Create`) | Sim | Relato: teste com *throttling* "barrando duplicação". Detalhe por tela (principalmente o `Create`) não informado |
| 6.5 Chave de idempotência | — | Avaliada e **adiada** por decisão do responsável (`site.js` escolhido); registrada como pendência para a Etapa 9 |
| Commit do 6.4 ao 6.5b | Mensagem sugerida | Pedido pelo responsável; execução **não informada** |

**Arquivos da Etapa 6 até agora:** `CondoPackages.Web/Models/Deliveries/Delivery.cs`, `Data/AppDbContext.cs`,
`Migrations/20261115131647_AddDeliveryAndCancellationFields.cs` e `.Designer.cs`, `Migrations/AppDbContextModelSnapshot.cs`,
`Models/Deliveries/DeliverViewModel.cs` (novo no 6.3), `Views/Deliveries/Deliver.cshtml` (novo no 6.3),
`Controllers/DeliveriesController.cs` (actions `Deliver` e `Cancel`, `ConflictMessage`, `SetDeliverySummary`),
`Models/Deliveries/CancelViewModel.cs` e `Views/Deliveries/Cancel.cshtml` (novos no 6.4),
`Views/Deliveries/Index.cshtml` (alertas de `TempData` e botões da coluna "Ações"),
`wwwroot/js/site.js` (bloqueio de duplo envio), `Views/Deliveries/Create.cshtml` (atributo, a confirmar), `docs/DECISIONS.md` (D-025 e adendo do 6.3),
`docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/HANDOFF.md`.

**Testes da Etapa 6:** nenhum automatizado ainda. Planejados no 6.6 (D-025, item f): 4 testes unitários de NUnit sobre
`TryMarkAsDelivered` e `TryCancel`, sem pacote novo. Manuais do 6.3: ver a tabela acima.

**Lição do 6.2:** `IsRowVersion()` em fluent gerou uma coluna real em vez do `xmin`; o atributo `[Timestamp]` num `uint` é a
forma documentada pelo Npgsql. A revisão do script antes de aplicar evitou um token de concorrência inútil e silencioso.

**Lição do 6.3:** o `UPDATE ... WHERE id = @p4 AND xmin = @p5` no log do console é a prova concreta de que o token de
concorrência está ativo; ler o SQL gerado vale mais do que presumir. E a regra de estado fica na entidade
(`TryMarkAsDelivered`): o controller só pergunta e reage ao `true`/`false`.

**Lição do 6.4 e do 6.5b:** o `POST Cancel` repete o molde do `POST Deliver` (duas ocorrências: a duplicação foi mantida
de propósito, reavaliar no 6.6). O bloqueio do botão melhora a experiência, mas não é a defesa: a defesa é o `xmin` com o
`Try...`; uma chave de idempotência só faria diferença no `Create`, a única inserção. E o `site.js` do template usa jQuery
(já carregado por causa da validação), não JavaScript puro.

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
- **Melhoria planejada (D-022, Proposta):** dropdown de apartamentos, validação no servidor, sem migração (texto original: 37 opções; **o correto é 85**, ver o D-022 e sua correção, implementado em 09/11/2026).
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

- **Divergências entre documentos e código (estado em 20/11/2026):**
  - **Resolvidas no 6.3a** (confirmado em conjunto por relato): o controller usa `CreateDeliveryViewModel` e `Add` (não
    `AddRange`); a linha duplicada de `CollectedByName` no `AppDbContext` foi removida. O link do menu está aplicado
    (rótulo "Listar encomendas", não "Encomendas").
  - **Para corrigir no 6.5c:** `Create.cshtml` — `<select>` do apartamento sem `<label>`, sem `<span asp-validation-for>` e
    sem `div.mb-3` (hoje o erro de apartamento vazio ou inválido não aparece em lugar nenhum); `Index.cshtml` — coluna
    "Recebida em (UTC)" sem `CondominiumTime.ToLocal` (o D-024 diz horário de Brasília), textos dos estados vazios
    trocados, `max="200"` no campo de busca (deveria ser `maxlength`) e "Limpar filtros" fora do alerta no ramo com
    filtro.
  - **A confirmar:** `filter.Search` entra no `ApplyFilter` sem `Trim` no controller, mas os documentos dizem "só `Trim`";
    conferir se o `Trim` existe em outro ponto.
  - **Migrações:** carimbos `20261110220758_AddPackageRegistrationFields` (22:07) e
    `20261110223256_RenamePackagesTableToDeliveries` (22:32), ambos de 10/11, contra a refação datada de 09/11 nos
    documentos; conteúdo ainda não revisado numa conversa. Conferir com
    `dotnet ef migrations script AddIdentity RenamePackagesTableToDeliveries --project CondoPackages.Web` (não bloqueia:
    as colunas foram conferidas no banco).
  - **Arquivo não anexado:** `DeliveryStatus.cs` (listado no `HANDOFF`, seção 12).
- **Pedido do responsável, a esclarecer (acréscimo ao plano):** mostrar na listagem **quem retirou**
  (`CollectedByName`, simples) e/ou **qual funcionário registrou ou entregou** (exige join com `AspNetUsers`, hoje só há
  o `Id`), e botões na listagem. O botão "Editar" **não** está no escopo (`Delivered` e `Cancelled` são estados finais,
  D-025); os botões "Entregar" e "Cancelar" já existem (6.5a). **Escolha pendente (6.5d):** mostrar quem retirou, o
  funcionário, os dois ou nenhum por enquanto.
- **Chave de idempotência (adiada):** só para o `Create` (a única inserção; exigiria coluna, índice único e migração).
  Reavaliar na Etapa 9 se aparecer duplicidade real. Ver o adendo do 6.5 em `DECISIONS.md`.
- **Duplicação `Deliver`/`Cancel`:** os dois `POST` e os dois `GET` repetem o mesmo molde (duas ocorrências); reavaliar no
  6.6, depois dos testes.
- **Testes automatizados:** Etapa 6 decidida no D-025 (item f): 4 testes unitários de NUnit sobre os dois métodos `Try...`,
  no 6.6, **sem** PostgreSQL real, Testcontainers nem InMemory. Os 9 testes do ViewModel planejados no D-021 seguem
  **adiados**, com revisão antes da Etapa 9. O ramo de `DbUpdateConcurrencyException` não terá teste.
- **Índices da listagem:** adiados; reavaliar com `EXPLAIN` se o volume crescer (a busca `ILIKE '%texto%'` não usa um
  índice B-tree comum).
- **Fuso do condomínio:** fixo em `CondominiumTime` (`America/Sao_Paulo`); tornar configurável se necessário; garantir
  `tzdata` na produção (Etapa 10).
- **Nome do tipo de paginação:** o código usa `PagedResponseOffSet`; renomear para `Offset` é opcional (commit próprio).
- **Versões dos pacotes (conferido em 15/11):** `Npgsql` `[10.0.3]`, mas `Design` e `Identity` `[10.0.15]` (os documentos diziam os três em 10.0.3). Alinhar antes da Etapa 9. O `dotnet-ef` global é o 10.0.14 e pode avisar que é mais antigo que o runtime.
- **`Program.cs` não chama `UseAuthentication()`** (o `ROADMAP`, passo 3.2, diz que chama). Hipótese: o `WebApplication` a insere sozinho desde o .NET 7 (o login funciona). Considerar chamá-la de forma explícita antes de `UseAuthorization()`.
- Bootstrap exige migrações aplicadas antes da primeira execução; cuidado com testes de integração que subam o host
  (Etapa 9); procedimento de produção na Etapa 10.
- Sem política global de autorização nem `AutoValidateAntiforgeryToken` (Etapa 9); forwarded headers no Render
  (Etapa 10); `AddDefaultTokenProviders()` se a Etapa 8 precisar de tokens.
- Acesso do `Operator`, bloqueio por tentativas e logout isolados: não exercitados individualmente (Etapas 8 e 9). Hoje só
  existe o administrador; **cada porteiro precisa de conta própria** para o rastreio por usuário fazer sentido (Etapa 8).
- Página `Privacy` do template ainda em inglês e sem conteúdo real.
- Preferência por `IEntityTypeConfiguration<T>` registrada; reavaliar na Etapa 7.
- ~~Possível service para as regras de entrega e cancelamento~~ — **resolvido em 15/11/2026 (D-025, item e):** as regras
  ficam em `TryMarkAsDelivered` e `TryCancel` na própria `Delivery`, sem `DeliveryService`; reavaliar na Etapa 7 só se a
  auditoria pedir mais. A auditoria da Etapa 7 precisa ser gravada na mesma transação da operação (um único
  `SaveChanges` no mesmo `DbContext`).
- A listagem não mostra "registrado por"; avaliar a propriedade de navegação nas Etapas 6 e 7.
- Em aberto (futuro): retenção de dados/LGPD, backup e plano de hospedagem.
- Pendência herdada: salvar o `PROMPT.md` em `docs/PROMPT.md`. O `.csproj` de testes (15/11) **não** lista `NSubstitute` nem `Testcontainers.PostgreSql`; `Microsoft.NET.Test.Sdk` é 18.12.0 (não 18.11.0).
- **Pendência de negócio nova (D-025):** como corrigir uma entrega registrada por engano, já que `Delivered` é estado final (ver `DECISIONS.md`, "Decisões pendentes").

## Próxima ação

1. Commitar o código do 6.4 ao 6.5b e, à parte, esta atualização dos documentos (mensagens sugeridas no fim da conversa).
2. Em nova conversa, seguir o `docs/HANDOFF.md` (seção 12): **6.5c** — corrigir as divergências das views listadas acima
   (`Index.cshtml`, `Create.cshtml` e a busca sem `Trim` no controller). Precisa de `CondominiumTime.cs` e das demais views
   e tipos da listagem.
3. Responder a pergunta do **6.5d** (mostrar quem retirou, o funcionário, os dois ou nenhum por enquanto) antes do 6.5c
   terminar.
4. **6.6:** 4 testes unitários de NUnit sobre `TryMarkAsDelivered` e `TryCancel` (D-025, item f), conferir se o `.csproj` de
   testes precisa de algum pacote, e fechar a Etapa 6 (`STEP-06.md`, `ROADMAP.md`, `PROGRESS.md`). A Etapa 6 só vira
   `Concluída` depois da confirmação do responsável.
5. Opcional, para consolidar as provas: o resultado do `SELECT` do registro cancelado (`cancelled_at_utc`,
   `cancellation_reason` sem espaços nas pontas, `delivered_at_utc` vazio) e os testes de nome vazio e só espaços na
   entrega.
