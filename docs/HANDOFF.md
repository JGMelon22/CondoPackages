# Handoff — CondoPackages (retomada, progresso e decisões)

_Última atualização: 18/12/2026._ Este é o **documento único** de retomada: reúne o estado atual, o progresso real com as pendências, as decisões vigentes e a
próxima tarefa. Complementos: `ROADMAP.md` (etapas), `ARCHITECTURE.md` (só o que existe), `checkpoints/STEP-XX.md` (resumo por etapa) e `archive/`
(histórico: cópias integrais do `HANDOFF.md`, do `PROGRESS.md` e do `DECISIONS.md` de antes da unificação, com o registro passo a passo das Etapas 4 a 14 e o texto
completo das decisões).

**Etapas 1 a 14 e 8B concluídas** (da 12 em diante e a 8B, por relato). Pilha **.NET 11 / EF Core 11**. **A próxima é o módulo de chaves das áreas comuns** (Etapa 15), que
também terá relatório. **Escopo aprovado em 18/12/2026 (D-037, seção 7); 15.1 e 15.2 feitos, por relato:** o próximo passo é o 15.3. Por último, a otimização das imagens com Magick.NET (D-036).

> **Nomes de código (D-023):** `Package` virou `Delivery` em 09/11/2026 (tabela `deliveries`, enum `DeliveryStatus`). O projeto e o banco continuam
> `CondoPackages`/`condopackages_dev`. Os checkpoints antigos mantêm os nomes da época.

## 1. Objetivo, ambiente e preferências

Sistema web simples de **controle de encomendas** da portaria de um condomínio, para substituir o caderno físico. Porteiros (`Operator`) e administradores (`Admin`)
registram, consultam e entregam encomendas, com auditoria. Foco exclusivo em encomendas.

- **Stack:** C#, ASP.NET Core 11 **MVC (Controllers + Views, não Razor Pages)**, Bootstrap, EF Core 11 + PostgreSQL (Npgsql), Identity com cookies, NUnit, Git; publicado no Render com Docker (PoC). Sem frontend separado, API independente, microsserviços, filas, cache, CQRS ou abstrações sem necessidade.
- **Ambiente:** somente Claude Web gratuito. O assistente **não** acessa o meu computador, não roda comandos, não faz commit nem deploy. Eu crio os arquivos e rodo tudo (JetBrains Rider). Nunca pedir senhas, tokens, strings de conexão reais nem dados reais de moradores.
- **Como trabalhar:** português do Brasil; passos pequenos, parando ao fim de cada um; sugerir o commit em português com prefixo Conventional Commits (D-014). Sou desenvolvedor back-end e uso a conversa como tutor: explicar o porquê.
- **Preferências:** soluções **simples** e proporcionais ao porte (testes e abstrações complexas já foram rejeitados; "menos é mais"). Economizar mensagens e tokens: não pedir a saída de comandos de baixo risco que eu já relatei como "ok"; registrar "por relato" e seguir. Testes: NUnit, AAA, `Should_ExpectedBehavior_When_StateUnderTest`. Documentos: **um único** para handoff, progresso e decisões; se ficar menor, está assumido.

## 2. Estado em uma olhada

- **Publicação (PoC):** Render com Docker, a partir do ramo `dev` (**não existe `main` por ora**). Por relato (17/12/2026), as Etapas 11 a 14 e a 8B estão publicadas. Sem persistência do Data Protection e sem backup (D-031); sem dados reais. **Sem relato específico:** as migrações `AddDeliverySignatures` e a do módulo de chaves (15.1) no banco do Render e um `.xlsx` gerado em produção.
- **Funciona:** login e papéis; cadastro, listagem com filtros e paginação, entrega (com foto da assinatura obrigatória) e cancelamento, com `xmin` e auditoria; detalhes da encomenda; auditoria (só `Admin`); usuários (listar, criar, desativar, reativar, trocar papel, redefinir senha); alterar a própria senha e troca forçada da temporária; relatório de encomendas em `.xlsx` (só `Admin`).
- **Não existe:** testes de integração (D-028), testes da orquestração dos serviços, módulo de chaves, otimização das imagens.
- **Serviços (D-034):** `IUserAdministrationService` e `IDeliveryService` (`AddScoped`). `DeliveriesController`, `HomeController` e `ReportsController` não usam o `AppDbContext`; `UsersController` e `AuditController` ainda o consultam (só leituras).
- **Filtros globais:** só o `RequirePasswordChangeFilter`. O `AutoValidateAntiforgeryToken` global foi retirado de propósito em 16/12/2026: cada ação de escrita leva `[ValidateAntiForgeryToken]`.
- **Contas:** existem o administrador do bootstrap e contas de teste. Criar contas reais é decisão do responsável (a condição do D-029 foi cumprida).
- **Banco de desenvolvimento:** PostgreSQL 18.6 em Docker (`localhost:5432`, `condopackages_dev`, usuário `postgres`, só desenvolvimento); 9 migrações (até a do módulo de chaves, 15.1, por relato).
- **Testes:** 70 execuções esperadas (52 + 7 do `ValidApartmentAttributeTests` + 11 dos testes do módulo de chaves, de 18/12/2026), "verdes" por relato (71 se o teste opcional `DeliveryReportWorkbookTests` entrou, o que não foi informado), em `Audit/`, `Deliveries/` e `Users/`. Só lógica pura. O `AuthorizationRulesTests` não existe no repositório (risco assumido, D-032).

## 3. Próxima tarefa

1. **Módulo de chaves das áreas comuns (Etapa 15): escopo aprovado em 18/12/2026 (D-037, seção 7). 15.1 e 15.2 feitos, por relato. Próximo passo: 15.3 (controller e telas), pedindo antes os arquivos de tela que faltam e o nome real do valor da academia/sauna no `KeyArea` (`GymSauna` ou `SaunaGym`: o responsável citou os dois).** Terá relatório próprio (15.4); reaproveitar o padrão do relatório de encomendas (`ReportsController`, `ExportReportAsync`, classe pura com o ClosedXML) **sem generalizar antes da hora**. Depois: a otimização das imagens (D-036, `ImageMagick.md`).
2. **Deploy (sem relato):** confirmar as migrações `AddDeliverySignatures` e a do módulo de chaves (nesta ordem) no banco do Render, uma entrega com foto, a imagem para `Operator` e `Admin`, a troca forçada da senha temporária e **o `.xlsx` gerado em produção** (imagem sem fontes).
3. **Pendências da 8B:** `dotnet list CondoPackages.Web package --include-transitive` e `--vulnerable` (licenças e vulnerabilidades); o `.csproj` traz `Version="0.105.1"` (conferido em 18/12/2026), que no NuGet é versão **mínima**, e não exata: para fixar de verdade seria `[0.105.1]` (decisão do responsável); decidir se o teste opcional do `=1+1` fica.
4. **Antes de dados reais:** seção 6 (pendências de negócio) e `checkpoints/STEP-10.md`, seção 5.
5. Opcional, fora de etapa: um teste por reflexão que falhe se alguma ação de escrita estiver sem `[ValidateAntiForgeryToken]`.
6. **Correção pequena aprovada (18/12/2026, fora da Etapa 15, antes do 15.4):** tornar `ListForReportAsync` privada e retirá-la de `IDeliveryService`, como o D-027 diz (hoje ela é pública e está na interface, e quem a chamar obtém os dados do relatório sem auditoria).

