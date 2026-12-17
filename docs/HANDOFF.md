# Handoff — retomada em nova conversa

_Última atualização: 17/12/2026._ **Etapas 1 a 14 e 8B concluídas** (da 12 em diante e a 8B por relato; ver `checkpoints/STEP-12.md` a `STEP-14.md` e `STEP-08B.md`).
**A próxima é o módulo de chaves das áreas comuns (Etapa 15, que também terá relatório; exige aprovação de escopo e as regras do responsável antes de qualquer código); por último, a otimização das imagens com Magick.NET (D-036).** Pilha **.NET 11 / EF Core 11**. Testes no repositório: **52** ("verdes" por relato; a contagem não foi colada; **53** se o teste opcional `DeliveryReportWorkbookTests` entrou, o que não foi informado).

> **Nomes de código (D-023):** `Package` virou `Delivery` em 09/11/2026 (tabela `deliveries`, enum `DeliveryStatus`). O
> projeto e o banco continuam `CondoPackages`/`condopackages_dev`. Os checkpoints antigos mantêm os nomes da época.

Este arquivo é só a **retomada**. O detalhe do que existe está no `ARCHITECTURE.md`; as decisões, no `DECISIONS.md`; o
estado fino e as pendências, no `PROGRESS.md`; as etapas, no `ROADMAP.md`. O histórico completo antigo está em `docs/archive/`.

## 1. Objetivo

Sistema web simples de **controle de encomendas** da portaria de um condomínio, para substituir o caderno físico. Porteiros
(`Operator`) e administradores (`Admin`) registram, consultam e entregam encomendas, com auditoria. Foco exclusivo em
encomendas.

## 2. Stack, ambiente e preferências

- C#, ASP.NET Core 11 **MVC (Controllers + Views, não Razor Pages)**, Bootstrap, EF Core 11 + PostgreSQL (Npgsql), Identity com
  cookies, NUnit, Git; Publicado no Render com Docker (PoC). Sem frontend separado, API independente, microsserviços,
  filas, cache, CQRS ou abstrações sem necessidade.
- **Ambiente:** somente Claude Web gratuito. O assistente **não** acessa o meu computador, não roda comandos, não faz commit
  nem deploy. Eu crio os arquivos e rodo tudo (JetBrains Rider). Nunca pedir senhas, tokens, strings de conexão reais nem
  dados reais de moradores.
- **Como trabalhar:** português do Brasil; passos pequenos, parando ao fim de cada um; sugerir o commit em português com
  prefixo Conventional Commits (D-014). Sou desenvolvedor back-end e uso a conversa como tutor: explicar o porquê.
