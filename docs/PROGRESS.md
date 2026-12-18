> **Arquivo histórico.** Cópia integral do `PROGRESS.md` em 17/12/2026, **antes da unificação** dos documentos. O estado vigente está na seção "Progresso, ressalvas e pendências" do `HANDOFF.md` em `docs/`. Nada aqui é atualizado.

# Progresso

Este arquivo registra o progresso **real**. Os itens "confirmados" foram **relatados pelo responsável** (sem a saída
completa dos comandos colada na conversa), salvo quando indicado que a saída ou o conteúdo foi colado.

_Última atualização: 17/12/2026_

## Etapas concluídas e confirmadas

- **Etapa 1 — Fundação do projeto** (confirmada em 01/11/2026).
- **Etapa 2 — PostgreSQL e EF Core** (confirmada em 02/11/2026).
- **Etapa 3 — Identity e autorização** (confirmada em 04/11/2026).
- **Etapa 4 — Cadastro de encomendas** (confirmada em 08/11/2026; testes automatizados adiados, D-021).
- **Etapa 5 — Listagem, pesquisa e filtros** (confirmada em 12/11/2026, em grande parte por relato; ver
  `checkpoints/STEP-05.md`).
- **Etapa 6 — Entrega e cancelamento** (confirmada em 23/11/2026, em grande parte por relato; ver
  `checkpoints/STEP-06.md`).
- **Etapa 7 — Auditoria** (confirmada em 28/11/2026, em grande parte por relato, **com a ressalva do critério 2**; ver
  `checkpoints/STEP-07.md`).
- **Etapa 8 — Gerenciamento de usuários** (confirmada em 10/12/2026, em grande parte por relato, **com a ressalva do `LastFunctionalAdmin`**;
  ver `checkpoints/STEP-08.md`).
- **Etapa 9 — Revisão de segurança e testes** (confirmada em 11/12/2026, em grande parte por relato; o `dotnet test` do 9.4 e a prova
  de mutação ficaram **sem relato**; ver `checkpoints/STEP-09.md`).

- **Etapa 10 — Preparação e implantação (Render)** (confirmada em 12/12/2026 como PoC, por relato; ver
  `checkpoints/STEP-10.md`).

- **Etapa 11 — Reorganização de pastas** (13/12/2026, por relato; falta o merge; ver `checkpoints/STEP-11.md`).

- **Etapa 12 — Polimento visual** (13/12/2026, por relato; merge e deploy não informados; ver `checkpoints/STEP-12.md`).

- **Etapa 13 — Serviços com interface (D-034)** (15/12/2026, por relato, sem saídas coladas; PR mergeado na `dev` em 15/12/2026; `main` e deploy não informados; ver `checkpoints/STEP-13.md`).

- **Etapa 14 — Detalhes da encomenda e assinatura de quem retira (D-035)** (16/12/2026, por relato; o commit do 14.B.5 foi enviado; PR na `dev`, `main` e deploy não informados; ver `checkpoints/STEP-14.md`).

- **Etapa 8B — Relatório mensal de encomendas em `.xlsx` (D-027)** (17/12/2026, por relato, **com ressalvas**; ramo `feat/deliveries-relatory-xlsx`; PR, merge e deploy não informados; ver `checkpoints/STEP-08B.md`).

## Etapa atual

**Etapa 8B (relatório mensal em `.xlsx`, D-027) concluída em 17/12/2026, por relato e com ressalvas** (o responsável aceitou fechá-la com o que não foi exercitado registrado como "sem relato"). Ramo `feat/deliveries-relatory-xlsx`; PR, merge e deploy não informados. A Etapa 14 segue concluída (por relato); o texto dela está mais abaixo.

### Etapa 8B — situação dos passos (D-027; ramo `feat/deliveries-relatory-xlsx`)

- 8B.1 (decisões, itens 1 a 6 do D-027): **aprovado pelo responsável** ("Aprovo") em 17/12/2026. Licença **MIT** do ClosedXML 0.105.1 conferida na página do NuGet (versão atualizada em 25/07/2026; alvo netstandard2.0/2.1). `SixLabors.Fonts`: a partir da 2.0.0 usa a Six Labors Split License e, como dependência **transitiva** de terceiros, vale a Apache-2.0 pelo texto da licença (leitura do texto, não parecer jurídico); **nunca referenciá-lo diretamente**. Licenças de `ClosedXML.Parser`, `DocumentFormat.OpenXml`, `ExcelNumberFormat` e `RBush.Signed`: **não conferidas**. `dotnet list package --include-transitive` e `--vulnerable`: **sem relato**.
- 8B.2 (auditoria da exportação): ação `DeliveryReportExported` (no fim de `AuditAction`), tipo `DeliveryReport`, fábrica `AuditEvent.ForDeliveryReportExported` (`EntityId` fixo `"xlsx"`; `NewValues` com `status`, `periodFrom`, `periodTo` e `rows`), rótulo no `ToLabel()` e emblema e alvo na tela. O `ToLabel()` tem o ramo padrão `_ => action.ToString()` (não lança): **a hipótese do assistente de que lançaria exceção estava errada**. O teste de rótulos e os 4 testes da fábrica foram descartados **a pedido do responsável** (risco assumido: nada falha se alguém puser dado pessoal no `NewValues`). `Action` é gravada como texto (`varchar(50)`), então sem migração. **Confirmado só de forma indireta:** o build passou e o download funcionou; como o `ExportReportAsync` só devolve o arquivo depois de gravar o evento, a gravação da ação nova funcionou (**inferência do assistente**, não relato direto). **Sem relato:** `has-pending-model-changes`, a consulta SQL por `CHECK`, o evento na tela de Auditoria e o conteúdo do `new_values`.
- 8B.3 (`DeliveryReportRow`, `DeliveryReportPeriod` e a consulta): confirmado por relato indireto (compila; a consulta rodou no 8B.5). `DeliveryReportPeriod.IsValid`: De ≤ Até e no máximo 366 dias contando as duas pontas. Sem teste (decisão do responsável, por simplicidade).
- 8B.4 (`DeliveryReportWorkbook`, ClosedXML): confirmado por relato indireto (compila e gera o arquivo). A versão fixa 0.105.1 no `.csproj` **não foi conferida pelo assistente**. O teste opcional do `=1+1` (`DeliveryReportWorkbookTests`) foi entregue, mas **não se sabe se entrou no repositório nem se passou**.
- 8B.5 (`ReportsController` só `Admin`, `ExportReportAsync`, `Views/Reports/Deliveries.cshtml`, link no menu): o responsável **gerou o relatório** (por relato). No caminho: o `ReportFileName` faltava no `DeliveryService` do responsável (erro de build; corrigido em commit separado) e a view tinha ido para `Views/Deliveries/` (movida para `Views/Reports/`); depois da conferência das pastas o responsável respondeu "tudo certo". O `DeliveryReportViewModel` foi simplificado a pedido (a regra do período ficou no controller). Ajuste do 8B.3: `ListForReportAsync` virou `private`, e a interface ganhou `ExportReportAsync`. **Sem relato:** abrir o arquivo no Excel e conferir colunas, datas e filtro; o `=1+1` na prática; períodos inválidos (367 dias, invertido, em branco); acesso negado ao `Operator`; o evento na tela de Auditoria.
- 8B.6 (documentos): fornecidos em 17/12/2026 (`ROADMAP.md`, `PROGRESS.md`, `DECISIONS.md`, `HANDOFF.md`, `ARCHITECTURE.md` e `checkpoints/STEP-08B.md`); o `README.md` **não foi enviado nem alterado**. **Sem relato:** `dotnet test` e a contagem (52 esperadas; 53 se o teste opcional entrou), o `.xlsx` gerado no contêiner (`aspnet:11.0`, sem fontes) e o roteiro completo.
- **Achado (fora do escopo, sem decisão):** o `DeliveryService` ainda tem a sobrecarga pública `DeliverAsync(actor, id, name)` sem assinatura, que não está na interface (inalcançável pelo DI, mas contorna a regra da assinatura obrigatória). Confirmar com "Find Usages" e remover num commit `refactor:` à parte.
- Pendência herdada, independente do relatório: aplicar a migração `AddDeliverySignatures` no banco do Render antes de publicar a Etapa 14 (o relatório segue no mesmo deploy).

