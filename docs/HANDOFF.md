# Handoff — retomada em nova conversa

_Última atualização: 10/11/2026 — Etapas 1 a 4 concluídas (testes automatizados da Etapa 4 adiados); D-022 (dropdown
de apartamentos) **implementada**; D-023 renomeou `Package` para `Delivery`; **Etapa 5 em andamento** (passos 1 a 4 de
7 feitos, por relato)._

> **Nomes de código (D-023):** desde 09/11/2026, `Package`/`Packages` passaram a ser `Delivery`/`Deliveries` (modelo,
> ViewModel, controller, views e pastas). O projeto e o banco continuam `CondoPackages`/`condopackages_dev`. Este
> documento já usa os nomes novos; os checkpoints antigos mantêm os nomes da época. A **tabela continua `packages`**
> (sem migração de renomeação) e o enum é `DeliveryStatus` (confirmado em 09/11/2026; ver D-023).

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

- **Etapas 1 a 4 concluídas** (01/11, 02/11, 04/11 e 08/11/2026; a maior parte por relato). A **Etapa 4 foi confirmada
  por mim em 08/11/2026**, com o critério atendido por relato e sem testes automatizados (D-021).
- **Banco:** PostgreSQL **18.6** (Alpine) em Docker (`localhost:5432`), banco `condopackages_dev`, usuário `postgres`
  (somente desenvolvimento). Migrações aplicadas: `InitialCreate`, `AddIdentity` e `AddPackageRegistrationFields`.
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
  - `Delivery`: `Id`, `Apartment` (20), `RecipientName` (200), `Carrier` (100, opcional), `TrackingCode` (50, opcional),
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
- **Menu (`_Layout.cshtml`):** "Início", "Registrar encomenda" e "Privacidade", só para `Operator`/`Admin`
  (`User.IsInRole`); o `[Authorize]` do controller é a proteção real. A página `Privacy` do template continua em inglês.
- **Bootstrap (`Data/IdentityBootstrap.cs`):** chamado logo depois de `Build()`. Cria os papéis e, só se não houver
  nenhum `Admin`, o administrador inicial a partir de `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword`.
- **Não existe:** listagem, pesquisa, entrega, cancelamento, auditoria, gerenciamento de usuários, testes automatizados.
  Não há tela para ver as encomendas: a conferência é pelo DBeaver.

## 4. Etapa atual e critérios pendentes

**Etapa 4 concluída e confirmada por mim em 08/11/2026.** Critério: um usuário autorizado registra uma encomenda válida
— atendido por relato. Pendente (não bloqueia): testes automatizados (D-021), o acesso de um `Operator` (só após a
Etapa 8). **Aviso:** em 09/11/2026 descobriu-se que a migração `AddPackageRegistrationFields` estava vazia e o banco
sem as colunas da Etapa 4 (o relato de "cadastro gravado" não se confirmou no estado do banco naquele dia). Foi refeita,
revisada e aplicada, e o cadastro funcionou (relato). Ver "Correção da migração" em `DECISIONS.md`.

**Melhoria dos apartamentos (D-022): implementada em 09/11/2026, por relato** (`ApartmentCatalog`, validação
`[ValidApartment]` no servidor e `<select>` na view; requisição forjada com `999` recusada). Renomeação `Package` →
`Delivery` registrada no D-023.

**Etapa 5 — Listagem, pesquisa e filtros: EM ANDAMENTO (não concluída).** Feitos, por relato do responsável em
10/11/2026: (1) `PagedResponseOffset<T>`; (2) correções de arquivos já entregues; (3) tipos da listagem; (4) action
`Index` com paginação no banco e `Index.cshtml` mínima, funcionando. Faltam: filtros (status, busca, período), o
restante do passo 6 (destino do redirect e links da paginação) e os índices. Detalhes na seção 11 e em
`docs/checkpoints/STEP-05.md` (checkpoint **parcial**).

## 5. Estrutura de diretórios