## 4. Convenções e lições que valem no dia a dia

**Código**

- **Um tipo por arquivo**, com o nome do arquivo igual ao do tipo. Resultados do serviço são **unions** (uma por operação),
  consumidas por `switch` com braço final `_ => throw new UnreachableException(...)`.
- **O serviço é a fronteira do Identity:** traduz os códigos de erro e registra os inesperados no log; controllers só
  conhecem o vocabulário próprio. Transação explícita onde há mais de um `SaveChanges`; **uma variável `nowUtc` por operação**.
- **Um modelo por direção:** ViewModel de entrada (request) só com o que a pessoa digita; modelo de saída (response) separado
  e nunca parâmetro de action. **Sem override de `ToString` (D-034):** modelo de **entrada** com senha é `class` (o `ToString` de um `record` imprime tudo, e o MVC registra os argumentos de action no nível `Trace`); os `record` de saída com senha temporária não têm override: nunca logar nem interpolar.
- **Serviços (D-034):** cada serviço fica atrás de uma interface em `Services/<Área>/`, ao lado da implementação, e é registrado com `AddScoped`; os valores padrão de parâmetros opcionais (`CancellationToken = default`) ficam na interface. O controller cuida de `ModelState`, usuário logado, view e mensagem; o serviço, de regra, transação e auditoria. Resultado com mais de um desfecho é union (`DeliveryNotFound` e `DeliveryConflict` são casos compartilhados). `ListAsync` ajusta o próprio filtro (contrato documentado na interface). **Erro de registro no DI só aparece ao abrir a tela**: build e testes não o pegam.
- **Senha temporária:** só aparece na resposta do POST que a cria, sem redirecionar, sem `TempData` e com `[ResponseCache(NoStore
  = true, Location = ResponseCacheLocation.None)]` (que só escreve cabeçalhos). Vale também para a redefinição pelo `Admin` (8.7c); F5 nessa página reenvia o POST e gera
  outra senha (a tela avisa).
- Trocar a senha troca o `security_stamp`: depois de `ChangePasswordAsync`, **reemitir o cookie** com `RefreshSignInAsync`. O
  Identity não proíbe repetir a senha atual: a regra "nova ≠ atual" é nossa.
- Filtro global, e não middleware, para a troca forçada (o middleware pegaria os arquivos estáticos). Todo controller novo
  precisa do seu `[Authorize(Roles = ...)]`: a política de *fallback* (autenticado) cobre o esquecimento do `[Authorize]`, mas não substitui o papel. **Toda ação que altera dados leva `[ValidateAntiForgeryToken]`: não há filtro global** (decisão de 16/12/2026). Os arquivos estáticos são liberados com `MapStaticAssets().AllowAnonymous()` (sem isso, a tela de login fica sem CSS).
- A ordem do pipeline é `UseRouting`, `UseAuthentication`, `UseAuthorization` (trocar faz o login "funcionar" e toda página
  protegida redirecionar ao login).
- Atributos de validação em record posicional vão nos parâmetros (`[param: ...]`), nunca `[property: ...]`; o rótulo
  (`[property: Display]`) fica na propriedade. `@` literal no Razor é `@@`. O filtro de ação não pode se chamar `Action`
  (valor de rota do MVC). `Add` não acessa o banco: `AddAsync` é desnecessário.
- Uma configuração nova do EF precisa ser registrada à mão no `OnModelCreating` (D-010). Entidade nova também precisa do `DbSet` (sem ele, `dbContext.X` não compila, embora a migração saia certa).
- **Upload da assinatura (D-035):** o serviço lê o `Stream` com `SignatureImageValidator.ReadWithinLimitAsync` (para ao passar de 5 MiB), confere o tipo pelos primeiros bytes e grava a assinatura no segundo `SaveChanges` da mesma transação; a ação que serve a imagem define `nosniff` e `no-store`. `FindAsync` com `CancellationToken` exige `new object[] { id }` (um objeto anônimo vira valor de chave).
- **Relatório (D-027):** o download é **POST** com `[ValidateAntiForgeryToken]` e `no-store`, porque grava na auditoria; `ReportsController` só `Admin`; a orquestração fica em `DeliveryService.ExportReportAsync` (consulta privada, `DeliveryReportWorkbook.Build`, evento, arquivo), e a regra do período em `DeliveryReportPeriod`. Todo texto vai como célula de texto, com larguras fixas (sem `AdjustToContents`). `SixLabors.Fonts` só como dependência transitiva, **nunca referência direta**. Não generalizar para o relatório de chaves antes da Etapa 15.
- **Views** ficam em `Views/<NomeDoController>/<Action>.cshtml`: uma view em outra pasta dá `The view '...' was not found` só em tempo de execução, e o build não avisa.

**Banco e migrações**

- Revisar o conteúdo de **toda** migração antes de aplicar (`dotnet ef migrations script <de> <para>`); depois conferir as
  colunas em `information_schema.columns`. `has-pending-model-changes` compara com o snapshot, não com o banco, e não detecta
  migração vazia. Nunca apagar migração à mão: usar `dotnet ef migrations remove` (só se ainda não aplicada).
- Token de concorrência no Npgsql: `[Timestamp]` num `uint` (o `IsRowVersion()` gerou uma coluna real). O nome da coluna vem do
  nome da propriedade. `timestamptz` exige `DateTime` com `Kind = Utc`.
- `<input type="date">` precisa de `yyyy-MM-dd` no `value`. `maxlength` limita texto; `max` não.
- O `.gitignore` ignora pastas chamadas `packages`: não crie pastas com esse nome.

**Método**

- Documento não é estado real: **confira o código**, não só o texto. Em 15/12/2026 o `Program.cs` não registrava os dois filtros globais que o `ARCHITECTURE.md` dizia existir: ao ler documento que afirma proteção global, confira o `Program.cs`. Saída vazia de comando precisa ser entendida antes de
  concluir. Um teste só protege uma decisão se falhar quando ela for violada. Um `[TestCase]` com dois casos conta duas
  execuções.