**Etapa 14 (D-035) concluída em 16/12/2026, por relato:** escopo aprovado em 15/12/2026 (14.1). Em 16/12/2026 o 14.A.1 (serviço), o 14.A.2 (ação e tela de detalhes) e o 14.A.3 (link "Detalhes" na listagem) foram fornecidos e confirmados **por relato**: a **14.A está completa**. O **14.B.1** (tabela `delivery_signatures`) foi fornecido e confirmado **por relato** no mesmo dia; o **14.B.2** (validador da imagem e testes) e o **14.B.3** (serviço) foram fornecidos e confirmados **por relato**; o **14.B.4** (controller e tela de entrega) e o **14.B.5** (exibição nos detalhes) foram confirmados **por relato** ("Confirmo"); o **14.B.6** (documentos) foi fornecido. A Etapa 13 foi concluída em 15/12/2026. A 14 tem duas partes: 14.A (detalhes da encomenda) e 14.B (foto da assinatura de retirada). As chaves passam a ser a Etapa 15.

### Etapa 14 — situação dos passos (D-035; ramos `feat/step-14-delivery-details` e `feat/step-14-delivery-signature`)

- 14.1: escopo aprovado em 15/12/2026 ("Aprovo todas as decisões"). A retenção das imagens de assinatura segue **pendente** com o responsável pelo condomínio.
- 14.A.1 (`DeliveryDetails` e `GetDetailsAsync`; nomes de quem registrou, entregou e cancelou por subconsulta em `dbContext.Users`, só `UserName`): fornecido em 16/12/2026; confirmado **por relato** no mesmo dia ("tudo verde"), junto com o 14.A.2. A consulta só rodou de verdade com a tela; o SQL gerado não foi colado.
- 14.A.2 (ação `Details`, que herda o `[Authorize(Roles = Roles.OperatorOrAdmin)]` do controller, e `Details.cshtml` somente leitura): fornecido em 16/12/2026; confirmado **por relato** ("tela funcionando"). Não foi informado quais status, o 404 e o acesso com `Operator` foram exercitados.
- `FindAsync(new { id }, cancellationToken)` no `DeliverAsync` (forma do arquivo enviado em 16/12/2026; o `CancelAsync` já usava `new object[] { id }`): recomendado `new object[] { id }`. O responsável relatou "feito", **sem informar** se o arquivo local tinha a forma antiga nem se o commit `fix:` separado foi feito. Se a entrega funcionava antes com `new { id }`, o arquivo enviado diferia do local ou a leitura do código estava errada.
- 14.A.3 (link "Detalhes" na tabela e nos cartões do `Index.cshtml`; o bloco de botões dos cartões passou a existir para todos os status, com `flex-wrap`, e o `@if` de `Pending` ficou dentro dele): fornecido em 16/12/2026; confirmado **por relato** no mesmo dia ("tela carregando e na moral"). Não foi informado em quais status, em qual largura (cartões ou tabela) nem se a quebra de linha dos três botões em tela estreita foi conferida. Commit não informado.
- **14.A completa** (por relato, 16/12/2026). `ROADMAP.md`, `ARCHITECTURE.md`, `HANDOFF.md` e `STEP-14.md` ficam para o fim da Etapa 14.
- 14.B.1 (entidade `DeliverySignature`, `DeliverySignatureConfiguration`, `DbSet` e registro manual no `AppDbContext`; migração `AddDeliverySignatures`, id `20261216165949`): fornecido em 16/12/2026. **Script revisado** (colado pelo responsável): só `CREATE TABLE delivery_signatures` (`delivery_id integer NOT NULL` sem identidade, `content bytea NOT NULL`, `content_type varchar(20) NOT NULL`, PK em `delivery_id`, FK para `deliveries (id)` com `ON DELETE RESTRICT`) e o `INSERT` no histórico; sem `DROP` nem `ALTER`. Migração **aplicada no banco local**, confirmada **por relato** ("atualizou o que precisava"); as saídas do `has-pending-model-changes`, do build, do `dotnet test` e da consulta ao `information_schema` **não foram coladas**. **Não aplicada no Render:** aplicar só ao publicar a 14.B, antes do deploy do código que usa a tabela. Commit não informado.
- **Armazenamento da assinatura, decisão reafirmada em 16/12/2026:** segue o D-035, opção A (`bytea` no PostgreSQL). O disco do servidor foi reavaliado e **não** foi adotado: segundo a documentação do Render (consultada em 16/12/2026), o web service gratuito tem sistema de arquivos efêmero (perde em redeploy, reinício e suspensão) e o disco persistente exige serviço pago, com instância única e snapshot a cada 24 horas; o banco gratuito expira em 30 dias (mais 14 de carência). **Não informados:** plano e tamanho do banco e do web service no Render, e o volume diário de encomendas.
- **Otimização da imagem, decisão do responsável em 16/12/2026:** será a **última** etapa de todas (depois do relatório `.xlsx` e do módulo de chaves), feita **no servidor com Magick.NET** (`Magick.NET-Q8-AnyCPU`, saída preferencial WebP). Proposta **não aprovada**; especificação e notas de adaptação em `ImageMagick.md` (sugestão de caminho: `docs/proposals/ImageMagick.md`). A alternativa de reduzir a foto no navegador (`<canvas>`) fica de reserva. Tamanho final das imagens **não medido**. Acompanhar o espaço com `SELECT count(*), pg_size_pretty(sum(length(content))) FROM delivery_signatures;`.
- 14.B.2 (`SignatureImageValidator` em `Services/Deliveries/`, com `IsSizeAllowed` e `GetContentType`, e `SignatureImageValidatorTests` em `CondoPackages.Tests/Deliveries/`; 17 execuções novas, total esperado **48**): fornecido em 16/12/2026; confirmado **por relato** ("testes verdes", sem a contagem). Assumi que os "5 MB" do D-035 são 5 MiB (5 * 1024 * 1024 bytes); o responsável não comentou.
- 14.B.3 (serviço): fornecido em 16/12/2026; confirmado **por relato** ("deu bom e sem mudanças pendentes"; a contagem de testes, esperada **52**, não foi informada). Novos: `DeliveryInvalidSignature` (o `DeliverOutcome` passa a ter quatro casos), `SignatureImageValidator.ReadWithinLimitAsync` (lê em blocos e para ao passar de 5 MiB), a sobrecarga `DeliverAsync(..., Stream signature, ...)` no serviço e quatro testes novos do `ReadWithinLimitAsync`. Decisões: (a) a sobrecarga **não** substitui o `DeliverAsync` antigo, que fica como **ponte** até o 14.B.4 (o controller ainda não tem o `Stream`) e então é removido; (b) são **dois `SaveChanges` na mesma transação** (entrega e auditoria primeiro, para o `xmin` decidir o conflito do duplo clique; a assinatura depois), o que ajusta o texto do D-035 ("mesmo `SaveChanges`"): registrar no `DECISIONS.md` no fim da etapa; (c) a auditoria da entrega não muda (`AuditEvent` intacto). **Ocorrência:** o `AppDbContext` local estava sem o `DbSet<DeliverySignature> DeliverySignatures` (o `ApplyConfiguration` existia, por isso a migração saiu certa); o erro CS1061 apareceu no build e foi corrigido com a linha do `DbSet`; `has-pending-model-changes` sem mudanças (por relato). **A conferir no 14.B.4:** se o `Program.cs` tem `EnableSensitiveDataLogging` (o log de desenvolvimento do EF poderia imprimir os bytes da foto). **Conferido no 14.B.4** (`Program.cs` enviado em 16/12/2026): não há `EnableSensitiveDataLogging` nem `LogTo`. Commit feito (por relato).
- 14.B.4 (controller e tela de entrega): fornecido em 16/12/2026; roteiro manual confirmado **por relato** ("Feito"). **Não informados:** o resultado de cada passo do roteiro, a contagem de testes (esperada **52**) e o que o navegador mostra com uma foto acima do limite e o JavaScript desligado. Mudanças: `DeliveryViewModel` ganhou `IFormFile? Signature` (obrigatório); `Deliver.cshtml` em `multipart/form-data`, com `accept="image/jpeg,image/png"` e `capture` (desvio do D-035, que dizia `image/*`) e um script curto que recusa no navegador a foto acima de 5 MB; `POST Deliver` com `[RequestSizeLimit]` e `[RequestFormLimits]` de 5 MiB mais 64 KiB, e a mensagem de foto inválida no campo; o `DeliverAsync` antigo foi removido (fim da ponte). Commit não informado.
- **Antifalsificação (decisão do responsável, 16/12/2026):** o `AutoValidateAntiforgeryToken` **global foi removido de propósito**; cada ação que altera dados (POST, PUT, PATCH, DELETE) leva `[ValidateAntiForgeryToken]`. O D-030 (item 2), o `ARCHITECTURE.md` e o `HANDOFF.md` ainda dizem que o filtro global existe: **corrigir no fim da Etapa 14**. Sugestão em aberto: um teste por reflexão que falhe se alguma ação de escrita estiver sem o atributo.
- **Acesso à imagem (decisão do responsável, 16/12/2026):** `Operator` **e** `Admin` veem a foto da assinatura (revisa o D-035, que restringia ao `Admin`). A ação herda o `[Authorize(Roles = Roles.OperatorOrAdmin)]` do controller. Registrar a revisão no `DECISIONS.md` no fim da etapa; a retenção segue pendente com o responsável pelo condomínio.
- **Cabeçalhos de segurança:** o `Program.cs` enviado em 16/12/2026 não configura nenhum, e o 9.6 registra a medição como não informada. A ação da imagem (14.B.5) define o `X-Content-Type-Options: nosniff` e o `Cache-Control` por conta própria.
- **Limite de 5 MiB mantido (decisão do responsável, 16/12/2026):** a média das fotos da câmera, medida por ele, é de ~3,5 MB. **Alerta de espaço (contas do assistente, números ilustrativos):** com 5 GB livres, 10, 20 e 30 entregas por dia esgotam o banco em ~145, ~73 e ~48 dias; com fotos de ~200 KB (estimativa, depois de otimizar) duraria ~7, ~3,5 e ~2,3 anos. O sistema segue como PoC com dados fictícios (D-031), mas **não deve entrar em uso real** antes de resolver o espaço: otimização (D-036), retenção que apague fotos antigas ou mais espaço. Plano do banco e volume diário reais **não informados**.
- 14.B.5 (exibição nos detalhes): fornecido em 16/12/2026; confirmado **por relato** ("Confirmo") no roteiro de seis verificações (`Admin` e `Operator` veem a imagem, entrega antiga com "Sem assinatura", `Pending` e `Cancelled` sem o bloco, login e 404, cabeçalhos), **sem o resultado de cada uma**. Commit `feat: exibe a assinatura de retirada nos detalhes da encomenda` feito e enviado (por relato). `SignatureImage` (modelo de saída novo), `HasSignature` em `DeliveryDetails` (`EXISTS`, sem carregar os bytes), `GetSignatureAsync`, ação `GET Deliveries/Signature/{id}` (`Operator` e `Admin`; `no-store` e `nosniff`; 404 sem assinatura) e o `<img>` na `Details.cshtml`, só em entregas `Delivered`; as anteriores à 14.B mostram "Sem assinatura".
- 14.B.6 (roteiro final e documentos): fornecido em 16/12/2026 (`STEP-14.md`, `ROADMAP.md`, `ARCHITECTURE.md`, `DECISIONS.md`, `HANDOFF.md`, `PROGRESS.md` e `README.md`). A Etapa 14 consta como **concluída por relato** (confirmação do roteiro do 14.B.5); ajustar se o responsável discordar.
- **Pendências da Etapa 14:** (1) a migração `AddDeliverySignatures` **só foi aplicada no banco local**: aplicar no Render antes de publicar; (2) retenção das imagens, com o responsável; (3) espaço do banco (acima); (4) o D-030 (item 2), o `ARCHITECTURE.md` e o `HANDOFF.md` foram corrigidos para refletir a ausência do `AutoValidateAntiforgeryToken` global; (5) a atomicidade do `DeliverAsync` com duas gravações e o limite do pedido sem JavaScript não têm teste.
- Testes no repositório: **52** esperados (31 anteriores e 21 do `SignatureImageValidatorTests`); "verdes" por relato, contagem não informada.