- **Preferências:** soluções **simples** e proporcionais ao porte (testes e abstrações complexas já foram rejeitados; "menos é
  mais"). Economizar mensagens e tokens: não pedir a saída de comandos de baixo risco que eu já relatei como "ok"; registrar
  "por relato" e seguir. Estilo de testes: NUnit, AAA, `Should_ExpectedBehavior_When_StateUnderTest`.

## 3. Estado em uma olhada

- **Produção (PoC):** Render com Docker. Riscos assumidos: sem persistência do Data Protection e sem backup (D-031). Sem dados reais.
- Funciona: login e papéis; cadastro, listagem com filtros e paginação, entrega e cancelamento de encomendas (com `xmin` e
  auditoria); página de auditoria (só `Admin`); usuários (listar, criar, desativar, reativar, trocar papel, **redefinir senha
  pelo `Admin`**); alterar a própria senha (8.7a); troca forçada da senha temporária por filtro global (8.7b). O 8.7 inteiro
  foi exercitado em 09/12/2026 (por relato): redefinição, login com a temporária, troca forçada, troca, sessão derrubada e
  recusa da própria conta. A auditoria da redefinição foi confirmada por SQL.
- **Não existe:** testes de integração (declinados, D-028), testes da orquestração dos serviços, relatório de chaves.
- **Contas reais:** a condição do D-029 (8.7 validado) foi cumprida; a decisão de criar contas reais é do responsável.
  Ressalvas: o administrador do `IdentityBootstrap` **não** é obrigado a trocar a senha (decisão de 09/12: manter; reavaliar
  na Etapa 10) e a senha de desenvolvimento foi compartilhada em conversa. Hoje existem o administrador do bootstrap e
  contas de teste (`porteiro1`, `Operator`).
- Banco de desenvolvimento: PostgreSQL 18.6 em Docker (`localhost:5432`, `condopackages_dev`, usuário `postgres`, só
  desenvolvimento). 8 migrações aplicadas no banco de desenvolvimento (até `AddDeliverySignatures`; no Render, a última ainda não); o 8.7 não criou migração. O banco foi recriado antes
  de 08/12/2026 (a auditoria recomeça no id 1). Detalhes de modelo e fluxo: `ARCHITECTURE.md`.
- **Etapa 12 (D-033):** navbar "Portaria", início como balcão com "Entregar", listagem em cartões no celular com o motivo do
  cancelamento, formulários maiores. Merge e deploy da Etapa 12 não informados.
- **Etapa 13 (D-034):** `IUserAdministrationService` e `IDeliveryService` (`AddScoped`); o `DeliveryService` concentra as escritas e as leituras de encomendas (inclusive o balcão), e `DeliveriesController` e `HomeController` não usam mais o `AppDbContext` (`UsersController` e `AuditController` ainda consultam o contexto, só leituras). Overrides de `ToString` removidos. **Achado:** o `Program.cs` não registrava os filtros globais `RequirePasswordChangeFilter` e `AutoValidateAntiforgeryToken`, apesar da documentação; restaurados no ramo `fix/global-filters` (causa e data da remoção desconhecidas; por relato, a senha temporária cai em "Alterar senha" e o `POST` sem token responde 400). Ramo `refactor/step-13-services` (já com o `fix`). PR mergeado na `dev` em 15/12/2026; merge na `main` e deploy não informados. **Depois (16/12/2026):** o responsável retirou de propósito o `AutoValidateAntiforgeryToken` global; cada ação de escrita leva `[ValidateAntiForgeryToken]`.
- **Etapa 14 (D-035), concluída em 16/12/2026 (por relato; `checkpoints/STEP-14.md`):** 14.A: `GET Deliveries/Details/{id}` (somente leitura, `Operator` e `Admin`), `GetDetailsAsync` e link "Detalhes" na listagem. 14.B: foto da assinatura **obrigatória** nas novas entregas (`IFormFile` no controller, `Stream` no serviço), na tabela `delivery_signatures` (`bytea`, 1:1, migração `AddDeliverySignatures`), com limite de 5 MiB e só JPEG e PNG validados pelos primeiros bytes (`SignatureImageValidator`); a imagem é servida por `GET Deliveries/Signature/{id}` (`Operator` e `Admin`, `no-store`, `nosniff`); as entregas anteriores mostram "Sem assinatura". Revisões do D-035: o `Operator` também vê a imagem; dois `SaveChanges` na mesma transação. **Pendências:** a migração só foi aplicada no banco local (**aplicar no Render antes de publicar**); retenção das imagens (responsável); **espaço** (~3,5 MB por foto, medição do responsável), a resolver antes de dados reais; `AutoValidateAntiforgeryToken` global retirado de propósito (D-030, item 2, revisto).
- **Etapa 8B (D-027), concluída em 17/12/2026 (por relato, com ressalvas; `checkpoints/STEP-08B.md`):** relatório de encomendas em `.xlsx` para o `Admin` (`ReportsController`; link em "Administração"): De, Até (até 366 dias contando as duas pontas) e status; encomendas **recebidas** no período, sem `Description`, motivo, quem registrou ou entregou, nem assinatura; arquivo gerado na hora (ClosedXML), **não guardado** no servidor; a exportação é **auditada** (`DeliveryReportExported`: só filtro e contagem). Sem migração. Ramo `feat/deliveries-relatory-xlsx` (PR, merge e deploy não informados). **Sem relato:** o roteiro completo, o `dotnet test` com a contagem, as licenças e vulnerabilidades transitivas e o `.xlsx` no contêiner sem fontes. Retenção do arquivo baixado: com o responsável pelo condomínio. **Achado:** sobrecarga `DeliverAsync` sem assinatura ainda no `DeliveryService`.
- **Etapa 9 (D-030):** política de *fallback* (autenticado) global e, na época, `AutoValidateAntiforgeryToken` global (retirado em 16/12/2026); página de auditoria
  corrigida (usuário e alvo); só o tema Flatly no layout; página `Privacy` removida; `GET Deactivate` recusa a própria conta;
  roteiro manual (bloqueio, papel forjado, `LastFunctionalAdmin`, logout, `Operator`) por relato.
- Testes (52 execuções esperadas, "verdes" por relato, em `Audit/`, `Deliveries/` e `Users/`). Só lógica pura. O `AuthorizationRulesTests` não existe no
  repositório (risco assumido, D-032).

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
- A senha de desenvolvimento foi compartilhada em conversa: não reutilizá-la fora da máquina local.
- Documentação defasada: em 16/12/2026 o `ARCHITECTURE.md`, o D-030 e este arquivo ainda diziam que o `AutoValidateAntiforgeryToken` era global, e o código mostrava o contrário. Confira o `Program.cs`.
- Uma foto de câmera de celular tem ~3,5 MB (medição do responsável): o espaço do banco é o limite real do recurso.
- Não supor o conteúdo de um arquivo que não foi enviado: em 17/12/2026 o `ToLabel()` de `AuditAction` foi suposto com `throw` e tinha fallback. Peça o arquivo.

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

## 6. Decisões que não se rediscutem sem motivo

Estão no `DECISIONS.md`. As que mais pesam: MVC com Controllers + Views (D-001); .NET 11 (D-002); configurações do EF
registradas uma a uma (D-010); papéis, não claims, e `Admin` sem o papel `Operator` (D-019); `Delivered` e `Cancelled` são
finais e `xmin` só para o duplo clique (D-025); auditoria por fábricas estáticas, sem interceptor, na mesma transação
(D-028); testes de integração declinados (D-028); `UserAdministrationService` (concreto até o D-034, que lhe deu interface), resultados em union,
nenhuma conta real antes do 8.7 (D-029; condição cumprida em 09/12/2026); D-030 (Etapa 9: fallback autenticada, antifalsificação global, teste de autorização por reflexão; integração segue declinada). **D-026 (só o `TimeProvider` e a unificação de `Deliver` e `Cancel`) é proposta não aprovada: não implementar.** O D-034 foi implementado na Etapa 13. **D-035** (Etapa 14: detalhes e assinatura) foi implementado e revisto em 16/12/2026 (o `Operator` também vê a imagem; dois `SaveChanges`; ver o próprio D-035). **D-027** (relatório `.xlsx`) foi aprovado e implementado em 17/12/2026 (Etapa 8B). **D-036** (otimização das imagens com Magick.NET) é proposta não aprovada: não implementar sem aprovação.

## 7. Pendências

Em `PROGRESS.md`. A reorganização de pastas foi feita na Etapa 11 (D-032).

## 8. Próxima tarefa concreta

1. **Módulo de chaves das áreas comuns (Etapa 15), num chat novo e limpo.** É mudança de escopo: antes de qualquer código, o responsável passa as regras (`regra_chaves.md`, v0) e aprova o escopo, com decisões registradas no `DECISIONS.md`. Terá relatório próprio; reaproveitar o padrão do relatório de encomendas (`ReportsController`, `ExportReportAsync`, classe pura com o ClosedXML) **sem generalizar antes da hora**. Depois: a otimização das imagens (D-036, `ImageMagick.md`).
2. Decisão do responsável, fora do código: PR e merge do ramo `feat/deliveries-relatory-xlsx`; merge da `dev` na `main` e deploy (Etapas 11 a 14 e 8B). **Antes de publicar o código da Etapa 14, aplicar a migração `AddDeliverySignatures` no banco do Render.** Depois, conferir em produção: a troca forçada da senha temporária, uma entrega com foto, a imagem para `Operator` e `Admin` e **o `.xlsx` gerado no contêiner** (imagem sem fontes).
3. Antes de dados reais: `checkpoints/STEP-10.md`, seção 5; a retenção das assinaturas (D-035) e do relatório baixado; o **espaço** (~3,5 MB por foto: otimização, retenção ou mais espaço).
4. Pendências da 8B (`checkpoints/STEP-08B.md`): `dotnet list CondoPackages.Web package --include-transitive` e `--vulnerable`; conferir o ClosedXML 0.105.1 fixo no `.csproj`; decidir sobre a sobrecarga `DeliverAsync` sem assinatura; `README.md` (não foi revisto).
5. Opcional, fora de etapa: um teste por reflexão que falhe se alguma ação de escrita estiver sem `[ValidateAntiForgeryToken]` (hoje são, entre outras, as de `DeliveriesController`, `UsersController`, `AccountController` e o `POST` de `ReportsController`).

## 9. Como continuar em uma conversa nova

Para o **módulo de chaves** (conversa nova e limpa):

1. **Anexar (limite de 20):**
   1. `PROMPT.md`; 2. `HANDOFF.md`; 3. `DECISIONS.md`; 4. `PROGRESS.md`; 5. `ROADMAP.md`; 6. `ARCHITECTURE.md` (os seis, já atualizados em 17/12/2026); 7. `regra_chaves.md` (do responsável);
   8. `Services/Deliveries/IDeliveryService.cs`; 9. `Services/Deliveries/DeliveryService.cs` (padrão de serviço, transação e auditoria); 10. `Controllers/DeliveriesController.cs`; 11. `Controllers/ReportsController.cs`; 12. `Services/Deliveries/DeliveryReportWorkbook.cs`;
   13. `Models/Audit/AuditEvent.cs`; 14. `Models/Audit/AuditAction.cs`; 15. `Models/Audit/AuditActionExtensions.cs`; 16. `Models/Audit/AuditEntityTypes.cs`; 17. `Data/AppDbContext.cs`; 18. `Data/Configurations/DeliveryConfiguration.cs`; 19. `Views/Shared/_Layout.cshtml`; 20. `CondoPackages.Web/CondoPackages.Web.csproj`.
2. **Colar como bloco de código** (passou de 20): o `Program.cs` e o `Dockerfile`.
3. **Texto:** "Leia o PROMPT.md e o HANDOFF.md. Vamos tratar o módulo de chaves das áreas comuns (Etapa 15), começando pela aprovação de escopo, com base no regra_chaves.md. Seguem os arquivos de código."
4. Nunca enviar senhas, tokens ou strings de conexão reais.