- Uma foto de câmera de celular tem ~3,5 MB (medição do responsável): o espaço do banco é o limite real do recurso.
- Não supor o conteúdo de um arquivo que não foi enviado: em 17/12/2026 o `ToLabel()` de `AuditAction` foi suposto com `throw` e tinha fallback. Peça o arquivo.
- Um componente de validação pode aprovar tudo sem que nada acuse: o `ValidApartmentAttribute` (D-022) era sempre verdadeiro desde que foi criado, e só apareceu ao ler o arquivo para reaproveitá-lo. Ao reaproveitar um atributo ou regra, leia o código e teste um valor inválido.

## 5. Comandos (na raiz do repositório)

```bash
dotnet build
dotnet test
dotnet run --project CondoPackages.Web
dotnet ef migrations has-pending-model-changes --project CondoPackages.Web
dotnet ef migrations add <Nome> --project CondoPackages.Web
dotnet ef migrations script <de> <para> --project CondoPackages.Web      # revisar antes de aplicar
dotnet ef database update --project CondoPackages.Web
dotnet user-secrets list --project CondoPackages.Web | cut -d= -f1       # só os nomes das chaves
```

Os User Secrets só são carregados em `Development`. Aplicar as migrações **antes** de executar a aplicação (o bootstrap
consulta os papéis ao subir).

## 6. Progresso, ressalvas e pendências

**Etapas concluídas** (detalhe em `checkpoints/STEP-XX.md`)

- **1 a 4** (01/11 a 08/11/2026): fundação, PostgreSQL e EF Core, Identity e autorização, cadastro (testes adiados, D-021).
- **5** Listagem, pesquisa e filtros (12/11); **6** Entrega e cancelamento (23/11); **7** Auditoria (28/11, com a ressalva do critério 2); **8** Usuários (10/12, com a ressalva do `LastFunctionalAdmin`); **9** Revisão de segurança e testes (11/12); **10** Implantação no Render, como PoC (12/12); **11** Reorganização de pastas (13/12); **12** Polimento visual (13/12); **13** Serviços com interface, D-034 (15/12); **14** Detalhes e assinatura, D-035 (16/12); **8B** Relatório `.xlsx`, D-027 (17/12, com ressalvas). Todas em grande parte **por relato**, sem as saídas dos comandos coladas.
- **Em andamento — 15** Módulo de chaves: escopo aprovado pelo responsável em 18/12/2026 (D-037). **Passo 0:** correção do `ValidApartmentAttribute` (ver D-022) e teste. **15.1 (modelo e migração):** arquivos fornecidos; por relato (18/12/2026), migração aplicada no banco de desenvolvimento, índice único conferido e commit feito; o responsável uniu academia e sauna em `GymSauna` (a mesma chave física). **Sem relato:** as saídas do `dotnet test` (2 falhas antes da correção, verde depois), do script da migração e do `has-pending-model-changes`. **15.2 (serviço, auditoria e testes de transição):** arquivos fornecidos; confirmado pelo responsável (18/12/2026, "deu bom"); as saídas do `dotnet build` e do `dotnet test` (70 execuções esperadas) e do `has-pending-model-changes` não foram coladas. **Pendente de prova manual no 15.3:** registro no DI, violação de unicidade com duas abas e atomicidade da retirada. Próximo: 15.3.

**Ressalvas por etapa (o que ficou sem relato)**

- **7:** a falha da auditoria sem gravação parcial só foi provada no `Create` (por relato); não há teste automatizado, e a prova manual no `Deliver` e no `Cancel` não foi feita.
- **8:** a auditoria da segunda redefinição de senha não foi consultada; o `LastFunctionalAdmin` foi exercitado no roteiro do 9.6, por relato.
- **9:** `dotnet test` do 9.4 e prova de mutação sem relato (o `AuthorizationRulesTests` não existe no repositório); sem relato as saídas dos `grep` e das versões do Bootstrap (9.5), a medição dos cabeçalhos (9.6) e o `curl` da correção dos estáticos (repetir em produção).
- **13:** o ramo do `xmin` (`DbUpdateConcurrencyException`) só foi conferido por leitura do diff.
- **14:** não foram informados o resultado de cada passo dos roteiros nem a contagem de testes; a atomicidade do `DeliverAsync` com duas gravações e o limite do pedido não têm teste.
- **8B:** sem relato o roteiro completo (arquivo aberto no Excel, `=1+1`, períodos inválidos, acesso negado ao `Operator`, evento na tela de Auditoria), o `dotnet test` e a contagem, as licenças e vulnerabilidades transitivas (exceto `SixLabors.Fonts`), o ClosedXML 0.105.1 fixo no `.csproj`, o `.xlsx` no contêiner e o teste opcional `DeliveryReportWorkbookTests`. Riscos assumidos: nada falha se dado pessoal entrar no `NewValues` da exportação (testes da fábrica descartados a pedido) e a orquestração do `ExportReportAsync` não tem teste. **Lição:** o `ToLabel()` de `AuditAction` tem fallback (`_ => action.ToString()`), e não `throw`; a hipótese contrária foi do assistente e estava errada.

**Pendências e riscos abertos**