### Etapa 13 — situação dos passos (D-034; ramo `refactor/step-13-services`)

- 13.1: escopo aprovado em 15/12/2026.
- Correção dos filtros globais (`RequirePasswordChangeFilter` e `AutoValidateAntiforgeryToken` não estavam registrados no `Program.cs`), ramo `fix/global-filters`: fornecida; confirmada **por relato** no roteiro final de 15/12/2026 (senha temporária caindo em "Alterar senha"; `POST` sem token no login com 400). Já integrada à `dev` pelo PR da etapa. **Falta:** saber se a `main` e o Render atuais têm os filtros (o `git log -S` sugerido não foi relatado) e conferir a troca forçada em produção depois do deploy.
- 13.2 (`IUserAdministrationService`): fornecido; confirmado **por relato** no roteiro final (itens de usuários).
- 13.3 (`IDeliveryService` e `DeliveryService` com o cadastro): fornecido; confirmado **por relato**, sem detalhe do que foi conferido (registro com auditoria, build e testes).
- 13.4 (`GetSummaryAsync`, `DeliverAsync` e `CancelAsync`, com `DeliverOutcome` e `CancelOutcome`): fornecido; confirmado **por relato** em 15/12/2026 ("deu bom": build, testes e roteiro das duas abas). O ramo do `xmin` (`DbUpdateConcurrencyException`) só foi conferido por leitura do diff, sem teste.
- 13.5 (`ListAsync`, `CountPendingAsync` e `ListRecentPendingAsync`; `HasInvalidPeriod()` no filtro; `DeliveriesController` e `HomeController` sem `AppDbContext`): fornecido; confirmado **por relato** em 15/12/2026 (itens 1 a 6 do roteiro; commit feito).
- 13.6 (fim dos seis overrides de `ToString`; `LoginViewModel` e `ChangePasswordViewModel` viraram `class`): fornecido; commit feito em 15/12/2026 pela opção 1 (`class` nos dois modelos de entrada, `record` sem override nos quatro que carregam `TemporaryPassword`); confirmado **por relato** no roteiro final (build, testes, `grep` e telas de senha).
- 13.7 (roteiro final e documentos): roteiro confirmado **por relato** em 15/12/2026 ("tudo certo"): `dotnet build`, `dotnet test`, `has-pending-model-changes`, `grep` de `AppDbContext` e de `ToString`, `curl` sem token (400), acesso por papel, troca forçada, usuários, encomendas e auditoria; sem saídas coladas. Documentos entregues: `STEP-13.md`, `ROADMAP.md`, `HANDOFF.md`, `ARCHITECTURE.md`, `DECISIONS.md` e este arquivo. Testes no repositório: **31** (nenhum teste novo na etapa).

**Etapa 12 (polimento visual) concluída** em 13/12/2026, por relato (12.4 e 12.5 confirmados; ver
`checkpoints/STEP-12.md`). Merge e deploy da Etapa 12 não informados. Testes no repositório: **31**.

## Etapa 10 — situação dos itens

| Item | Fornecido | Confirmado pelo responsável / evidência |
| --- | --- | --- |
| `AllowAnonymous` dos estáticos (pendência da Etapa 9) | Sim | **Por relato:** três `curl` com 200 e `dotnet run` sem erros |
| 10.1 Pesquisa na documentação do Render e decisões propostas (D-031, itens 1 a 11) | Sim | **Sem aprovação formal** dos itens |
| `appsettings.json` com credenciais no anexo | Correção proposta | **Por relato:** o anexo misturava o `appsettings.json` com os User Secrets. Saída do `git log` não informada |
| Migrações no banco do Render (`database update --connection`) | Comandos | **Por relato indireto** (aplicação funcionando); `migrations list` não colado |
| `Dockerfile` e `.dockerignore` | Sim | Publicação **por relato**; conteúdo final dos arquivos e commit não informados |
| Variáveis de ambiente no painel | Sim | **Por relato** |
| Teste em produção | Roteiro fornecido | **Por relato:** funcionalidades funcionando. Data e hora em horário de Brasília não informadas individualmente |
| Troca da senha do administrador e remoção de `Bootstrap__AdminPassword` | Instrução | **Não informado** |
| Auto-deploy desligado | Instrução | **Não informado** |
| Plano do banco (gratuito ou pago), região e data de criação | Pergunta | **Não informado** |

**Riscos assumidos para a PoC (responsável, 12/12/2026):**

- **Data Protection sem persistência:** restart, deploy ou religamento do serviço pode deslogar os usuários e invalidar
  formulários abertos.
- **Sem rotina de backup:** pode haver perda de dados. Se o banco for o gratuito, ele expira 30 dias após a criação, com mais
  14 dias de carência antes de ser apagado (documentação do Render, consultada em 12/12/2026).

**Antes de usar dados reais de moradores (recomendação):** reavaliar os dois riscos acima, o plano do banco, a retenção e o
texto de privacidade (LGPD), a recuperação sem `Admin` funcional e os testes de integração (o D-028 pedia a revisão antes do
deploy; ela não foi respondida). O `MustChangePassword = true` no bootstrap (item 7 do D-031) **não** foi implementado.

## Etapa 9 — situação dos itens

