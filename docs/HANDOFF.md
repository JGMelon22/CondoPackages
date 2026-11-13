# Handoff — retomada em nova conversa

_Última atualização: 12/11/2026 — Etapas 1 a 5 concluídas (testes automatizados adiados, D-021); D-022 (dropdown de
apartamentos) **implementada**; D-023 renomeou `Package` para `Delivery` (a tabela passou a ser `deliveries`); D-024
**fixada**. **A Etapa 6 (Entrega e cancelamento) é a próxima e ainda não foi iniciada.**_

> **Nomes de código (D-023):** desde 09/11/2026, `Package`/`Packages` passaram a ser `Delivery`/`Deliveries` (modelo,
> ViewModel, controller, views e pastas). O projeto e o banco continuam `CondoPackages`/`condopackages_dev`. Este
> documento já usa os nomes novos; os checkpoints antigos mantêm os nomes da época. **A tabela agora é `deliveries`:** a
> migração `RenamePackagesTableToDeliveries` (10/11/2026) a renomeou; textos antigos que diziam "continua `packages`"
> foram corrigidos (Correção do D-023, 12/11/2026). O enum é `DeliveryStatus`.

## 1. Objetivo do projeto

Sistema web simples de **controle de encomendas** recebidas na portaria de um condomínio, para substituir o caderno
físico. Porteiros (`Operator`) e administradores (`Admin`) registram, consultam e marcam encomendas como entregues, com
histórico de auditoria. Foco exclusivo em encomendas.

## 2. Stack e restrições obrigatórias

- C#, ASP.NET Core 10 (LTS), **MVC com Controllers + Views** (não Razor Pages), Bootstrap do template padrão.
- EF Core + PostgreSQL (provedor Npgsql); ASP.NET Core Identity com cookies; NUnit; Git; Render como opção de
  hospedagem (a avaliar na Etapa 10 com documentação oficial atual).
- **Ambiente:** somente Claude Web gratuito (claude.ai). O assistente **não** acessa meu computador, não executa
  comandos, não faz commits nem deploy. Eu crio os arquivos e rodo tudo localmente. IDE: JetBrains Rider.
- Sem frontend separado, API independente, microsserviços, filas, cache, CQRS/MediatR, abstrações sem necessidade.
- Responder em português brasileiro, em etapas pequenas, parando ao fim de cada etapa. Sugerir mensagens de commit em
  português (prefixo Conventional Commits em inglês, D-014).
- Nunca pedir senhas, tokens, strings de conexão reais ou dados reais de moradores.
- **Preferências de trabalho:** sou desenvolvedor back-end e uso a conversa como um tutor particular; gosto de entender o
  porquê. Prefiro soluções **simples** e proporcionais ao porte do sistema; testes complexos demais foram rejeitados
  (D-021). Estilo de testes, quando voltarem: NUnit, AAA, nomes `Should_ExpectedBehavior_When_StateUnderTest`.

## 3. Estado real da implementação

- **Etapas 1 a 5 concluídas** (01/11, 02/11, 04/11, 08/11 e 12/11/2026; a maior parte por relato). A **Etapa 4 foi
  confirmada por mim em 08/11/2026** e a **Etapa 5 em 12/11/2026**, com os critérios atendidos por relato e sem testes
  automatizados (D-021).
- **Banco:** PostgreSQL **18.6** (Alpine) em Docker (`localhost:5432`), banco `condopackages_dev`, usuário `postgres`
  (somente desenvolvimento). Migrações aplicadas: `InitialCreate`, `AddIdentity`, `AddPackageRegistrationFields` e
  `RenamePackagesTableToDeliveries` (10/11/2026).