- **Segurança:** o cookie antigo vale por até ~1 minuto depois de desativar ou trocar o papel; sem rate limiter por IP, sem CSP e sem cabeçalhos de segurança no `Program.cs` (só `nosniff` nas respostas de imagem e de relatório); a mensagem de login única esconde a dica de bloqueio; uma ação de escrita nova sem `[ValidateAntiForgeryToken]` fica sem proteção e nenhum teste falha. O administrador do bootstrap não é obrigado a trocar a senha (reavaliar `MustChangePassword = true`, que só vale para banco novo); a senha de desenvolvimento foi compartilhada em conversa: não reutilizá-la fora da máquina local. Hipóteses não verificadas: `UpdateSecurityStampAsync` redundante na redefinição; a antifalsificação talvez envie `X-Frame-Options`. Demais riscos aceitos da Etapa 8, na seção 7 (D-029).
- **Testes que não existem (aceito):** a contagem do serviço e o `LastFunctionalAdmin`; o `>=` do `ToUserStatus`; os `ToString` que escondem a senha (proposto e recusado); a orquestração dos serviços; a integração com banco (D-028).
- **Dados e negócio (antes de dados reais):** retenção e LGPD (assinaturas, relatório baixado, `audit_events` e demais dados), texto de privacidade, backup e plano de hospedagem: **do condomínio**, sem prazo inventado. **Espaço:** as fotos têm ~3,5 MB (medição do responsável) e ficam no PostgreSQL; contas ilustrativas: com 5 GB livres, 10, 20 e 30 entregas por dia esgotam o banco em ~145, ~73 e ~48 dias; com fotos de ~200 KB (estimativa, depois de otimizar), em ~7, ~3,5 e ~2,3 anos. Resolver com a otimização (D-036), uma retenção que apague fotos antigas ou mais espaço; acompanhar com `SELECT count(*), pg_size_pretty(sum(length(content))) FROM delivery_signatures;`. Recuperação sem `Admin` funcional: procedimento SQL da Etapa 10 (não passa pela auditoria). Como corrigir uma entrega registrada por engano (`Delivered` é final): pendência de negócio.
- **Outras:** no Render gratuito o banco expira 30 dias depois da criação, com mais 14 de carência (documentação, 12/12/2026); sem relato a troca da senha do administrador, a remoção de `Bootstrap__AdminPassword`, o plano do banco e o auto-deploy desligado. O fuso é fixo em `CondominiumTime` (`America/Sao_Paulo`): garantir `tzdata` em produção. Na auditoria, o alvo dos eventos de usuário mostra só "Usuário" (mostrar o nome é decisão do responsável). Os navegadores dos porteiros estarão em português do Brasil (o formato do campo de data depende do idioma).
- **Adiado, com gatilho:** chave de idempotência do `Create` (duplicidade real); índices da listagem (reavaliar com `EXPLAIN` se o volume crescer); renomear `PagedResponseOffSet` para `Offset` (opcional); `TimeProvider` e unificação de `Deliver` e `Cancel` (D-026).
- **Documentos × código (achados de 18/12/2026):** `ListForReportAsync` é pública e consta em `IDeliveryService`, ao contrário do D-027 e do `ARCHITECTURE.md` (correção aprovada, item 6 da seção 3); o `ARCHITECTURE.md` cita `Microsoft.AspNetCore.Identity.EntityFrameworkCore` e `Microsoft.EntityFrameworkCore.Design` em `11.0.0`, e o `.csproj` tem `11.0.1`; o `regra_chaves.md` (v0) cita Etapas 9B/10B e um `DECISIONS.md` que já não existem, e fica superado pelo D-037. O `Program.cs` confere com a documentação.
- **Herdadas, a conferir** (algumas podem ter sido resolvidas na Etapa 11): `git diff` da prova de falha do 8.4d (a edição temporária do `EntityId` com 60 caracteres no `CreateAsync` não pode estar commitada); `TestResults/` fora do Git (`git check-ignore -v`); o `_Layout.cshtml` antigo; as linhas em branco de `UserNotFound.cs` e `UnexpectedFailure.cs` e a declaração do `UnexpectedFailure`.

## 7. Decisões vigentes

Estados: **Fixada** (aprovada pelo responsável) · **Proposta** (não aprovada: não implementar). Mudanças de decisão entram aqui sem apagar o que valia antes; o texto
integral (contexto, alternativas rejeitadas, registros por passo) está em `archive/`. **Não se rediscutem sem motivo.**

**Fundação e ambiente**

- **D-001 — MVC monolítico.** ASP.NET Core MVC com Controllers + Views; sem Razor Pages, SPA ou API separada.
- **D-002 — .NET 11 (STS) e EF Core 11** (revisado em 23/11/2026; suporte até 14/11/2028, igual ao do .NET 10). Publicado no Render com Docker em 12/12/2026.
- **D-003 a D-007, D-014:** projeto `CondoPackages`; `src/` e `tests/` são só pastas de solução e **não existem no disco**; código em inglês, interface e documentos em pt-BR; solução `.slnx`; os testes referenciam o Web; JetBrains Rider; commits em português com prefixo Conventional Commits em inglês.
- **D-008 a D-013, D-015/023:** Npgsql (`11.0.0`); snake_case (`EFCore.NamingConventions`), exceto as tabelas do Identity (D-017: `AspNet*` em PascalCase, colunas em snake_case); **configurações do EF em classes `IEntityTypeConfiguration<T>`, registradas uma a uma** com `ApplyConfiguration(new ...)` depois de `base.OnModelCreating`, nunca `ApplyConfigurationsFromAssembly` (esquecer um registro não dá erro: a defesa é revisar o script da migração); PostgreSQL local em Docker (usuário `postgres` só no desenvolvimento); string de conexão fora do Git (`ConnectionStrings:Default`, User Secrets); `dotnet-ef` global; modelo `Delivery` (antes `Package`; tabela `deliveries`).

**Identidade e acesso**

- **D-016/017:** Identity pelo núcleo, com `AccountController` próprio; sem `Identity.UI` e **sem cadastro público**. **D-018:** login por nome de usuário; senha de 10 ou mais caracteres com composição padrão; bloqueio de 5 tentativas por 5 minutos; cookie de 12 horas com renovação deslizante; sem e-mail, a redefinição é feita por um administrador. **D-019:** papéis `Admin` e `Operator` (papéis, não claims; o `Admin` não recebe também `Operator`); o primeiro administrador nasce por configuração externa, **só se não houver nenhum `Admin`**.

**Encomendas**

- **D-020 Cadastro:** ViewModel só com os campos do formulário; o servidor define `ReceivedAtUtc`, `Status` e `ReceivedByUserId`; FKs de usuário `Restrict`; `Trim`, e opcional em branco vira `NULL`; Post/Redirect/Get. Modelos de **saída** são `record` com propriedades `init`; atributos de validação nos parâmetros do construtor (`[param: ...]`).
- **D-021:** os testes de ViewModel e a infraestrutura com Testcontainers foram removidos por complexidade; **encerrado como declinado** no D-030 (item 4).
- **D-022 Apartamentos:** dropdown de 85 opções (`201` a `1506` e `Cobertura`), com `ApartmentCatalog` e `ValidApartmentAttribute`; valor forjado é recusado no servidor. **Achado em 18/12/2026:** pelo arquivo enviado, o `ValidApartmentAttribute` usava `apartment.Contains(apartment)` (sempre verdadeiro) e não recusava nada; corrigido para `ApartmentCatalog.Contains` e protegido por `ValidApartmentAttributeTests`. Não se sabe se o `CreateDeliveryViewModel` tinha outra checagem (não foi enviado).
- **D-024 Listagem:** todos os status, com filtro; paginação por offset no banco (20 por página, fixo no servidor); ordem por `ReceivedAtUtc` e `Id` decrescentes; filtros por `GET`; projeção sem `Description`; busca única com `ILIKE` em apartamento ou destinatário; período em **dias de Brasília** (`America/Sao_Paulo`, fixo em `CondominiumTime`), pontas inclusivas; índices adiados (o `ILIKE '%texto%'` não usa B-tree comum).
- **D-025 Entrega e cancelamento:** `Delivered` e `Cancelled` são **estados finais**; `Operator` e `Admin` entregam e cancelam; token de concorrência `xmin` via `[Timestamp]` num `uint` (só para o duplo clique, sem retry); regras em `TryMarkAsDelivered` e `TryCancel` na própria entidade; a recusa por estado e o conflito mostram a mesma mensagem; limites 200 e 500; actions são verbos; GET de leitura com `Where` + `Select` + `AsNoTracking`; todo POST redireciona; formulários que alteram dados levam `data-prevent-double-submit`. A orquestração está no `DeliveryService` (D-034). **Pendência de negócio:** corrigir uma entrega registrada por engano (hoje só por SQL, que não é auditado).

**Auditoria**