| Item | Fornecido | Confirmado pelo responsável / evidência |
| --- | --- | --- |
| 9.1 Decisões (D-030, itens 1 a 11) | Sim (11/12/2026) | Sim: "Aprovo 1 a 11" |
| 9.2 Página de auditoria: `UserName` no `select` do `AuditController` e linha 123 da view (`@TargetLabel(item)`) | Sim | **Print** da página com os dois defeitos (coluna Usuário "—" e o `ToString` do record na coluna Alvo); correção confirmada **por relato** ("Feito"), sem print do depois. Pendente: o alvo dos eventos de usuário mostra só "Usuário" |
| 9.3 `Program.cs`: `FallbackPolicy` (autenticado) e `AutoValidateAntiforgeryToken` global | Sim | **Print dos 3 `curl`:** Login 200, `/css/site.css` 200, `/Deliveries` 302 para o login. Hipótese dos estáticos **não confirmada** (sem `.AllowAnonymous()`). Fluxo do navegador **por relato** |
| 9.4 `AuthorizationRulesTests` (3 execuções) | Sim | **Sem relato** do `dotnet test` (esperado: 34) nem da prova de mutação. Teste opcional do `ValidApartmentAttribute` **dispensado** |
| 9.5 `_Layout.cshtml` (só Flatly, sem Privacidade), `HomeController` sem `Privacy`, `GET Deactivate` recusa a própria conta | Sim | **Por relato** ("Feito"); saídas do `grep` e dos cabeçalhos de versão **não coladas** |
| 9.6 Cabeçalhos de segurança e roteiro manual (bloqueio, papel forjado, `LastFunctionalAdmin`, logout, `Operator`) | Roteiro fornecido | **Por relato** ("tudo ok"), sem detalhe por passo; resultado da medição dos cabeçalhos **não informado** |
| 9.7 `STEP-09.md` (novo), `ROADMAP.md`, `HANDOFF.md`, `ARCHITECTURE.md`, `DECISIONS.md`, `PROGRESS.md` | Sim (11/12/2026) | Salvos pelo responsável; etapa **confirmada** ("Confirmo", 11/12/2026) |

## Ajustes pós-Etapa 9 (11/12/2026)

| Item | Estado |
| --- | --- |
| `MapStaticAssets().AllowAnonymous()` (login sem CSS) | Fornecido; print do problema; **confirmado por relato** em 12/12/2026 (três `curl` com 200) |
| `_Layout.cshtml` do 9.5 (o do responsável era diferente) | Fornecido de novo; **sem relato** do resultado |
| Nova Home (busca, contagem, pendente mais antiga) | Fornecido; **por relato** ("Feito") |
| Decisão: MVP no ar antes do módulo de chaves | Do responsável (11/12/2026) |

## Etapa 8 — situação dos itens

| Item | Fornecido | Confirmado pelo responsável / evidência |
| --- | --- | --- |
| 8.1 Decisões (D-029) | Sim | Sim — itens 1 a 9 aprovados em 29/11/2026 ("Aprovo") |
| 8.2 Ajustes prévios (`return` no `Login`, `UseAuthentication()`, página de auditoria) | Sim | `dotnet build` e `dotnet test` (10 de 10): **saídas coladas**; verificações manuais **por relato**. Incidente da ordem dos middlewares diagnosticado com `curl` e corrigido (por relato) |
| 8.3 `MustChangePassword`, migração `AddMustChangePassword`, ações de auditoria, fábricas `ForUser*`, `AuditEntityTypes` | Sim | **Script da migração colado e revisado**; conferência no banco por **capturas de tela** (`boolean`, `NO`, `false`; administrador com `false`); `dotnet test` **17 de 17** e `has-pending-model-changes` sem mudanças: **saídas coladas** |
| 8.4a `UserAdministrationService.CreateAsync`, gerador de senha temporária, `CreateUserOutcome` (union), `Roles.Assignable` | Sim | `dotnet build` e `dotnet test` (**20 de 20**): **saídas coladas**. O serviço ainda não tem chamador |
| 8.4b `UsersController.Index`, view da lista e link "Usuários" (e `UserStatus`, `UserLockout.DeactivatedUntil`) | Sim | `dotnet build` e `dotnet test` (**25 de 25**): **saídas coladas**; SQL do console **colado e conferido** (uma só consulta); página aberta como `admin` por **captura de tela**. Acesso anônimo a `/Users`: exercitado no 8.4d (**por relato**) |
| 8.4c `Create` (GET e POST), `CreateUserViewModel` (request), `UserCreatedViewModel` (response), views `Create` e `Created`, `Roles.ToLabel` | Sim | Build da parte 1 **colado**; o restante (builds das partes 2 e 3 e testes manuais: criação do `porteiro1`, `Cache-Control`, validações, auditoria, SQL de `audit_events`) **por relato** ("foi certinho"), sem saídas coladas (conta gratuita). Incidente do `@` solto no Razor, corrigido |
| 8.4d Teste manual com um `Operator` real e prova de falha sem gravação parcial | Sim | **Por relato** ("deu bom"): acesso negado de `porteiro1` em `/Users` e `/Audit`, acesso normal em `/Deliveries`; falha forçada do evento desfez a criação (hipótese da transação confirmada). O número do `count` não foi informado; a reversão da edição temporária **não foi confirmada** |
| 8.5a Intervalo do cookie (1 min), `LastAdministratorRule` e testes | Sim | `dotnet build` e `dotnet test` (**31 de 31**): **saídas coladas** |
| 8.5b `DeactivateAsync`, `ReactivateAsync`, `DeactivateUserOutcome`, `ReactivateUserOutcome` | Sim | `dotnet build` e `dotnet test` (**31 de 31**): **saídas coladas**. Sem teste do serviço (integração declinada) |
| 8.5c Actions, `Deactivate.cshtml`, coluna "Ações" e mensagem única de login | Sim | `dotnet build` e `dotnet test` (**31 de 31**): **saídas coladas**. Aparência da lista: não informada |
| 8.5d Teste manual com `porteiro1` | Roteiro fornecido | Passos 1 a 7 **por relato** ("deu bom"); **SQL colado:** `lockout_end` = `9999-12-31 00:00:00 +00:00` e os eventos 6 e 7 em `audit_events`. Opcional (dois administradores, `LastFunctionalAdmin`) **pulado** |
| 8.6a `ChangeRoleAsync`, `ChangeRoleOutcome`, `UserRoleChanged`, `RoleUnchanged`, `CountFunctionalAdminsAsync` | Sim | `dotnet build` e `dotnet test` (**31 de 31**): **saídas coladas**. Sem teste do serviço (integração declinada) |
| 8.6b `ChangeRoleViewModel`, `ChangeRole` GET/POST, `ChangeRole.cshtml`, `Index.cshtml` ("Trocar papel", `Roles.ToLabel`) | Sim | `dotnet build` e `dotnet test` (**31 de 31**): **saídas coladas**. Abertura da tela e troca de papel: **por relato** ("deu certo") |
| 8.6c Teste manual de ponta a ponta (promover, rebaixar, mesmo papel, própria conta, papel forjado, auditoria) | Roteiro fornecido | **Por relato** ("deu bom, já tinha testado"). **Sem SQL colado** e **sem detalhe dos passos**; papel forjado e `LastFunctionalAdmin` (opcional cronometrado): **não informados** |
| 8.7a Alterar a própria senha (`ChangePassword` GET e POST, `ChangeOwnPasswordAsync`, `ChangeOwnPasswordOutcome` e 4 tipos de resultado, `ChangePasswordViewModel`, view, link "Alterar senha", `LoginViewModel.ToString`) | Sim | Concluído **por relato** (08/12/2026). Sem saídas coladas. Hipótese não verificada: o `ChangePasswordAsync` já troca o `security_stamp` |
| 8.7b Troca forçada (filtro MVC global que consulta `MustChangePassword`) | Sim (08/12/2026) | Aplicado, **por relato**. Comportamento exercitado no roteiro do 8.7d (09/12/2026, **por relato**): a conta com a senha temporária cai na tela de troca, `/Deliveries` pela barra de endereço volta à troca, "Sair" funciona e, depois da troca, as páginas abrem. **O código do filtro não foi visto pelo assistente** (arquivo não anexado) |
| 8.7c Redefinição pelo Admin: 8.7c-1 `ResetPasswordAsync`, `ResetPasswordOutcome`, `PasswordReset`; 8.7c-2 actions `ResetPassword` (GET e POST), `ResetPasswordConfirmationViewModel`, `PasswordResetViewModel`; 8.7c-3 views `ResetPassword` e `PasswordReset`, botão "Redefinir senha" no `Index`, texto do `Created` | Sim (09/12/2026) | `dotnet build` de cada parte **por relato** (sem saída colada); teste rápido de 5 passos **por relato**. **SQL colado:** evento 2 de `audit_events` = `UserPasswordReset`, 09/12/2026 22:23:36 UTC, `entity_id` do `porteiro1`, `old_values` e `new_values` vazios (o evento 1 é o `UserCreated` de 08/12/2026: o banco de desenvolvimento foi recriado antes) |
| 8.7d Roteiro de ponta a ponta (troca forçada, troca, sessão derrubada em até ~1 minuto, recusa da própria conta) e documentos | Roteiro fornecido | Roteiro **por relato** ("Deu bom"), sem detalhe por passo e sem SQL da segunda redefinição. Documentos atualizados em 09/12/2026 |
| 8.8a Testes: análise do 8.7 (D-029, item 9) | Sim (10/12/2026) | Sem lógica pura nova que justifique teste. O teste dos `ToString` com senha foi **proposto e recusado** pelo responsável (não gostou do formato, coleção de `object` com `yield`, e preferiu avançar); o filtro ficou sem teste (exigiria montar o contexto do MVC). Continuam 31 execuções. **`grep` colado:** a guarda `Should_Throw_When_DeliveryHasNoId` está no `DeliveryTransitionsTests` |
| 8.8b `checkpoints/STEP-08.md` (novo) e `ARCHITECTURE.md` (refeito, Etapas 1 a 8) | Sim (10/12/2026) | A salvar pelo responsável; seguiu com "Continuar", sem objeções. Inferência a conferir: o `ResetPasswordConfirmationViewModel` em `Models/Users` |
| 8.8c `ROADMAP.md`, `README.md`, `PROGRESS.md`, `DECISIONS.md`, `HANDOFF.md` | Sim (10/12/2026) | A salvar pelo responsável. **Etapa 8 confirmada em 10/12/2026** ("Confirmo"), com a ressalva do `LastFunctionalAdmin` |