Estrutura **no disco**. No `CondoPackages.slnx` e no Rider, os projetos aparecem agrupados nas **pastas de solução**
`src/` e `tests/`, que **não existem como diretórios** (D-003 revisado). Caminhos e comandos usam o disco.

```text
CondoPackages/                 # raiz do repositório local
├── CondoPackages.slnx
├── .gitignore  LICENSE  README.md
├── docs/
│   ├── ROADMAP.md  PROGRESS.md  ARCHITECTURE.md  DECISIONS.md  HANDOFF.md
│   └── checkpoints/STEP-01.md  STEP-02.md  STEP-03.md  STEP-04.md
├── CondoPackages.Web/         # MVC
│   ├── Controllers/           # Home, Account, Deliveries
│   ├── Views/                 # Home, Account, Deliveries, Shared (_Layout, _LoginPartial)
│   ├── Data/                  # AppDbContext.cs, IdentityBootstrap.cs
│   ├── Models/
│   │   ├── Deliveries/        # Delivery.cs, DeliveryStatus.cs, CreateDeliveryViewModel.cs,
│   │   │                      # ApartmentCatalog.cs, ValidApartmentAttribute.cs,
│   │   │                      # DeliveryStatusExtensions.cs, DeliveryListFilter.cs,
│   │   │                      # DeliveryListItem.cs, DeliveryListViewModel.cs
│   │   ├── Paging/            # PagedResponseOffset.cs
│   │   ├── Users/             # ApplicationUser.cs, Roles.cs
│   │   └── Account/           # LoginViewModel.cs
│   ├── Migrations/            # InitialCreate, AddIdentity, AddPackageRegistrationFields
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
| `docs/checkpoints/STEP-01.md` a `STEP-04.md` | Registro de cada etapa. |
| `CondoPackages.Web/Program.cs` | Configuração da aplicação (Identity, cookie, bootstrap). |
| `CondoPackages.Web/Data/AppDbContext.cs`, `Data/IdentityBootstrap.cs` | Camada de dados e bootstrap. |
| `CondoPackages.Web/Controllers/DeliveriesController.cs`, `Models/Deliveries/` | Cadastro de encomendas. |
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
**D-023** renomeação `Package` → `Delivery` (09/11/2026) · **D-024** listagem de encomendas (**Proposta**, com os itens do
responsável já confirmados). Detalhes em `DECISIONS.md`.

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

- `dotnet build`: OK (relato).
- `dotnet test`: sem testes no repositório. Em 08/11/2026, 19 testes do ViewModel rodaram (7 passaram e 12 falharam
  por causa do record posicional com `Validator.TryValidateObject`) e foram removidos (D-021).
- Migrações aplicadas. A `AddPackageRegistrationFields` foi **refeita em 09/11/2026** (a original tinha `Up()` vazio),
  com o conteúdo colado e revisado e o `defaultValue: ""` removido à mão.
- Manuais, por relato: login e logout do administrador; anônimo vai ao login; acesso negado por papel; cadastro de
  encomenda válida e inválida; gravação conferida no banco; link no menu.
- **Etapa 5, por relato (10/11/2026):** `/Deliveries` lista e pagina corretamente, depois da correção da guarda do
  `PagedResponseOffset`. A saída do SQL no console **não** foi informada. Há **45 registros de teste** no banco.
- **Não informados individualmente:** bloqueio por tentativas; anônimo na rota `/Deliveries/Create`; acesso de um usuário
  `Operator` (ainda não existe).

## 10. Erros conhecidos e questões em aberto

- Nenhum erro conhecido.
- **Testes automatizados (D-021):** retomar, de preferência no início da Etapa 6. O provedor InMemory do EF Core não
  cobre FK, limites de coluna nem migrações; decidir a estratégia na retomada.
- **Melhoria dos apartamentos (D-022, Fixada e implementada em 09/11/2026, por relato):** 85 opções (`201` a `1506` e
  `Cobertura`); o `999` forjado passou a ser recusado depois do reinício do app. A causa de ele ter sido aceito antes
  **não foi confirmada**.
- **Após o D-023:** a tabela continua `packages`, não houve migração de renomeação e não há nada pendente (relato do
  responsável, 09/11/2026). O `DbSet` agora é `Deliveries`, com `ToTable("packages")`, e o ViewModel é
  `CreateDeliveryViewModel`. `has-pending-model-changes` foi dado como OK por relato, sem saída.
- **`.gitignore`:** a regra que ignora pastas `packages` continua valendo; evitar criar pastas com esse nome.
- **Limites duplicados** entre `CreateDeliveryViewModel` e `OnModelCreating`.
- **Record posicional e MVC:** atributos de validação nos parâmetros do construtor; nunca `[property: ...]`.
- **Pacotes com versão exata `[10.0.3]`** (Npgsql, Design, Identity): atualizar os três juntos antes da Etapa 9.
- **Bootstrap:** exige migrações aplicadas e roda em qualquer inicialização do host (incluindo testes com
  `WebApplicationFactory`); considerar na Etapa 9. Procedimento de produção na Etapa 10.
- **Sem política global de autorização:** avaliar `FallbackPolicy` e `AutoValidateAntiforgeryToken` na Etapa 9.
- **Produção (Etapa 10):** forwarded headers no Render; senha nova para qualquer ambiente acessível pela rede.
- **Etapa 5 (em andamento):** ver seção 11. Pesquisa sem diferenciar maiúsculas de minúsculas (`ILike`) e tratamento de
  espaços internos; ordenação de `Apartment` por texto põe `1001` antes de `201` (se houver ordenação por apartamento:
  `length` e depois texto, testado no PostgreSQL); **fuso horário** do filtro de período; índices (decidir com
  `EXPLAIN`); destino do redirect após o cadastro (hoje volta ao `Create`); propriedade de navegação para "registrado
  por".
- **D-024 segue Proposta:** só os itens 1, 2 e 8 são do responsável; ordem, 20 por página, filtros por GET, projeção e
  rótulos (itens 3 a 7) aguardam aprovação.
- **Nome do tipo de paginação:** no código estava `PagedResponseOffSet` (S maiúsculo, arquivo `PagedResponseOffSet.cs`);
  os documentos usam `PagedResponseOffset`. Renomear no Rider (Shift+F6) ou ajustar os documentos.
- **Lição (10/11/2026):** nas guardas do construtor do `PagedResponseOffset`, validar os **parâmetros** (`pageNumber`) e
  não as propriedades (`PageNumber`): a propriedade ainda vale 0 e a guarda lança exceção sempre.
- **Etapa 6:** token de concorrência; possível service (classe concreta no DI, sem interface) entre as Etapas 6 e 7.
- **Etapa 8:** `AddDefaultTokenProviders()` se houver tokens; ativar/desativar usuários; testar o acesso do `Operator`;
  rever a revalidação da sessão do cookie na documentação.
- Senha de desenvolvimento reaproveitada de um projeto antigo e já compartilhada em conversa: não reutilizar fora da
  máquina local.
- Página `Privacy` do template ainda em inglês e sem conteúdo real.
- Em aberto (futuro): retenção de dados/LGPD, fuso horário do condomínio, backup e plano de hospedagem.
- **45 registros de teste** (`recipient_name` = `Teste N`) na tabela `packages` do banco de desenvolvimento; apagar ao
  fim da Etapa 5: `DELETE FROM packages WHERE recipient_name LIKE 'Teste %';`.
- Pendências herdadas: salvar o `PROMPT.md` em `docs/PROMPT.md`; conferir pacotes sem uso no `.csproj` de testes.

## 11. Próxima tarefa concreta

1. ~~Confirmação da Etapa 4~~ — **feita em 08/11/2026.** **Atualizar `ROADMAP.md` e `PROGRESS.md`**: eles nunca
   chegaram ao assistente desta conversa. Enviá-los na nova conversa e pedir a atualização (Etapa 4 Concluída em
   08/11/2026; D-022 e D-023 feitos; Etapa 5 em andamento).
2. ~~Melhoria dos apartamentos (D-022)~~ — **implementada em 09/11/2026** (por relato). ~~Renomeação (D-023)~~ feita.
3. **Etapa 5 — Listagem, pesquisa e filtros (em andamento; passos 1 a 4 de 7 feitos, por relato).** A listagem mostra
   **todos os status** por padrão (definido pelo responsável), com filtro por status.
   - **Feitos:** (1) `PagedResponseOffset<T>`; (2) correções (label e validação do apartamento na view, `Add`, `DbSet`
     `Deliveries`, `CreateDeliveryViewModel`); (3) tipos da listagem; (4) `Index` com paginação no banco e
     `Index.cshtml` mínima. O link "Encomendas" no menu foi entregue em 10/11/2026 (`_Layout.cshtml`; confirmar que foi
     aplicado).
   - **Próximo, passo 5 — filtros.** Pedir antes ao responsável: (a) pesquisa em **um campo** (apartamento ou
     destinatário) ou em dois; (b) **fuso horário** do filtro de período (`ReceivedAtUtc` é UTC; o dia 09/11 no horário de
     Brasília começa às 03:00 UTC); (c) se o período inclui as duas pontas; (d) aprovação do D-024. Depois: formulário GET
     na `Index` (busca, status com "Todos os status", de/até), consulta com `ILike` e filtros opcionais, links da
     paginação **preservando os filtros**, mensagens de estado vazio e de validação (`From` maior que `To`).
   - **Passo 6:** destino do redirect após o cadastro e ajustes de interface. **Passo 7:** índices (migração
     **revisada** com `migrations script` e conferida em `information_schema`), limpeza dos dados de teste,
     `STEP-05.md` final, `ROADMAP.md` e `PROGRESS.md`.
4. Em passos pequenos, parando ao final de cada um. Toda mudança de modelo gera uma migração **revisada antes de
   aplicar**.

## 12. Como continuar em uma conversa nova

1. Enviar ao assistente: o `PROMPT.md` completo, este `HANDOFF.md`, `docs/checkpoints/STEP-05.md` (parcial) e
   `STEP-04.md`, `docs/PROGRESS.md`, `docs/ROADMAP.md`, `docs/DECISIONS.md`,
   `CondoPackages.Web/CondoPackages.Web.csproj`, `CondoPackages.Web/Program.cs`, `CondoPackages.Web/Data/AppDbContext.cs`,
   `CondoPackages.Web/Models/Deliveries/` (`Delivery.cs`, `DeliveryStatus.cs`, `DeliveryStatusExtensions.cs`,
   `DeliveryListFilter.cs`, `DeliveryListItem.cs`, `DeliveryListViewModel.cs`, `CreateDeliveryViewModel.cs`,
   `ApartmentCatalog.cs`, `ValidApartmentAttribute.cs`), `CondoPackages.Web/Models/Paging/` (o arquivo do
   `PagedResponseOffset`), `CondoPackages.Web/Controllers/DeliveriesController.cs`,
   `CondoPackages.Web/Views/Deliveries/Index.cshtml` e `Create.cshtml`, `CondoPackages.Web/Views/Shared/_Layout.cshtml` e a
   saída de `ls` na raiz do repositório.
2. Pedir que leia o estado documentado, identifique a próxima tarefa, **não repita as Etapas 1 a 4 nem os passos 1 a 4 da Etapa 5** e destaque qualquer
   contradição entre os documentos e o código enviado.
3. Mensagem sugerida: "Leia o PROMPT.md e o HANDOFF.md. As Etapas 1 a 4 estão concluídas e a Etapa 5 está em andamento (passos 1 a 4 feitos). Siga a seção 11: proponha
   o passo seguinte e avance em passos pequenos, parando ao final de cada passo para minha confirmação."
4. Nunca enviar senhas, tokens ou strings de conexão reais.