- **D-028:** audita criação, entrega, cancelamento, ações de usuário e a exportação do relatório; **não** audita login, logout nem consultas. Tabela `audit_events` (campos em `ARCHITECTURE.md`); `OldValues` e `NewValues` só com o essencial, **nunca** senha, hash, stamp ou token. Eventos montados por **fábricas estáticas** em `AuditEvent`, sem interceptor; **na mesma transação** da operação; uma variável `nowUtc` por operação. Consulta só para `Admin`. A aplicação não edita nem apaga eventos, mas **não se afirma imutabilidade**; reforço no banco (`REVOKE UPDATE, DELETE`) a avaliar.
- **Testes de integração com Testcontainers: declinados (28/11/2026).** Custo maior que o benefício para um projeto de uma pessoa; a atomicidade da auditoria fica sem teste automatizado. **Reabrir:** antes de dados reais ou ao mexer de novo no fluxo. Notas para quando reabrir: subir o host em ambiente `Testing` (os User Secrets sobrescreveriam a conexão); passar a conexão com `UseSetting` sem substituir o `DbContextOptions` (perderia o snake_case); migrar com um contexto avulso **antes** de criar o host (o `Program.cs` roda o bootstrap); forçar a falha com `ALTER TABLE audit_events ADD CONSTRAINT ... CHECK (false) NOT VALID`, removida no `TearDown`; sem paralelismo.

**Usuários (D-029, Etapa 8)**

- **Escopo:** listar, criar, desativar e reativar, trocar papel, redefinir senha (pelo `Admin`), alterar a própria senha, auditar. Fora: excluir usuário (a FK `Restrict` impede; usa-se desativar), e-mail e "esqueci a senha". O `Admin` cria `Operator` e `Admin`; um papel por usuário; lista fechada `Roles.Assignable`, validada no servidor.
- **Senha:** o sistema gera uma temporária de 16 caracteres, mostrada **uma única vez**, com troca obrigatória (`MustChangePassword`), para que o `Admin` não conheça a senha de ninguém. A redefinição usa o mesmo mecanismo (`RemovePasswordAsync` + `AddPasswordAsync`), sem `AddDefaultTokenProviders()`.
- **Desativação:** bloqueio nativo, `LockoutEnd = UserLockout.DeactivatedUntil` (31/12/9999 UTC, e não `MaxValue`, por causa da precisão do PostgreSQL), reconhecido com `>=` em `ToUserStatus`; `UpdateSecurityStampAsync` e o cookie revalidado a cada **1 minuto** derrubam a sessão; mensagem de login única.
- **Último administrador:** "funcional" é o `Admin` não desativado; o servidor recusa desativar ou rebaixar quem deixaria o sistema sem um, e **ninguém desativa nem rebaixa a própria conta**. Riscos aceitos: dois `Admin` agindo ao mesmo tempo; o bootstrap conta administradores desativados (recuperação por SQL, Etapa 10).
- **Auditoria:** `UserCreated`, `UserDeactivated`, `UserReactivated`, `UserRoleChanged` e `UserPasswordReset` (enum em texto, sem migração), com `EntityType = "User"` e valores só com o essencial.
- **Orquestração:** `UserAdministrationService` (hoje atrás de `IUserAdministrationService`, D-034), resultado em **union** por operação, controller fino; o serviço é a fronteira do Identity (traduz os códigos e registra os inesperados). Um tipo por arquivo. `UsersController` só `Admin`; mutações só por `POST` com antifalsificação e `data-prevent-double-submit`.
- **Redefinição pelo `Admin` (8.7c):** tela de confirmação (`GET`) e `POST` que devolve a senha na própria página, com `NoStore`; recusa a própria conta; permite conta desativada e não mexe no bloqueio; o `PasswordReset` leva `UserName` e `TemporaryPassword`; F5 reenvia o POST e gera outra senha (a tela avisa); `UpdateSecurityStampAsync` mantido (a hipótese de que seja redundante não foi verificada).
- **Alterar a própria senha (8.7a):** a regra é **nova ≠ atual** (senão a troca forçada não tira a temporária do conhecimento do `Admin`); exige a senha atual também na troca forçada; `MustChangePassword = false` só depois do sucesso; reemite o cookie (`RefreshSignInAsync`); sem evento de auditoria; Post/Redirect/Get.
- **Troca forçada (8.7b):** filtro MVC **global** (e não middleware, que pegaria os arquivos estáticos), com saídas liberadas por nome de action; sem aviso na tela de troca; o `returnUrl` é ignorado.
- **Bootstrap:** o `IdentityBootstrap` cria o administrador **sem** `MustChangePassword`; ele troca a senha no primeiro login e remove `Bootstrap:AdminPassword` (procedimento da Etapa 10). Reavaliar `MustChangePassword = true` (uma linha; só vale para banco novo).
- **Riscos aceitos:** nenhum teste protege o `>=` do `ToUserStatus` (gatilho: uma conta desativada aparecer como "Bloqueado temporariamente"; teste com `DateTimeOffset.MaxValue.AddTicks(-9)`); o `switch` com `_ => throw` e sem `WarningsAsErrors` troca erro de compilação por erro em execução se a union ganhar um caso; o `Admin` que redefine conhece a temporária até a troca (rastro: `UserPasswordReset`); `ChangeOwnPasswordAsync` grava a senha e depois a flag sem transação (direção segura: a pessoa troca de novo); nenhum teste protege os `ToString` dos modelos com senha (teste proposto e **recusado**; gatilho: uma senha aparecer em log ou um modelo com senha novo). O `LastFunctionalAdmin` foi exercitado no roteiro do 9.6, por relato. A condição "nenhuma conta real antes do 8.7" foi cumprida em 09/12/2026.
- **D-026 (Proposta):** só foram aprovados o `UserAdministrationService` (D-029) e o `DeliveryService` (D-034). **Continuam não aprovados:** o `TimeProvider` injetado e a unificação de `Deliver` e `Cancel` (gatilho: a duplicação ficar custosa de manter).

**Relatório mensal em `.xlsx` (D-027, Etapa 8B; Fixada e implementada em 17/12/2026; mudança de escopo aprovada, "Aprovo" aos itens 1 a 6)**