## Etapa 7 — situação dos itens

| Item | Fornecido | Confirmado pelo responsável / evidência |
| --- | --- | --- |
| 7.1 Decisões (D-028) | Sim | Sim — itens 1 a 9 aprovados (23/11); D-026 decidido para a Etapa 7 em 27/11 (sem `DeliveryService`) |
| 7.2a Configuração em `IEntityTypeConfiguration<T>` | Sim | Por relato (conversa anterior); o script do 7.2 não trouxe `ALTER` fora de `audit_events` |
| 7.2 `AuditEvent` e migração `AddAuditEvents` (`20261124214236`) | Código e comandos | **Script colado e revisado**; `dotnet ef --version` 11.0.0 (colado); aplicada, conferência no banco por relato |
| 7.3 Auditoria do `Create` | Sim (dois `SaveChanges` em transação) | **Colado:** `SELECT` do evento da encomenda 52. A 1ª versão gravou `entity_id = '0'` (um só `SaveChanges`) e foi corrigida; guarda `RequiredId` e teste. Atomicidade e `DELETE` do evento antigo: por relato |
| 7.4 Auditoria da entrega | Sim | **Colado:** `SELECT` do evento 3 e a diferença de 1 µs (segunda chamada a `UtcNow`; corrigido). Teste das duas abas: não confirmado por consulta |
| 7.5 Auditoria do cancelamento | Sim | **Colado:** `SELECT` do evento 4 (três verificações verdadeiras) e `dotnet test` com 10 de 10 |
| Ponto de decisão do D-026 | Sim | Responsável concordou em 27/11/2026: não extrair `Deliver`/`Cancel` na Etapa 7 |
| 7.6a `AuditController`, filtro, consulta e ViewModels | Sim (5 arquivos) | `dotnet build` verde (colado, 27/11/2026) |
| 7.6b View e link no menu | Sim | Por relato (27/11): build ok, listagem e filtro funcionando; commit e push feitos |
| 7.7 Testes de integração (Testcontainers) | Preparados e **descartados** | Declinados pelo responsável em 28/11/2026 (custo × benefício); ver o D-028, revisões |
| 7.7 Fechamento (`STEP-07.md`) | Sim | Etapa confirmada pelo responsável em 28/11/2026, com a ressalva do critério 2 |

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
| 6.4b `SELECT` dos registros cancelados | Consulta | **Resultado colado (21/11):** ids 47 e 48 `Cancelled`, `cancelled_at_utc` e `cancelled_by_user_id` preenchidos, motivos "Teste cancelamento" e "Entrega na torre errada", `delivered_at_utc` e `collected_by_name` vazios. O `Trim` do motivo não ficou provado; o `UPDATE` do cancelamento segue sem log |
| 6.5c-1 `Index.cshtml`: coluna "Recebida em (Brasília)" com `CondominiumTime.ToLocal` (D-024, item 11) | Sim | Relato (21/11): "realizado o fix". Saída do `build` e conferência no banco **não** coladas |
| 6.5c-2 `Index.cshtml`: estados vazios (D-024, item 13), com o link "Limpar filtros" dentro do alerta | Sim | Relato ("Corrigido"). O responsável colou o bloco final, que **confere** com o esperado. A busca por `zzzz` não foi informada individualmente |
| 6.5c-3 `maxlength="200"` na busca e `filter.Search = NullIfBlank(filter.Search)` no início da `Index` (D-024, item 9) | Sim | Relato ("Deu bom, corrigido") |
| 6.5c-4 `fromText` e `toText` em `yyyy-MM-dd` (acréscimo ao plano; vale para o `value` do `<input type="date">` e para os links da paginação) | Sim | Relato ("deu bom"). O sintoma anterior (campo "De" em branco após filtrar) **não foi informado**. A leitura da query string com cultura invariante é **hipótese**, não testada. Print do responsável: navegador de desenvolvimento em inglês (EUA); os dos porteiros estarão em pt-BR (declarado) |
| `POST Deliver` com `[ValidateAntiForgeryToken]` (achado do 6.5c: o atributo tinha sido removido sem querer; `Create` e `Cancel` já o tinham) | Sim | Relato: corrigido. Teste do token removido (F12, erro 400) **não** informado |
| 6.5c-5 `Create.cshtml`: select do apartamento com `div.mb-3`, `<label>` e `<span asp-validation-for>` | Sim | Relato ("Divergências fechadas"). Testes do `999` forjado e do texto do rótulo (vem do `CreateDeliveryViewModel`, não enviado) **não** informados |
| Divergência `DeliverViewModel` × `DeliveryViewModel` | `grep` fornecido | **Resolvida em 21/11/2026:** o nome definitivo é `DeliveryViewModel` (informado pelo responsável; a saída do `grep` não foi colada). As linhas históricas do 6.3a e do adendo do D-025 mantêm o nome da época |
| 6.5d Coluna "Retirado por": `CollectedByName` no `DeliveryListItem`, no `Select` da `Index` e na tabela do `Index.cshtml` | Sim | Relato (21/11): "tudo certo". Saída do `build` e prints **não** colados; o nome do registro 46 na coluna não foi informado individualmente |
| 6.5d Escolha do que mostrar na listagem | Pergunta | **Decidida pelo responsável em 21/11/2026: opção (a)**, só "quem retirou" (`CollectedByName`), sem join. O funcionário fica para as Etapas 7 e 8 |
| 6.6a Testes unitários (`CondoPackages.Tests/DeliveryTransitionsTests.cs`: 4 métodos, 6 execuções com `[TestCase]`) | Sim | **Sim — saída do `dotnet test` colada (22/11):** `total: 6, failed: 0, succeeded: 6`; `Web` e `Tests` compilaram. Teste de mutação opcional e commit **não informados** |
| 6.6b Testes manuais (nome vazio e só espaços na entrega; justificativa vazia; `Trim`; token removido no `POST Deliver`; duas abas) | Roteiro fornecido (6 testes, com SQL de conferência) | Relato (22/11): "tudo certo" no banco. **Nenhuma saída, print ou SQL colado.** O responsável optou por não colar, para economizar mensagens |
| 6.6c `AsNoTracking` no `GET Cancel`; mensagem da exceção e `SetDeliverySummary(id, ...)` alinhados no `POST Cancel`; `;` final no `site.js` | Sim | Relato (22/11): "feito". Saída do `build`/`test` não colada. O comentário simplificado do `site.js` é **proposital** |
| 6.6c Duplicação `Deliver`/`Cancel` | Recomendação | **Não extraída.** Reavaliar na Etapa 7 (as cópias já tinham divergido em três detalhes, agora alinhados) |
| 6.6d Fechamento: `STEP-06.md`, `PROGRESS.md`, `HANDOFF.md`, `DECISIONS.md` | Sim | A salvar pelo responsável. **`ROADMAP.md` pendente:** não foi enviado, então não foi atualizado |

**Arquivos da Etapa 6 até agora:** `CondoPackages.Web/Models/Deliveries/Delivery.cs`, `Data/AppDbContext.cs`,
`Migrations/20261115131647_AddDeliveryAndCancellationFields.cs` e `.Designer.cs`, `Migrations/AppDbContextModelSnapshot.cs`,
`Models/Deliveries/DeliveryViewModel.cs` (novo no 6.3; arquivo presumido, citado antes como `DeliverViewModel`), `Views/Deliveries/Deliver.cshtml` (novo no 6.3),
`Controllers/DeliveriesController.cs` (actions `Deliver` e `Cancel`, `ConflictMessage`, `SetDeliverySummary`),
`Models/Deliveries/CancelViewModel.cs` e `Views/Deliveries/Cancel.cshtml` (novos no 6.4),
`Views/Deliveries/Index.cshtml` (alertas de `TempData` e botões da coluna "Ações"),
`wwwroot/js/site.js` (bloqueio de duplo envio), `Views/Deliveries/Create.cshtml` (atributo, a confirmar), `docs/DECISIONS.md` (D-025 e adendo do 6.3),
`docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/HANDOFF.md`.