- **Pacotes** (`CondoPackages.Web.csproj`): `Npgsql.EntityFrameworkCore.PostgreSQL` `[10.0.3]`,
  `Microsoft.EntityFrameworkCore.Design` `[10.0.3]`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore` `[10.0.3]`,
  `EFCore.NamingConventions` `10.0.1` (snake_case). `dotnet-ef` 10.0.14, global, sem manifest.
- **Projeto de testes:** NUnit 5.0.0, NUnit3TestAdapter 6.3.1, `Microsoft.NET.Test.Sdk` 18.11.0, com
  `<Using Include="NUnit.Framework"/>`. **Sem testes** (removidos, D-021). O `.csproj` pode ainda listar `NSubstitute`
  6.2.0 e `Testcontainers.PostgreSql` 4.16.0 sem uso: conferir.
- **User Secrets:** `UserSecretsId` ativo. A string de conexão local **não** está documentada aqui (revisão do D-012). O
  User Secrets guarda também `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword`.
- **Registro do `AppDbContext` no `Program.cs`:**
  `AddDbContext<AppDbContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Default")).UseSnakeCaseNamingConvention())`.
- **Modelo de dados:**
  - `Delivery` (tabela `deliveries`): `Id`, `Apartment` (20), `RecipientName` (200), `Carrier` (100, opcional), `TrackingCode` (50, opcional),
    `Description` (200, opcional), `ReceivedAtUtc`, `ReceivedByUserId` (`string`, FK para `AspNetUsers.Id`, `Restrict`,
    sem propriedade de navegação) e `Status` (`Pending`/`Delivered`/`Cancelled`, gravado como texto, 20).
  - Identity: `ApplicationUser : IdentityUser` (classe vazia, chave `string`), `IdentityRole`; 7 tabelas `AspNet*` em
    PascalCase (D-017).
- **`AppDbContext : IdentityDbContext<ApplicationUser>`**, com `base.OnModelCreating` primeiro e a configuração de
  `Delivery` inline, com números literais nos limites (D-010, D-020).
- **Identity (`Program.cs`):** `AddIdentity<ApplicationUser, IdentityRole>`, senha mínima de 10 caracteres, bloqueio de
  5 tentativas por 5 minutos, cookie de 12 horas com renovação deslizante (`SecurePolicy = Always` fora de
  `Development`). Login por **nome de usuário**. Sem `AddDefaultTokenProviders()`.
- **Login/logout:** `AccountController`, `LoginViewModel`, views e `_LoginPartial`. Sem cadastro público.
- **Autorização por papéis, não por claims:** `Roles` (constantes `Admin`, `Operator`, `OperatorOrAdmin`). `Admin`
  **não** recebe também o papel `Operator`. **Todo controller novo precisa do seu próprio `[Authorize]`** (não há
  política global). `HomeController` e `DeliveriesController` usam `[Authorize(Roles = Roles.OperatorOrAdmin)]`.
- **Cadastro de encomendas (Etapa 4, D-020):** `DeliveriesController` com `GET Create` e `POST Create`
  (`[ValidateAntiForgeryToken]`); `CreateDeliveryViewModel` (record) só com os 5 campos do formulário; o servidor define
  `ReceivedAtUtc`, `Status` e `ReceivedByUserId` (claim `NameIdentifier`); `Trim` e opcional em branco vira `NULL`;
  Post/Redirect/Get com `TempData["Success"]`; view `Views/Deliveries/Create.cshtml`.