- **Biblioteca:** ClosedXML 0.105.1, **versão fixa**; licença MIT confirmada na página do NuGet (17/12/2026). Descartadas: EPPlus (Polyform Noncommercial), MiniExcel (exagero para o volume), OpenXML SDK direto (verboso) e CSV (armadilhas no Excel em português). `SixLabors.Fonts` entra só como dependência transitiva (Apache-2.0 pelo texto da Six Labors Split License): **nunca referenciá-lo diretamente**. As demais dependências transitivas **não foram conferidas**.
- **Regras:** (1) filtra pela data de **recebimento**, como a listagem, e o arquivo também traz "Entregue em"; (2) só `Admin` baixa (`ReportsController`, link em "Administração"); (3) a exportação é **auditada** (quem, quando, status, de, até e número de linhas; sem dado pessoal) e, se a auditoria falhar, não há arquivo; por gravar, é **POST** com `[ValidateAntiForgeryToken]`; (4) colunas: Apartamento, Destinatário, Transportadora, Código de rastreio, Status, Recebida em, Entregue em, Retirado por e Cancelada em, com datas em horário de Brasília como data do Excel; ficam de fora `Description`, motivo do cancelamento, quem registrou, quem entregou e a imagem; (5) datas obrigatórias, "De" ≤ "Até", no máximo **366 dias** contando as duas pontas (cobre um ano de calendário, inclusive bissexto), validado no servidor; (6) arquivo gerado na hora, **sem guardar no servidor** e sem histórico, com `Cache-Control: no-store`, nome só com as datas e larguras de coluna fixas (sem `AdjustToContents`, que depende de fontes).
- **Implementação:** a interface expõe `ExportReportAsync` (lista, monta o `.xlsx`, grava o evento e só então devolve o arquivo); a consulta `ListForReportAsync` é **privada** e reaproveita o `ApplyFilter`; `DeliveryReportWorkbook` é lógica pura, sem interface; a regra do período vive em `DeliveryReportPeriod`, usada pelo serviço (`ArgumentException`) e pelo controller (mensagem na tela). Auditoria: ação `DeliveryReportExported`, tipo `DeliveryReport`, `EntityId` fixo `"xlsx"`, `NewValues` com `status` (ou `null`), `periodFrom`, `periodTo` e `rows`; sem migração (a ação é gravada como texto). Ordem cronológica crescente; nome `encomendas_AAAA-MM-DD_a_AAAA-MM-DD.xlsx`. O responsável **descartou** os testes da fábrica de auditoria e do rótulo; o teste do `=1+1` ficou opcional.
- **Em aberto:** gerar o `.xlsx` no contêiner sem fontes (hipótese não testada); retenção do arquivo baixado (do condomínio).

**Revisão de segurança e testes (D-030, Etapa 9; "Aprovo 1 a 11")**

- **Fallback:** `FallbackPolicy = RequireAuthenticatedUser()`; o `[Authorize(Roles = ...)]` de cada controller continua valendo; `[AllowAnonymous]` só em `Login`, `AccessDenied` e `Error`; o `Logout` passa a exigir login. Os arquivos estáticos precisam de `MapStaticAssets().AllowAnonymous()` (a hipótese inicial de que não era preciso estava errada: a tela de login ficava sem CSS; provar pela tela de quem não está logado, não por um único arquivo).
- **Antifalsificação:** o `AutoValidateAntiforgeryToken` global foi **retirado de propósito** (16/12/2026); cada ação que altera dados (POST, PUT, PATCH, DELETE) leva `[ValidateAntiForgeryToken]`. Risco: o esquecimento numa ação nova; um teste por reflexão é opcional e não foi feito.
- **Teste de autorização por reflexão (`AuthorizationRulesTests`):** foi feito no 9.4, mas não está no repositório e **não será criado** (D-032, risco assumido). Atomicidade de `Deliver` e `Cancel` sem teste (um só `SaveChanges`).
- **Login:** só o bloqueio por conta; **sem rate limiter** (atrás do proxy do Render o IP é o mesmo até haver forwarded headers); risco aceito: quem sabe o nome de usuário de um porteiro pode bloqueá-lo por 5 minutos. **Idempotência do `Create`:** não no MVP (gatilho: duplicidade real).
- **Interface:** só o `flatly.min.css`, carregado **antes** do `site.css` (o tema Flatly é escolha de interface); a página `Privacy` foi removida (o texto de privacidade é do condomínio); o `GET Deactivate` recusa a própria conta com redirecionamento (o serviço segue sendo a defesa). **Cabeçalhos de segurança:** sem CSP no MVP; a medição foi feita e o resultado não foi informado, e nenhum cabeçalho foi adicionado. Roteiro manual de fechamento executado, por relato.
- **Página de auditoria (9.2):** tinha dois defeitos (o `select` não preenchia `UserName`; a linha da view imprimia o `ToString` do record), corrigidos por relato. Pendente: o alvo dos eventos de usuário mostra só "Usuário".

**Implantação, organização e interface**

- **D-031 — Publicação como PoC (12/12/2026).** Vale o que o responsável adotou e confirmou (os itens 1 a 11 do 10.1 não tiveram aprovação formal): Render com Docker (.NET 11), variáveis de ambiente no painel, migrações aplicadas da máquina local. **Riscos assumidos:** chaves do Data Protection não persistidas e nenhum backup. **Não implementado:** `MustChangePassword = true` no bootstrap. Testes de integração seguem declinados. **Reabrir tudo antes de usar dados reais de moradores.**
- **D-032 — Reorganização de pastas (Etapa 11, 13/12/2026).** Continua por camada (sem `Features/`): resultados do serviço em `Services/Users/Results` e testes por área. Revisa o D-030 (item 3). **Travas para qualquer refactor de pastas:** (1) valores gravados como texto não podem ser renomeados (`AuditAction`, `DeliveryStatus`, constantes de `AuditEntityTypes`); (2) nomes de tabelas, colunas e constraints não mudam; (3) migrações já aplicadas não têm o conteúdo alterado, e `has-pending-model-changes` deve dizer "sem mudanças" (se acusar, não aplicar sem revisar o script: risco de `DROP`/`CREATE`); (4) configurações do EF registradas uma a uma; (5) sem novas camadas sem decisão registrada, e dois projetos; (6) pipeline `UseRouting`, `UseAuthentication`, `UseAuthorization`; (7) cada controller com o seu `[Authorize]` (a fallback autenticada só cobre o esquecimento); (8) transação explícita onde há mais de um `SaveChanges` e uma única `nowUtc`; (9) verificação mínima: `dotnet build`, `dotnet test`, `has-pending-model-changes` e um login real do administrador.
- **D-033 — Navbar e balcão (Etapa 12, 13/12/2026).** Celular primeiro; Bootstrap e Flatly, sem biblioteca nova; nome na interface "Portaria" (projeto e banco não mudam); "Usuários" e "Auditoria" em "Administração"; "Alterar senha" e "Sair" no menu do usuário. Início: busca, "Registrar encomenda", total e as 10 pendentes mais recentes com "Entregar"; "Cancelar" só na listagem; após a entrega (e no "Voltar" dela) vai ao início. A listagem mostra o motivo do cancelamento, visível também ao `Operator`.

**Serviços e records (D-034, Etapa 13; implementada)**