**Arquivos do 6.5c e do 6.5d:** `Models/Deliveries/DeliveryListItem.cs` (6.5d), `Views/Deliveries/Index.cshtml`, `Views/Deliveries/Create.cshtml` e
`Controllers/DeliveriesController.cs` (`NullIfBlank` na busca e `[ValidateAntiForgeryToken]` no `POST Deliver`).

**Testes da Etapa 6:** automatizados: 4 métodos de NUnit sobre `TryMarkAsDelivered` e `TryCancel` (6 execuções), **passando** (22/11/2026, saída colada); sem pacote novo, sem banco. Manuais: 6.3 a 6.6b, ver a tabela acima (por relato).

**Lição do 6.2:** `IsRowVersion()` em fluent gerou uma coluna real em vez do `xmin`; o atributo `[Timestamp]` num `uint` é a
forma documentada pelo Npgsql. A revisão do script antes de aplicar evitou um token de concorrência inútil e silencioso.

**Lição do 6.3:** o `UPDATE ... WHERE id = @p4 AND xmin = @p5` no log do console é a prova concreta de que o token de
concorrência está ativo; ler o SQL gerado vale mais do que presumir. E a regra de estado fica na entidade
(`TryMarkAsDelivered`): o controller só pergunta e reage ao `true`/`false`.

**Lição do 6.4 e do 6.5b:** o `POST Cancel` repete o molde do `POST Deliver` (duas ocorrências: a duplicação foi mantida
de propósito, reavaliar no 6.6). O bloqueio do botão melhora a experiência, mas não é a defesa: a defesa é o `xmin` com o
`Try...`; uma chave de idempotência só faria diferença no `Create`, a única inserção. E o `site.js` do template usa jQuery
(já carregado por causa da validação), não JavaScript puro.


**Lição do 6.5c:** o `value` de um `<input type="date">` precisa ser `yyyy-MM-dd`, qualquer que seja o idioma do navegador; o
que a pessoa vê e digita (`dd/mm/aaaa` ou `mm/dd/yyyy`) é decidido pelo navegador. `max` não limita campo de texto
(`maxlength` limita). E comparar o código com o que os documentos afirmam achou uma proteção que faltava: o
`POST Deliver` estava sem `[ValidateAntiForgeryToken]`, embora os documentos dissessem que tinha.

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

- **Etapa 9 (11/12/2026):**
  - **Divergências da retomada (corrigidas ou registradas):** o `AuditController` e a view não tinham a correção que o 8.2 dava como
    feita (corrigido no 9.2); o D-021 falava em 19 testes e o `PROGRESS.md` em 9 (encerrado como declinado, D-030 item 4); a trava 7
    da reorganização ("sem política global") foi revista pelo D-030 item 1; chegaram 19 dos 20 anexos (faltou o
    `DeliveryTransitionsTests.cs`); o `GET Deactivate` era o único dos três GETs que não recusava a própria conta (corrigido no 9.5).
  - **Sem relato:** `dotnet test` do 9.4 (esperado 34) e a prova de mutação; as saídas do `grep` e das versões do Bootstrap (9.5); o
    resultado da medição dos cabeçalhos (9.6).
  - **Aberto:** o alvo dos eventos de usuário na auditoria mostra só "Usuário" (decisão do responsável); sem rate limiter por IP e
    sem CSP (Etapa 10); a hipótese de que a antifalsificação envia `X-Frame-Options` não foi confirmada.
  - **Estáticos:** a conclusão do 9.3 estava errada (login sem CSS para quem não está logado); correção `MapStaticAssets().AllowAnonymous()` fornecida, **sem relato** da aplicação nem do `curl`. Repetir em produção.
  - **LGPD:** a página `Privacy` foi removida; o texto de privacidade e a retenção são do condomínio.
- **Etapa 8 (29/11/2026):**
  - **Divergências da retomada** (D-029): a página de auditoria não mostrava o usuário, o `Login` GET sem `return`,
    `AppDbContext` × D-010 (resolvida mantendo o registro manual) e `UseAuthentication()` ausente — **corrigidas no 8.2**.
    **Resolvidas em 10/12/2026:** o `ARCHITECTURE.md` do disco era o de 08/12 (refeito no 8.8b) e o teste da guarda
    (`Should_Throw_When_DeliveryHasNoId`) está no `DeliveryTransitionsTests` (linha 99, `grep` colado; 7 execuções na classe).
  - ~~**Nenhuma conta real antes do 8.7:** `MustChangePassword` é gravado, mas nada o aplica até lá.~~ **Condição cumprida
    em 09/12/2026 (por relato):** o filtro do 8.7b aplica a flag e o roteiro do 8.7d passou. Ressalvas nos riscos
    aceitos do 8.7, abaixo. A decisão de criar contas reais continua sendo do responsável.
  - **Hipótese do 8.4d (o `UserManager` participa da transação explícita do `AppDbContext`):** **confirmada por relato**.
  - **Conferir com `git diff`** que a edição temporária da prova de falha (`EntityId` com 60 caracteres no `CreateAsync`) foi desfeita e não foi commitada. A cópia do serviço anexada em 06/12/2026 estava limpa; o arquivo foi reescrito no 8.5b.
  - ~~**A confirmar na documentação oficial (8.5):** intervalo de revalidação do cookie e bloqueio nativo no
    `PasswordSignInAsync`.~~ **Resolvido em 06/12/2026:** padrão de 30 minutos confirmado e escolhido 1 minuto; a recusa
    do login pela conta desativada foi provada no teste manual (8.5d). A ordem das verificações do `PasswordSignInAsync`
    não consta nas páginas de referência consultadas.
  - **Riscos aceitos do 8.5 (06/12/2026):** cookie antigo vale por até ~1 minuto; a contagem do serviço e o
    `LastFunctionalAdmin` não têm teste (só a regra pura); corrida entre dois `Admin`; a mensagem única esconde a dica
    "aguarde alguns minutos".
  - ~~**Rótulo dos papéis (aberto):** `Roles.ToLabel` devolve "Admin"/"Operator" (os documentos diziam
    "Administrador"/"Operador"); a `Index.cshtml` tem `RoleLabel` própria.~~ **Resolvido no 8.6 (06/12/2026):** vale o que está
    no código; a view usa `Roles.ToLabel` e a `RoleLabel` saiu.
  - **Riscos aceitos do 8.6 (06/12/2026):** a contagem do serviço e o `LastFunctionalAdmin` seguem sem teste e sem prova
    manual; usuário com número de papéis diferente de um vira `UnexpectedFailure`; a sessão cai em até ~1 minuto depois da
    troca; a prova manual do 8.6c foi só por relato, sem SQL colado.
  - **Riscos aceitos e observações do 8.7 (09/12/2026):**
    - **Administrador do bootstrap sem troca forçada:** o `IdentityBootstrap` cria a conta sem `MustChangePassword`, então
      ela entra direto. A senha fica na configuração (User Secrets, ou variável de ambiente na hospedagem) até ser trocada
      e removida. Mantido como está por decisão de 09/12/2026; procedimento na Etapa 10 (trocar em "Alterar senha" no
      primeiro login e remover `Bootstrap:AdminPassword`). A alternativa de uma linha (`MustChangePassword = true` no
      bootstrap, só vale para banco novo) fica para reavaliar. A senha de desenvolvimento foi compartilhada em conversa.
    - **O `Admin` que redefine conhece a temporária** até a pessoa trocá-la; o rastro é o evento `UserPasswordReset`.
    - **F5 na tela da senha redefinida** reenvia o POST e gera outra senha (a anterior deixa de valer); a tela avisa.
    - **`UpdateSecurityStampAsync` na redefinição** talvez seja redundante (hipótese pelo código-fonte do Identity, **não
      verificada**); mantido por ter sido aprovado no D-029.
    - **`ChangeOwnPasswordAsync`** grava a senha e depois a flag, sem transação: se a segunda gravação falhar, a senha já
      mudou e a flag continua ligada (direção segura: a pessoa troca de novo).
    - ~~**Filtro do 8.7b:** o assistente nunca viu o código, só o comportamento por relato.~~ **Resolvido em 10/12/2026:**
      código anexado e conferido; bate com o `ARCHITECTURE.md`.
    - **Auditoria:** o evento da primeira redefinição foi confirmado por SQL; o da segunda (roteiro da sessão derrubada)
      não foi consultado. Sem teste automatizado do serviço (integração declinada).
  - **Divergências da retomada de 09/12/2026:** o `PROGRESS.md` estava atrasado em relação ao `HANDOFF.md` (corrigido neste
    fechamento); a lista de anexos do HANDOFF tinha 20 arquivos e chegaram 19, sem o `Program.cs`; o D-029 lista as escolhas
    A, B, C e E, sem a D.
  - **Divergências da retomada de 10/12/2026 (corrigidas no 8.8):** o `ROADMAP.md` (08/12) ainda dava o 8.7c como próximo;
    o `ARCHITECTURE.md` não tinha a redefinição nem as dependências `NUnit.Analyzers` e `coverlet.collector`; a seção 4 do
    `HANDOFF.md` não listava `PasswordReset` e `PasswordResetViewModel` entre os modelos com `ToString` próprio; o D-019
    tinha a redação invertida (`createResult` × `roleResult`); chegaram 18 dos 20 anexos (o `README.md` e o filtro vieram
    depois).
  - **Achados de 10/12/2026 (não bloqueiam):** o `_Layout.cshtml` carrega `bootstrap.min.css` e `flatly.min.css` (este
    depois do `site.css`; CSS duplicado se o tema for um Bootstrap completo, hipótese), conferir na Etapa 9; há um `.trx` em
    `CondoPackages.Tests/TestResults/` com o caminho da pasta pessoal: conferir com `git check-ignore -v` que a pasta está
    fora do Git (não informado).
  - **Risco aceito (10/12/2026):** nenhum teste protege os `ToString` que escondem a senha (teste proposto e recusado).
  - **Pendência estrutural (referida no `DECISIONS.md`; em 10/12/2026 passou para o refactor de pastas pós-MVP):** mover para `Services/Users` os tipos de resultado que ainda estão
    em `Models.Users` (ao menos `UserNotFound` e `CannotActOnOwnAccount`; conferir os demais), em passo próprio, respeitando
    as nove travas da reorganização. Junto, limpar as linhas em branco de `UserNotFound.cs` e `UnexpectedFailure.cs` e
    padronizar a declaração do `UnexpectedFailure` (os outros tipos usam `()`).
  - **Convenção (06/12/2026):** um tipo por arquivo, com o nome do arquivo igual ao do tipo.
  - **Reorganização futura de pastas (Copilot):** registrada nas "Decisões pendentes" do `DECISIONS.md`, com nove travas.
    Momento definido em 10/12/2026: **depois do MVP**.
  - **Item 4 do D-029 revisto no 8.4b:** a desativação grava `UserLockout.DeactivatedUntil` (e não `MaxValue`), por causa da
    precisão de microssegundos do PostgreSQL (como o Npgsql arredonda não foi verificado).
  - **Risco aceito (8.4b):** nenhum teste protege o `>=` do `ToUserStatus`; gatilho para reabrir no D-029.
  - **Risco aceito (8.4c):** `switch` com `_ => throw` e sem `WarningsAsErrors`: um resultado novo da union não tratado vira erro em execução (gatilho no D-029).