- **Listagem (Etapa 5, D-024):** `GET /Deliveries` (`Index`) lista **todos os status**, 20 por página (fixo no servidor),
  paginação por offset no banco (`PagedResponseOffSet<T>`, `Skip((página - 1) * 20)`/`Take(20)`), ordem por
  `ReceivedAtUtc` e `Id` decrescentes, projeção `DeliveryListItem` **sem `Description`**. Filtros por GET (`search`,
  `status`, `from`, `to`, `page`) em `DeliveryListFilter`: busca única com `ILike` ("contém") em `Apartment` **ou**
  `RecipientName` (só `Trim`; `%`, `_` e `\` escapados); período em **dias do horário de Brasília**
  (`America/Sao_Paulo`, `CondominiumTime`), com as duas pontas inclusivas; `From` > `To` ignora o período e mostra erro.
  A view tem formulário GET, links da paginação que preservam os filtros, dois estados vazios e a data exibida em
  horário de Brasília.
- **Menu (`_Layout.cshtml`):** "Início", "Registrar encomenda", "Encomendas" (entregue em 10/11/2026; **aplicação não
  confirmada**) e "Privacidade", só para `Operator`/`Admin`
  (`User.IsInRole`); o `[Authorize]` do controller é a proteção real. A página `Privacy` do template continua em inglês.
- **Bootstrap (`Data/IdentityBootstrap.cs`):** chamado logo depois de `Build()`. Cria os papéis e, só se não houver
  nenhum `Admin`, o administrador inicial a partir de `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword`.
- **Não existe:** entrega, cancelamento, auditoria, gerenciamento de usuários, testes automatizados. Hoje só há o
  administrador (bootstrap); não existe nenhum usuário com o papel `Operator`.

## 4. Etapa atual e critérios pendentes

**Etapas 1 a 5 concluídas.** A Etapa 4 foi confirmada por mim em 08/11/2026 e a **Etapa 5 em 12/11/2026**, ambas com o
critério atendido em grande parte por relato e **sem testes automatizados** (D-021).

**Etapa 5 — Listagem, pesquisa e filtros (concluída):** `/Deliveries` lista, pesquisa, filtra por status e período e
pagina no banco; ver a seção 3 e `docs/checkpoints/STEP-05.md`. Decisões de fechamento: o redirect do cadastro continua
voltando ao `Create`; **índices adiados**; limpeza dos 45 registros de teste **autorizada** (execução minha, não
confirmada).

**Etapa 6 — Entrega e cancelamento: NÃO iniciada.** Ver a seção 11.

Pendências que não bloqueiam: testes automatizados (D-021) e o acesso de um `Operator` (só após a Etapa 8). **A esclarecer
no início da Etapa 6:** a divergência do `DeliveriesController` e as demais pendências da seção 10.

Histórico: em 09/11/2026 descobriu-se que a migração `AddPackageRegistrationFields` estava vazia e o banco sem as
colunas da Etapa 4; foi refeita, revisada e aplicada (ver "Correção da migração" em `DECISIONS.md`). A melhoria dos
apartamentos (D-022) foi implementada em 09/11/2026, por relato.

## 5. Estrutura de diretórios

Estrutura **no disco**. No `CondoPackages.slnx` e no Rider, os projetos aparecem agrupados nas **pastas de solução**
`src/` e `tests/`, que **não existem como diretórios** (D-003 revisado). Caminhos e comandos usam o disco.

```text
CondoPackages/                 # raiz do repositório local
├── CondoPackages.slnx
├── .gitignore  LICENSE  README.md
├── docs/
│   ├── ROADMAP.md  PROGRESS.md  ARCHITECTURE.md  DECISIONS.md  HANDOFF.md
│   └── checkpoints/STEP-01.md  STEP-02.md  STEP-03.md  STEP-04.md  STEP-05.md
├── CondoPackages.Web/         # MVC
│   ├── Controllers/           # Home, Account, Deliveries
│   ├── Views/                 # Home, Account, Deliveries, Shared (_Layout, _LoginPartial)
│   ├── Data/                  # AppDbContext.cs, IdentityBootstrap.cs
│   ├── Models/
│   │   ├── Deliveries/        # Delivery.cs, DeliveryStatus.cs, CreateDeliveryViewModel.cs,
│   │   │                      # ApartmentCatalog.cs, ValidApartmentAttribute.cs,
│   │   │                      # DeliveryStatusExtensions.cs, DeliveryListFilter.cs,
│   │   │                      # DeliveryListItem.cs, DeliveryListViewModel.cs, CondominiumTime.cs
│   │   ├── Paging/            # PagedResponseOffSet.cs
│   │   ├── Users/             # ApplicationUser.cs, Roles.cs
│   │   └── Account/           # LoginViewModel.cs
│   ├── Migrations/            # InitialCreate, AddIdentity, AddPackageRegistrationFields,
│   │                          # RenamePackagesTableToDeliveries
│   ├── wwwroot/
│   ├── Program.cs
│   └── CondoPackages.Web.csproj
└── CondoPackages.Tests/       # NUnit; referencia o projeto Web; sem testes por ora
```

`.idea/` aparece por causa do Rider e não faz parte da arquitetura.

## 6. Arquivos importantes

| Arquivo | Propósito |
| --- | --- |
| `docs/HANDOFF.md` | Este arquivo. |
| `docs/ROADMAP.md` | Etapas, estados, critérios. |
| `docs/PROGRESS.md` | Progresso real e pendências. |
| `docs/DECISIONS.md` | Decisões D-001 a D-024 (com revisões) e pendências de negócio. |
| `docs/ARCHITECTURE.md` | Arquitetura e modelo de dados (**a atualizar**: Identity e cadastro). |
| `docs/checkpoints/STEP-01.md` a `STEP-05.md` | Registro de cada etapa. |
| `CondoPackages.Web/Program.cs` | Configuração da aplicação (Identity, cookie, bootstrap). |
| `CondoPackages.Web/Data/AppDbContext.cs`, `Data/IdentityBootstrap.cs` | Camada de dados e bootstrap. |
| `CondoPackages.Web/Controllers/DeliveriesController.cs`, `Models/Deliveries/` | Cadastro e listagem de encomendas. |
| `CondoPackages.Web/Migrations/` | Migrações. |

## 7. Decisões já tomadas (não rediscutir sem motivo)

D-001 MVC monolítico · D-002 .NET 10 LTS · D-003 nome `CondoPackages`; `src/` e `tests/` são só pastas de solução ·
D-004 código em inglês, UI/docs em pt-BR · D-005 `.slnx` · D-006 testes referenciam o Web · D-007 Rider · D-008 provedor
Npgsql 10.x · D-009 snake_case via `EFCore.NamingConventions` (exceção de nomes de tabela do Identity, D-017) · D-010
configuração inline no `OnModelCreating` (preferência do responsável por `IEntityTypeConfiguration<T>`; reavaliar na
Etapa 7) · D-011 PostgreSQL em Docker, `postgres` só em desenvolvimento · D-012 string de conexão fora de arquivo
versionado, chave `ConnectionStrings:Default` (revisado em 03/11/2026) · D-013 `dotnet-ef` global, sem manifest · D-014
commits em pt-BR · D-015 modelo de `Delivery` (antes `Package`; campos de cadastro adicionados na Etapa 4; entrega e concorrência na
Etapa 6) · D-016 Identity pelo núcleo com `AccountController` próprio · D-017 tabelas `AspNet*` · D-018 login por nome de
usuário, senha de 10+, bloqueio de 5 tentativas por 5 minutos, cookie de 12 horas · D-019 papéis e primeiro
administrador por configuração externa; autorização por **papéis** · **D-020** cadastro de encomendas (ViewModel
separado, FK `Restrict`, limites duplicados, normalização, Post/Redirect/Get, menu por papel) · **D-021** testes
automatizados da Etapa 4 adiados · **D-022** dropdown de apartamentos (**Fixada** em 08/11/2026, rótulo `Cobertura`; implementada em 09/11/2026) ·
**D-023** renomeação `Package` → `Delivery` (09/11/2026; **tabela `deliveries`**, corrigido em 12/11/2026) · **D-024**
listagem de encomendas (**Fixada** em 12/11/2026, com a revisão de 12/11/2026: busca única, período em horário de
Brasília, índices adiados). Detalhes em `DECISIONS.md`.

## 8. Comandos relevantes

Na raiz do repositório:

```bash
dotnet build
dotnet test
dotnet run --project CondoPackages.Web
dotnet ef migrations has-pending-model-changes --project CondoPackages.Web
dotnet ef migrations add <Nome> --project CondoPackages.Web
dotnet ef migrations remove --project CondoPackages.Web      # só se a migração ainda NÃO foi aplicada
dotnet ef database update --project CondoPackages.Web
dotnet user-secrets list --project CondoPackages.Web | cut -d= -f1   # só os nomes das chaves; sem o valor
```

Os User Secrets só são carregados no ambiente `Development`. Aplicar as migrações **antes** de executar a aplicação: o
bootstrap consulta os papéis na inicialização. Revisar o conteúdo de **toda** migração gerada antes de aplicar
(`dotnet ef migrations script <de> <para>` mostra o SQL sem tocar no banco) e, depois de aplicar, conferir as colunas em
`information_schema.columns`: `has-pending-model-changes` compara o código com o _snapshot_, não com o banco, e não
detecta migração vazia. Nunca apagar arquivos de migração à mão: usar `dotnet ef migrations remove`.

## 9. Resultados de testes confirmados por mim

- `dotnet build`: OK (relato; saídas coladas em 09/11 e em 11/11/2026).
- `dotnet test`: sem testes no repositório. Em 08/11/2026, 19 testes do ViewModel rodaram (7 passaram e 12 falharam
  por causa do record posicional com `Validator.TryValidateObject`) e foram removidos (D-021).
- Migrações aplicadas. A `AddPackageRegistrationFields` foi **refeita em 09/11/2026** (a original tinha `Up()` vazio),
  com o conteúdo colado e revisado e o `defaultValue: ""` removido à mão.
- Manuais, por relato: login e logout do administrador; anônimo vai ao login; acesso negado por papel; cadastro de
  encomenda válida e inválida; gravação conferida no banco; link no menu.
- **Etapa 5, confirmada por mim em 12/11/2026 (por relato):** listagem, filtros (busca, status, período) e tela
  funcionam. **Saídas coladas (11/11):** `ToTable("deliveries")` no `AppDbContext`; `has-pending-model-changes` sem
  mudanças; as 4 migrações (com `RenamePackagesTableToDeliveries`); `information_schema.tables` (só `deliveries`).
  **Sem saída:** as URLs de teste do 5a, o SQL do console e o `grep` pelos nomes de ViewModel (vazio; não esclarecido).
  Há **45 registros de teste** no banco (`DELETE` autorizado; execução não confirmada).
- **Não informados individualmente:** bloqueio por tentativas; anônimo na rota `/Deliveries/Create`; acesso de um usuário
  `Operator` (ainda não existe).

## 10. Erros conhecidos e questões em aberto

- **A esclarecer no início da Etapa 6:**
  - **`DeliveriesController` e ViewModel:** o arquivo enviado ao assistente em 11/11/2026 usava `CreatePackageViewModel` e
    `AddRange`, contra o D-023 e o passo 5.2 da Etapa 5; o build passa e o `grep -rnE
    "CreatePackageViewModel|CreateDeliveryViewModel"` **não retornou nada** (relato). O nome real do ViewModel do `Create`
    **não foi confirmado**: `grep -n "ViewModel" CondoPackages.Web/Controllers/DeliveriesController.cs`. Enviar o controller
    atual antes de qualquer alteração nele.
  - **Menu:** confirmar a aplicação do link "Encomendas".
  - **Dados de teste:** 45 registros (`recipient_name` = `Teste N`) na tabela `deliveries`; apagar (autorizado):
    `DELETE FROM deliveries WHERE recipient_name LIKE 'Teste %';`.
  - **Migração `RenamePackagesTableToDeliveries`:** conteúdo não revisado numa conversa; conferir com
    `dotnet ef migrations script AddPackageRegistrationFields RenamePackagesTableToDeliveries --project CondoPackages.Web`.
- **Testes automatizados (D-021):** retomar **no início da Etapa 6**. O provedor InMemory do EF Core não cobre FK, limites
  de coluna, migrações nem concorrência; as transições de estado e a concorrência pedem PostgreSQL real. Decidir a
  estratégia na retomada.
- **Melhoria dos apartamentos (D-022, Fixada e implementada em 09/11/2026, por relato):** 85 opções (`201` a `1506` e
  `Cobertura`); o `999` forjado passou a ser recusado depois do reinício do app. A causa de ele ter sido aceito antes
  **não foi confirmada**.
- **`.gitignore`:** a regra que ignora pastas `packages` continua valendo; evitar criar pastas com esse nome.
- **Limites duplicados** entre `CreateDeliveryViewModel` e `OnModelCreating`.
- **Record posicional e MVC:** atributos de validação nos parâmetros do construtor; nunca `[property: ...]`.
- **Pacotes com versão exata `[10.0.3]`** (Npgsql, Design, Identity): atualizar os três juntos antes da Etapa 9.
- **Bootstrap:** exige migrações aplicadas e roda em qualquer inicialização do host (incluindo testes com
  `WebApplicationFactory`); considerar na Etapa 9. Procedimento de produção na Etapa 10.
- **Sem política global de autorização:** avaliar `FallbackPolicy` e `AutoValidateAntiforgeryToken` na Etapa 9.
- **Produção (Etapa 10):** forwarded headers no Render; senha nova para qualquer ambiente acessível pela rede; garantir
  o banco de fusos (`tzdata`) para o `CondominiumTime`.
- **Listagem (D-024):** índices adiados (reavaliar com `EXPLAIN` se o volume crescer; `ILIKE '%texto%'` não usa B-tree
  comum); fuso fixo em `CondominiumTime` (`America/Sao_Paulo`; tornar configurável se necessário); a listagem não mostra
  "registrado por" (avaliar a propriedade de navegação nas Etapas 6 e 7).
- **Nome do tipo de paginação:** o código usa `PagedResponseOffSet` e os documentos seguem o código; renomear para
  `PagedResponseOffset` (Shift+F6 no Rider) é opcional e deve ir num commit próprio.
- **Lições recentes (detalhes em `STEP-05.md`):** documento não é estado real (a tabela era `deliveries`, não
  `packages`); `has-pending-model-changes` não olha o banco; validar o parâmetro e não a propriedade nas guardas;
  `timestamptz` exige `Kind = Utc`; saída vazia de comando precisa ser entendida antes de concluir.
- **Etapa 8:** `AddDefaultTokenProviders()` se houver tokens; ativar/desativar usuários; testar o acesso do `Operator`;
  rever a revalidação da sessão do cookie na documentação. **Cada porteiro precisa de conta própria** (login compartilhado
  anula o rastreio por usuário).
- Senha de desenvolvimento reaproveitada de um projeto antigo e já compartilhada em conversa: não reutilizar fora da
  máquina local.
- Página `Privacy` do template ainda em inglês e sem conteúdo real.
- Em aberto (futuro): retenção de dados/LGPD, backup e plano de hospedagem.
- Pendências herdadas: salvar o `PROMPT.md` em `docs/PROMPT.md`; conferir pacotes sem uso no `.csproj` de testes;
  atualizar `README.md` e `docs/ARCHITECTURE.md`.

## 11. Próxima tarefa concreta

1. **Antes de começar:** salvar estes documentos e commitar (`docs: fecha a Etapa 5 e atualiza a documentação (tabela
   deliveries, D-024 e próxima etapa)`); executar o `DELETE` dos dados de teste; conferir as pendências da seção 10.
2. **Etapa 6 — Entrega e cancelamento (NÃO iniciada).** O cancelamento é a "exclusão" do sistema: **não há exclusão
   física** (PROMPT, seção 6.2) e **não** se cria `IsDeleted`, porque `Status = Cancelled` já é a exclusão lógica.
   Proposta de passos (**a aprovar**):
   - **6.1 Decisões** (pedir uma de cada vez, com recomendação): (a) cancelar encomenda **já entregue**: regra inicial do
     PROMPT = não permitir pela operação comum; (b) quem cancela (`Operator` e `Admin`); (c) colunas na `Delivery`:
     `DeliveredAtUtc`, `DeliveredByUserId`, `CollectedByName`, `CancelledAtUtc`, `CancelledByUserId`,
     `CancellationReason` (FKs `Restrict`, como `ReceivedByUserId`) — recomendação: já na Etapa 6, porque a auditoria
     (Etapa 7) vem depois e o cancelamento não pode nascer sem registrar o responsável; (d) token de concorrência (no
     Npgsql, mapeado em `xmin`; **confirmar a forma atual na documentação do provedor 10.x**) e a mensagem de conflito;
     (e) `DeliveryService` concreto, sem interface, ou regras no controller; (f) estratégia dos testes (retomada do
     D-021) com PostgreSQL real, por exemplo Testcontainers (já listado no `.csproj` de testes); (g) limites de
     `CollectedByName` e `CancellationReason`.
   - **6.2** Modelo e migração (revisada com `migrations script` antes de aplicar e conferida em `information_schema`).
   - **6.3** Entrega (só encomendas pendentes; nome de quem retirou; data e usuário definidos no servidor; conflito
     concorrente tratado).
   - **6.4** Cancelamento com justificativa (estado verificado; nada de apagar o registro).
   - **6.5** Botões na listagem (só para pendentes), confirmação e mensagens.
   - **6.6** Testes dos cenários válidos e inválidos, e fechamento (`STEP-06.md`, `ROADMAP.md`, `PROGRESS.md`).
3. **Etapa 7 — Auditoria:** `AuditEvent` gravado na **mesma transação** da operação; a auditoria no banco ajuda a rastrear,
   mas **não é inviolável** contra quem tenha acesso direto ao banco (PROMPT, seção 6.3).
4. Em passos pequenos, parando ao final de cada um. Toda mudança de modelo gera uma migração **revisada antes de
   aplicar**.

## 12. Como continuar em uma conversa nova

1. Enviar ao assistente: o `PROMPT.md` completo, este `HANDOFF.md`, `docs/checkpoints/STEP-05.md` e `STEP-04.md`,
   `docs/PROGRESS.md`, `docs/ROADMAP.md`, `docs/DECISIONS.md`, `CondoPackages.Web/CondoPackages.Web.csproj`,
   `CondoPackages.Tests/CondoPackages.Tests.csproj`, `CondoPackages.Web/Program.cs`, `CondoPackages.Web/Data/AppDbContext.cs`,
   `CondoPackages.Web/Models/Deliveries/` (`Delivery.cs`, `DeliveryStatus.cs`, `DeliveryStatusExtensions.cs`,
   `DeliveryListFilter.cs`, `DeliveryListItem.cs`, `DeliveryListViewModel.cs`, `CondominiumTime.cs`,
   `CreateDeliveryViewModel.cs`, `ApartmentCatalog.cs`, `ValidApartmentAttribute.cs`), `CondoPackages.Web/Models/Paging/`
   (`PagedResponseOffSet.cs`), `CondoPackages.Web/Controllers/DeliveriesController.cs` (**a versão atual do disco**),
   `CondoPackages.Web/Views/Deliveries/Index.cshtml` e `Create.cshtml`, `CondoPackages.Web/Views/Shared/_Layout.cshtml`, a
   saída de `ls CondoPackages.Web/Migrations` e de `ls` na raiz do repositório.
2. Pedir que leia o estado documentado, identifique a próxima tarefa, **não repita as Etapas 1 a 5** e destaque qualquer
   contradição entre os documentos e o código enviado.
3. Mensagem sugerida: "Leia o PROMPT.md e o HANDOFF.md. As Etapas 1 a 5 estão concluídas e a Etapa 6 (Entrega e
   cancelamento) ainda não foi iniciada. Siga a seção 11: comece pelo passo 6.1 (decisões), destaque as contradições
   entre os documentos e o código e avance em passos pequenos, parando ao final de cada passo para minha confirmação."
4. Nunca enviar senhas, tokens ou strings de conexão reais.