- A orquestração das encomendas sai dos controllers para o `DeliveryService`; os serviços são consumidos por **interface** (`IUserAdministrationService` e `IDeliveryService`, `AddScoped`, ao lado da implementação em `Services/<Área>/`). Revisa o D-029 ("sem interface") e é **exceção, pedida pelo responsável**, à regra do `PROMPT.md` sobre interfaces. Sem mudança de comportamento e sem testes novos; a integração segue declinada.
- O `DeliveryService` recebe escritas e leituras de encomendas, inclusive o balcão do `HomeController`. No controller ficam `ModelState`, usuário logado, redirecionamentos e mensagens; no serviço, `Trim`, transação, `nowUtc`, auditoria e `DbUpdateConcurrencyException`. O id do usuário chega por parâmetro (o serviço não conhece `HttpContext`). Resultados em union onde há mais de um desfecho: `DeliveryDelivered` ou `DeliveryCancelled`, `DeliveryNotFound` e `DeliveryConflict` (cobre a recusa por estado e o `xmin`, com a mesma mensagem). `ListAsync` **ajusta o próprio filtro** (busca aparada, página dentro do intervalo); `DeliveryListFilter.HasInvalidPeriod()` é método, e não propriedade, para não entrar nos valores de rota. `UsersController` e `AuditController` ainda consultam o contexto (leituras), fora do escopo.
- **`ToString`:** os seis overrides saem. `LoginViewModel` e `ChangePasswordViewModel` viram `class` (o `ToString` de um `record` imprime a senha, e o MVC registra os argumentos de action com `Convert.ToString` no nível `Trace`); `UserCreated`, `UserCreatedViewModel`, `PasswordReset` e `PasswordResetViewModel` seguem `record` sem override, com comentário no código. **Risco aceito:** registrar um deles em log ou interpolá-lo expõe a senha.
- **Achado no 13.2:** o `Program.cs` não registrava os dois filtros globais que a documentação dizia existir; restaurados no ramo `fix/global-filters` (a antifalsificação global foi retirada de propósito depois, em 16/12/2026).

**Detalhes e assinatura de quem retira (D-035, Etapa 14; mudança de escopo aprovada: "Aprovo todas as decisões"; implementada e revista em 16/12/2026)**

- **14.A Detalhes:** `GET Deliveries/Details/{id}`, só leitura, `Operator` e `Admin`, 404 se não existir. `GetDetailsAsync` devolve `DeliveryDetails?`, com os **nomes** de quem registrou, entregou e cancelou (subconsultas escalares em `AspNetUsers`, só `UserName`); `HasSignature` vem de um `EXISTS` e os bytes nunca são carregados nos detalhes. Link "Detalhes" na listagem. Fora: edição e histórico de auditoria da encomenda.
- **14.B Assinatura:** campo **obrigatório** na entrega (foto; `accept="image/jpeg,image/png"` e `capture`; um script curto recusa no navegador a foto acima do limite, por cortesia), **sem alternativa** se a foto falhar. Vale só para as **novas** entregas (as anteriores ficam sem assinatura); a obrigatoriedade é validação do serviço, não do banco. O controller recebe o `IFormFile` e passa o `Stream` ao serviço.
- **Armazenamento (opção A):** tabela `delivery_signatures` no PostgreSQL (`bytea`, 1:1 com `deliveries`, PK = `delivery_id`, nunca carregada na listagem). Motivo: no plano gratuito do Render o sistema de arquivos é efêmero e o disco persistente só existe em serviço pago. Descartados o disco local e o armazenamento externo.
- **Segurança do upload:** tipo validado pelos **primeiros bytes** (JPEG ou PNG), nunca por extensão ou `Content-Type`; limite de **5 MiB** (o pedido aceita 5 MiB mais 64 KiB; `ReadWithinLimitAsync` lê em blocos e para ao passar do limite); o nome do arquivo nunca é usado nem gravado; a imagem **nunca** fica em pasta pública: `GET Deliveries/Signature/{id}` é ação autorizada (herda `OperatorOrAdmin`), com `nosniff` e `no-store`; o conteúdo não vai para log.
- **Revisões (16/12/2026):** `Operator` e `Admin` veem a imagem (os porteiros precisam vê-la); a entrega e a auditoria usam um `SaveChanges` e a assinatura outro, **na mesma transação** (o conflito do duplo clique tem de sair do `UPDATE` com o `xmin`, e não de uma violação de chave primária); `DeliverOutcome` ganhou `DeliveryInvalidSignature`; os "5 MB" são 5 MiB, e a média das fotos da câmera do responsável é de ~3,5 MB.
- **Finalidade e retenção:** comprovar quem retirou a encomenda; **prazo de retenção pendente** com o responsável pelo condomínio (sem rotina de exclusão por ora; o pedido do titular, LGPD, fica a definir). **Riscos:** herda os do D-031; o banco cresce com as fotos. **Testes:** `SignatureImageValidatorTests` (21 execuções, lógica pura); total 52.

**Módulo de chaves das áreas comuns (D-037, Etapa 15; Fixada em 18/12/2026; mudança de escopo aprovada: "aceito" à proposta de 11 itens, com uma alteração do responsável: nada de SQL escrito à mão no índice)**