- **Divergências entre documentos e código (estado em 20/11/2026):**
  - **Resolvidas no 6.3a** (confirmado em conjunto por relato): o controller usa `CreateDeliveryViewModel` e `Add` (não
    `AddRange`); a linha duplicada de `CollectedByName` no `AppDbContext` foi removida. O link do menu está aplicado
    (rótulo "Listar encomendas", não "Encomendas").
  - **Corrigidas no 6.5c (21/11/2026, por relato):** `Create.cshtml` (select do apartamento com `div.mb-3`, `<label>` e
    `<span asp-validation-for>`); `Index.cshtml` (data em horário de Brasília, cabeçalho "Recebida em (Brasília)", textos
    dos estados vazios, `maxlength` no campo de busca e "Limpar filtros" dentro do alerta); `filter.Search` agora passa
    por `NullIfBlank` (Trim) no início da `Index`. Acréscimos descobertos no caminho: datas dos filtros em `yyyy-MM-dd` e
    `[ValidateAntiForgeryToken]` no `POST Deliver`.
  - **Migrações:** carimbos `20261110220758_AddPackageRegistrationFields` (22:07) e
    `20261110223256_RenamePackagesTableToDeliveries` (22:32), ambos de 10/11, contra a refação datada de 09/11 nos
    documentos; conteúdo ainda não revisado numa conversa. Conferir com
    `dotnet ef migrations script AddIdentity RenamePackagesTableToDeliveries --project CondoPackages.Web` (não bloqueia:
    as colunas foram conferidas no banco).
  - **`DeliveryStatus.cs`:** anexado em 21/11/2026 (`Pending`, `Delivered`, `Cancelled`, como nos documentos).
    `DeliveryStatusExtensions.cs` (`ToLabel()`) continua não visto.
  - **`DeliverViewModel` × `DeliveryViewModel` (resolvida em 21/11/2026):** o nome definitivo é `DeliveryViewModel`, o que
    o controller já usava nas duas actions `Deliver`. Os documentos atuais foram ajustados; o nome do arquivo `.cs` foi
    presumido igual ao da classe, não confirmado.
  - **Resolvidos no 6.6c (22/11/2026, por relato):** `GET Cancel` com `AsNoTracking`; `POST Cancel` alinhado ao `POST Deliver`
    (mensagem da exceção e `SetDeliverySummary(id, ...)`); `;` final no `site.js`. O comentário simplificado é proposital.
  - **Redação:** "nunca `[property: ...]`" vale só para atributos de **validação**; `[property: Display]` (rótulo) é correto.
  - ~~`docs/ARCHITECTURE.md` parado na Etapa 3~~ **refeito em 28/11/2026** (Etapas 1 a 7).
- **Pedido do responsável (acréscimo ao plano), decidido em 21/11/2026 (6.5d, opção (a)):** a listagem passa a mostrar
  **quem retirou** (`CollectedByName`, uma coluna, sem join). O funcionário que registrou ou entregou (join com
  `AspNetUsers`) fica para as Etapas 7 e 8, quando cada porteiro tiver conta própria. O botão "Editar" **não** está no
  escopo (`Delivered` e `Cancelled` são estados finais, D-025); "Entregar" e "Cancelar" já existem (6.5a).
- **Chave de idempotência (adiada):** só para o `Create` (a única inserção; exigiria coluna, índice único e migração).
  Reavaliar na Etapa 9 se aparecer duplicidade real. Ver o adendo do 6.5 em `DECISIONS.md`.
- **Duplicação `Deliver`/`Cancel`:** **decidido em 27/11/2026: não extrair na Etapa 7** (D-026; gatilhos para reabrir em `DECISIONS.md`).
- **Testes automatizados:** `dotnet test` de 27/11/2026, **saída colada: 10 de 10** (4 métodos de `Delivery`, 6 execuções, e 4 de `AuditEventsTest`). Os 9 testes do ViewModel (D-021) seguem **adiados**, com revisão antes da Etapa 9. O ramo de `DbUpdateConcurrencyException` não terá teste (D-025, item d).
- **Índices da listagem:** adiados; reavaliar com `EXPLAIN` se o volume crescer (a busca `ILIKE '%texto%'` não usa um
  índice B-tree comum).
- **Fuso do condomínio:** fixo em `CondominiumTime` (`America/Sao_Paulo`); tornar configurável se necessário; garantir
  `tzdata` na produção (Etapa 10).
- **Nome do tipo de paginação:** o código usa `PagedResponseOffSet`; renomear para `Offset` é opcional (commit próprio).
- ~~Versões dos pacotes~~ **superado em 23/11/2026:** projeto em .NET 11 e pacotes `11.0.0` sem trava exata (revisão do D-002); `dotnet-ef` 11.0.0 (conferido em 24/11/2026). Resta o suporte ao .NET 11 no Render (Etapa 10).
- ~~**`Program.cs` não chama `UseAuthentication()`** (o `ROADMAP`, passo 3.2, diz que chama). Hipótese: o `WebApplication` a insere sozinho desde o .NET 7 (o login funciona). Considerar chamá-la de forma explícita antes de `UseAuthorization()`.~~ **resolvido no 8.2 (29/11/2026):** a chamada explícita existe no `Program.cs`.
- Bootstrap exige migrações aplicadas antes da primeira execução; cuidado com testes de integração que subam o host
  (Etapa 9); procedimento de produção na Etapa 10.
- ~~Sem política global de autorização nem `AutoValidateAntiforgeryToken`~~ **resolvido no 9.3 (11/12/2026)**; forwarded headers no Render
  (Etapa 10); `AddDefaultTokenProviders()` se a Etapa 8 precisar de tokens.
- Acesso do `Operator`, bloqueio por tentativas e logout isolados: não exercitados individualmente (Etapas 8 e 9). Hoje só
  existe o administrador; **cada porteiro precisa de conta própria** para o rastreio por usuário fazer sentido (Etapa 8).
- ~~Página `Privacy` do template ainda em inglês e sem conteúdo real.~~ **Removida no 9.5 (11/12/2026).**
- ~~Preferência por `IEntityTypeConfiguration<T>`~~ **resolvida no 7.2a** (por relato; nota do D-010).
- ~~Possível service para as regras de entrega e cancelamento~~ — **resolvido em 15/11/2026 (D-025, item e):** as regras
  ficam em `TryMarkAsDelivered` e `TryCancel` na própria `Delivery`, sem `DeliveryService`; reavaliar na Etapa 7 só se a
  auditoria pedir mais. A auditoria da Etapa 7 precisa ser gravada na mesma transação da operação (refinado no D-028: o `Create`
  usa transação explícita com dois `SaveChanges`; entrega e cancelamento, um só).
- A listagem não mostra "registrado por" (nem o funcionário que entregou); avaliar a propriedade de navegação nas
  Etapas 7 e 8 (6.5d decidiu mostrar só "quem retirou").
- **Ambiente dos porteiros (Etapa 10):** os navegadores estarão em português do Brasil (declarado pelo responsável). O
  formato do campo de data (`dd/mm/aaaa`) depende do idioma do navegador, não do sistema; no navegador de desenvolvimento
  (inglês, EUA) o campo aparece como `mm/dd/yyyy`. Registrar na documentação de implantação.
- **Propostas de 21/11/2026 (não aprovadas):** **D-026** (services só com gatilho concreto: `DeliveryService` na Etapa 7,
  `UserAdministrationService` na Etapa 8; `TimeProvider` injetado nos services, `FakeTimeProvider` só quando existir o
  primeiro service que leia o relógio) e **D-027** (relatório mensal `.xlsx` com ClosedXML, sugerido como Etapa 8B; ver
  a estrutura de pastas e os cuidados no D-027). **Pergunta sem resposta:** o mês do relatório é de encomendas recebidas,
  entregues ou com movimento (inclusive canceladas)? **Atualização (17/12/2026):** o D-027 foi aprovado e o critério é a data de recebimento (ver o D-027).
- **Contas dos porteiros (intenção do responsável):** somente o `Admin` cria as contas dos `Operator` (Etapa 8); detalhes
  em aberto em "Decisões pendentes" do `DECISIONS.md`.
- Em aberto (futuro): retenção de dados/LGPD, backup e plano de hospedagem.
- Pendência herdada: salvar o `PROMPT.md` em `docs/PROMPT.md`. O `.csproj` de testes (15/11) **não** lista `NSubstitute` nem `Testcontainers.PostgreSql`; `Microsoft.NET.Test.Sdk` é 18.12.0 (não 18.11.0).
- **Pendência de negócio nova (D-025):** como corrigir uma entrega registrada por engano, já que `Delivered` é estado final (ver `DECISIONS.md`, "Decisões pendentes").

- **Etapa 7 (27/11/2026):**
  - ~~Bootstrap~~ **resolvido em 27/11/2026:** a correção do `roleResult` foi aplicada e commitada (por relato).
  - **Duplicidade de eventos:** a consulta `HAVING count(*) > 1` **veio vazia em 28/11/2026** (por relato); o teste das
    duas abas com a auditoria ligada continua sem saída colada.
  - **Testes de integração (7.7):** **declinados por ora** (28/11/2026). A atomicidade da auditoria fica sem teste
    automatizado; só a falha no `Create` foi provada (por relato). A prova manual no `Deliver` e no `Cancel` não foi
    feita. Reabrir na Etapa 9 ou antes do deploy (ver o D-028, revisões).
  - **Retenção, reforço no banco e Render com .NET 11:** ver o D-028 e as "Decisões pendentes" do `DECISIONS.md`.
  - **Quem agiu:** a página de auditoria (7.6b) mostrará o usuário (join com `AspNetUsers`); a listagem de encomendas
    continua sem essa coluna.
  - **Lições:** o `Create` precisa de dois `SaveChanges` (o `Id` nasce no `INSERT`); uma variável `nowUtc` só por
    operação; o filtro de ação não pode se chamar `Action` (valor de rota do MVC).

## Próxima ação

1. A Etapa 14 está concluída por relato (16/12/2026). Falta o PR na `dev` (o commit do 14.B.5 já foi enviado) e a decisão do responsável sobre o merge da `dev` na `main` e o deploy (Etapas 11 a 14).
2. **Antes de publicar o código da Etapa 14, aplicar a migração `AddDeliverySignatures` no banco do Render.** Depois do deploy, conferir em produção: a troca forçada da senha temporária, uma entrega com foto e a exibição da imagem para `Operator` e `Admin`.
3. Antes de dados reais: `checkpoints/STEP-10.md`, seção 5; a retenção das imagens; o espaço do banco (~3,5 MB por foto).

4. Conferir no painel: senha do administrador trocada, `Bootstrap__AdminPassword` removida e plano do banco.
5. Pendências herdadas: `git diff` da prova de falha do 8.4d; `TestResults/` no `.gitignore`; `_Layout.cshtml` antigo;
   limpeza de `UserNotFound.cs` e `UnexpectedFailure.cs`.
6. **Relatório `.xlsx` (Etapa 8B, D-027): concluído em 17/12/2026, por relato e com ressalvas** (ver "Etapa atual" e `checkpoints/STEP-08B.md`). Falta: PR e merge do ramo `feat/deliveries-relatory-xlsx` (decisão do responsável); `dotnet list CondoPackages.Web package --include-transitive` e `--vulnerable` (licenças e vulnerabilidades); conferir o `.csproj` (ClosedXML 0.105.1 fixo); gerar o `.xlsx` no contêiner (`aspnet:11.0`, sem fontes), junto com a validação da migração `AddDeliverySignatures` no Render; retenção do arquivo baixado (responsável pelo condomínio). Texto original da ideia, mantido como histórico: O responsável quer uma tela nova com o filtro de status e um intervalo de datas de no máximo 1 ano, gerando o arquivo na hora para download, sem guardar no servidor e sem histórico. Biblioteca recomendada: **ClosedXML** (0.105.1 no NuGet em 16/12/2026; pacote netstandard2.0/2.1, sem .NET 11 declarado; API pública ainda instável, então fixar a versão e ler as notas; no Linux pode faltar fonte, então evitar `AdjustToContents` ou testar no contêiner do Render). Descartadas: EPPlus (Polyform Noncommercial, com licença paga para empresa), MiniExcel (exagero para o volume), OpenXML SDK direto (verboso) e CSV (alternativa do framework, com armadilhas no Excel em português). **Licença do ClosedXML confirmada em 17/12/2026:** MIT na página do NuGet (0.105.1); as licenças das dependências transitivas seguem pendentes. Teste a prever: o texto `=1+1` gravado como texto, sem virar fórmula. **Decisões (fechadas em 17/12/2026, ver o D-027; a lista abaixo é a original, com as recomendações):** (1) qual data filtra (recomendado: recebimento, como a listagem); (2) quem baixa (`Operator` e `Admin` ou só `Admin`); (3) auditar a exportação (quem, quando, filtro e número de linhas, sem dado pessoal; recomendado); (4) colunas (sem `Description`; incluir ou não quem registrou e quem entregou); (5) "até 1 ano": ano de calendário ou 366 dias, datas obrigatórias, validação no servidor. Resposta com `Cache-Control: no-store`. As chaves (Etapa 15) também terão relatório: não generalizar o código do relatório antes da hora, mas considerar isso na estrutura. A retenção e a LGPD do arquivo baixado seguem com o responsável pelo condomínio.
7. **Ordem de trabalho combinada em 16/12/2026:** (1) relatório `.xlsx` (**concluído em 17/12/2026**); (2) módulo de chaves (Etapa 15, que também terá relatório); (3) **otimização das imagens com Magick.NET, por último** (D-036; proposta do responsável, não aprovada; ver `ImageMagick.md`). Pontos já levantados para o item 3: orientação EXIF antes de remover os metadados, limites de recursos contra imagem maliciosa, versões antigas do pacote com avisos de segurança de severidade alta, suporte ao sistema da imagem Docker e ao .NET 11, licença **não confirmada**. A entrada segue validada pelo `SignatureImageValidator` (JPEG e PNG); o `content_type` gravado passaria a ser o do resultado. A entrada em `Propostas` do `ROADMAP.md` já foi feita.

8. **Achado do 8B:** remover (ou decidir manter) a sobrecarga `DeliverAsync(actor, id, name)` sem assinatura no `DeliveryService`, depois de conferir os usos no Rider.