- **Escopo:** registrar a retirada e a devolução da chave física de churrasqueira, salão de festas e academia/sauna (a academia e a sauna usam a **mesma chave física**; uma chave por área, até **3** empréstimos ao mesmo tempo; ajustado em 18/12/2026, a proposta falava em 4). Qualquer morador pega a chave com o porteiro; sem aprovação prévia e sem reserva de horário. Substitui a `regra_chaves.md` (v0), que fica como histórico.
- **Modelo:** entidade própria `KeyLoan` (tabela `key_loans`), sem reaproveitar `Delivery`. Área em enum fechado `KeyArea`, gravado como texto: `Barbecue`, `PartyRoom`, `GymSauna` (valor gravado não se renomeia, trava 1 do D-032; a proposta tinha `Gym` e `Sauna` separados). Morador = apartamento do `ApartmentCatalog` (validado no servidor, como no D-022) + nome livre de até 200 caracteres; sem entidade `Resident`; a devolução não pede nome. Campos como fornecidos no 15.1: `id`, `area`, `apartment` (20), `resident_name` (200), `status` (texto, 20), `active_area` (anulável), `picked_up_at_utc`, `picked_up_by_user_id`, `returned_at_utc`, `returned_by_user_id`, `cancelled_at_utc`, `cancelled_by_user_id`, `cancellation_reason` (500) e o `xmin` (`Version`); FKs de usuário `Restrict`. `KeyLoan` tem `set` privado e nasce por `KeyLoan.PickUp`: só a entidade mexe em `ActiveArea`, senão o índice não enxerga o empréstimo. Nomes em inglês no código e nos valores gravados; os rótulos em pt-BR vão numa classe `ToLabel()` (como `AuditActionExtensions`), no 15.3.
- **Estados:** `PickedUp` → `Returned` ou `Cancelled`, ambos **finais**; regras na entidade (`TryReturn`, `TryCancel`) e token `xmin`, como em `Delivery`. O cancelamento (registro lançado por engano) exige justificativa de até 500 caracteres. Não existe "devolvida com atraso": a duração sai das datas.
- **Uma chave ativa por área:** o `xmin` só detecta duas alterações na **mesma linha**; dois `INSERT` simultâneos da mesma área criam linhas diferentes e passariam. Por isso a garantia é do banco: coluna anulável `active_area` (a área enquanto o empréstimo está `PickedUp`; `NULL` depois) com **índice único comum**, sem filtro e sem SQL escrito à mão. O PostgreSQL aceita vários `NULL` num índice único, então o histórico repete a área e só uma linha ativa por área passa. Só a entidade mexe na coluna: preenche na retirada e zera em `TryReturn` e `TryCancel`. O serviço captura a violação de unicidade (`23505`) e devolve o resultado "chave em uso" (15.2). Descartado: índice parcial com `HasFilter`, que é um fragmento de SQL dentro do modelo. **Risco aceito:** o banco não garante sozinho que `active_area` e `status` andam juntos; quem garante é a entidade, coberta por teste de transição. Conferir no script da migração: `CREATE UNIQUE INDEX` sem `WHERE` e sem `NULLS NOT DISTINCT`.
- **Auditoria:** `KeyLoanPickedUp`, `KeyLoanReturned` e `KeyLoanCancelled` (texto, sem migração da tabela `audit_events`), com `EntityType = "KeyLoan"` (constante em `AuditEntityTypes`); fábricas estáticas em `AuditEvent`, na mesma transação, uma `nowUtc` por operação; valores só com área, apartamento e status, **sem o nome do morador**.
- **Acesso:** `KeyLoansController` com o seu `[Authorize]` para `Operator` e `Admin`; todo POST com `[ValidateAntiForgeryToken]`, `data-prevent-double-submit` e confirmação; o histórico é visível aos dois papéis.
- **Serviço:** `IKeyLoanService` e `KeyLoanService` no padrão do D-034 (interface, `AddScoped`, unions por operação, um tipo por arquivo, controller fino). É exceção à regra de interfaces do `PROMPT.md`, aceita pelo responsável. **Como entregue no 15.2:** `PickUpAsync`, `ReturnAsync` e `CancelAsync` (as consultas das telas entram no 15.3); unions `PickUpKeyOutcome`, `ReturnKeyOutcome` e `CancelKeyOutcome` em `Services/KeyLoans/Results`; a retirada usa duas gravações na mesma transação e devolve `KeyAlreadyInUse` na violação `23505`; área indefinida ou apartamento fora do catálogo lançam exceção (defesa do servidor, o controller valida antes); a auditoria da retirada leva área, apartamento e status, sem o nome do morador, e a devolução e o cancelamento levam só a troca de status (o cancelamento, também o motivo).
- **Telas:** "Chaves", com as três chaves (livre, ou "Apto X, nome, desde HH:mm") e os botões de retirar, devolver e cancelar; histórico paginado simples, sem filtros no primeiro corte; item na navbar; balcão da Home inalterado.
- **Relatório:** 15.4, `.xlsx`, só `Admin`, no padrão da 8B e sem generalizar antes da hora; colunas e filtros são aprovados no próprio 15.4.
- **Fora:** multa e atraso, aprovação prévia, reserva por horário, várias chaves por área, `Resident`, histórico por morador, notificações e fotos.
- **Etapas:** 15.1 modelo e migração (script revisado antes de aplicar); 15.2 serviço, auditoria e testes de transição; 15.3 controller e telas; 15.4 relatório. Parada ao fim de cada uma.
- **Riscos:** sem teste de integração (D-028), a unicidade só tem prova manual com duas abas; nome e apartamento são dado pessoal, e a retenção é do condomínio, sem prazo inventado; herda o D-031 (PoC, sem backup); no Render, a migração do 15.1 entra depois da `AddDeliverySignatures`, em ordem.
- **Correção separada:** tornar `ListForReportAsync` privada e retirá-la da interface (seção 3, item 6). Aprovada junto, na leitura de que o "aceito" cobria o item 11 da proposta.

**Propostas**

- **D-036 — Otimização das imagens de assinatura com Magick.NET (Proposta, 16/12/2026; por último).** Ideia do responsável: processar no servidor (redimensionar, remover metadados e converter, de preferência para WebP) antes de gravar. Especificação e notas de adaptação em `ImageMagick.md`. Pontos já levantados: aplicar a orientação EXIF **antes** de remover os metadados; limites de recursos contra imagem maliciosa; versões antigas do pacote com avisos de segurança de severidade alta (manter atualizado); suporte ao sistema da imagem Docker e ao .NET 11; **licença não confirmada**; a entrada segue validada pelo `SignatureImageValidator`, e o `content_type` gravado passaria a ser o do resultado. Alternativa de reserva: reduzir a foto no navegador (`<canvas>`).
- **Módulo de chaves das áreas comuns (Etapa 15):** era proposta futura; **aprovada em 18/12/2026 como D-037** (acima), que supera o `regra_chaves.md` (v0). O responsável optou por publicar o MVP primeiro (11/12/2026), e o MVP já está no Render.

## 8. Como continuar em uma conversa nova

Para o **módulo de chaves** (conversa nova e limpa):

1. **Anexar (limite de 20, nesta ordem):**
   1. `PROMPT.md`; 2. `HANDOFF.md`; 3. `ROADMAP.md`; 4. `ARCHITECTURE.md`; 5. `regra_chaves.md` (do responsável);
   6. `Services/Deliveries/IDeliveryService.cs`; 7. `Services/Deliveries/DeliveryService.cs` (padrão de serviço, transação e auditoria); 8. `Controllers/DeliveriesController.cs`; 9. `Controllers/ReportsController.cs`; 10. `Services/Deliveries/DeliveryReportWorkbook.cs`; 11. `Models/Deliveries/DeliveryReportViewModel.cs`; 12. `Views/Reports/Deliveries.cshtml`;
   13. `Models/Audit/AuditEvent.cs`; 14. `Models/Audit/AuditAction.cs`; 15. `Models/Audit/AuditActionExtensions.cs`; 16. `Models/Audit/AuditEntityTypes.cs`; 17. `Data/AppDbContext.cs`; 18. `Data/Configurations/DeliveryConfiguration.cs`; 19. `Views/Shared/_Layout.cshtml`; 20. `CondoPackages.Web/CondoPackages.Web.csproj`.
2. **Colar como bloco de código** (passou de 20): o `Program.cs` e o `Dockerfile`.
3. **Texto a colar:** "Leia o PROMPT.md e o HANDOFF.md. Vamos tratar o módulo de chaves das áreas comuns (Etapa 15), começando pela aprovação de escopo, com base no regra_chaves.md. Seguem os arquivos de código."
4. Nunca enviar senhas, tokens ou strings de conexão reais.
