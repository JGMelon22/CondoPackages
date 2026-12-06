# Registro de decisões

Cada decisão registra: contexto, alternativas, motivo, consequências e etapa/data. Mudanças de decisão devem ser
**adicionadas** (sem apagar o histórico).

Estados: `Fixada` (vem do prompt do projeto ou foi adotada e confirmada) · `Proposta` (aguardando confirmação) ·
`Substituída`.

> **Nomes de código (D-023, 09/11/2026):** `Package`/`Packages` foram renomeados para `Delivery`/`Deliveries`. As
> decisões e revisões anteriores ao D-023 mantêm os nomes da época, como histórico; a tabela de mapeamento está no D-023.
>
> **Correção (12/11/2026):** a **tabela é `deliveries`**, e não `packages` como o D-023 afirmava; ver "Correção do D-023"
> nas revisões.

---

## D-001 — Aplicação monolítica MVC com Controllers + Views

- **Estado:** Fixada (requisito do projeto). **Etapa:** 1.
- **Contexto:** sistema simples de portaria, usado por poucos usuários.
- **Alternativas:** Razor Pages, API + SPA (React/Angular/Vue).
- **Motivo:** escolha explícita do responsável; menor complexidade e adequada ao aprendizado.
- **Consequências:** sem API independente nem frontend separado, a menos que haja aprovação de mudança de escopo.

## D-002 — .NET 10 (LTS)

- **Estado:** Fixada (versão pedida); suporte verificado. **Etapa:** 1 (01/11/2026).
- **Contexto:** o projeto exige ASP.NET Core 10.
- **Verificado em fonte oficial:** .NET 10 é LTS, lançado em 11/11/2025, com suporte até 14/11/2028
  (https://dotnet.microsoft.com/platform/support-policy). Uma prévia do .NET 11 existe, mas não é indicada para produção
  e **não será usada**.
- **Consequências:** qualquer SDK `10.0.x` serve. Pacotes devem ser compatíveis com `net10.0`.

## D-003 — Nome do projeto e organização de pastas

- **Estado:** Fixada (confirmada na validação da Etapa 1, 01/11/2026); **esclarecida em 02/11/2026** (ver "Revisões",
  abaixo). **Etapa:** 1.
- **Decisão:** solução `CondoPackages`, com `src/CondoPackages.Web` e `tests/CondoPackages.Tests`.
- **Alternativas:** nome em português (ex.: `Encomendas`), projeto único sem pasta `src/`.
- **Motivo:** convenção comum, separa código de testes, escala sem reorganizar.
- **Consequências:** renomear depois custa trabalho; se preferir outro nome, altere **antes** de executar os comandos.
- **Observação (02/11/2026):** o log de build da Etapa 2 mostrou os projetos em `CondoPackages.Web/` e
  `CondoPackages.Tests/` **na raiz** do repositório local. Divergência esclarecida: ver a revisão do D-003 abaixo.

## D-004 — Idioma

- **Estado:** Fixada (confirmada na validação da Etapa 1, 01/11/2026). **Etapa:** 1.
- **Decisão:** identificadores de código em inglês (`Package`, `Apartment`, `RecipientName`, como no modelo do prompt);
  interface e documentação em português do Brasil.
- **Complemento:** mensagens de commit, ver D-014.

## D-005 — Formato do arquivo de solução: `.slnx`

- **Estado:** Fixada (confirmada na validação da Etapa 1, 01/11/2026). **Etapa:** 1 (01/11/2026).
- **Contexto:** a partir do .NET 10, `dotnet new sln` gera `.slnx` por padrão
  (https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/10.0/dotnet-new-sln-slnx-default).
- **Alternativa:** `dotnet new sln --format sln` (formato clássico).
- **Motivo:** é o padrão atual do SDK, em XML legível e com diffs menores.
- **Consequências:** ferramentas muito antigas podem não abrir `.slnx`; o SDK e editores atuais suportam.

## D-006 — Projeto de testes referencia o projeto Web

- **Estado:** Fixada (confirmada na validação da Etapa 1, 01/11/2026). **Etapa:** 1.
- **Motivo:** permitirá testar regras e, nas etapas seguintes, a aplicação completa.
- **Consequências:** pacotes de teste adicionais (ex.: testes de integração, Testcontainers) só entram quando houver
  necessidade, com justificativa.

## D-007 — IDE e arquivos de IDE

- **Estado:** Fixada. **Etapa:** 1 (01/11/2026).
- **Contexto:** o responsável usa JetBrains Rider. O Rider cria a pasta `.idea/` e agrupamentos visuais (como `config`)
  na árvore de projetos.
- **Decisão:** esses itens são do IDE e não fazem parte da arquitetura. O projeto não depende de um IDE específico: tudo
  funciona com `dotnet` na linha de comando.
- **Observação:** a árvore do Rider mostrou arquivos soltos (`nunit.engine*.dll`, `NUnit3.TestAdapter.*`,
  `testcentric*.dll`) e uma pasta `net8.0` no projeto de testes. O responsável os considerou um comportamento do Rider;
  **não foram investigados** e não foi verificado se entraram no commit. Se houver dúvida, ver `docs/PROGRESS.md`
  (Problemas pendentes).

## D-008 — Provedor do EF Core para PostgreSQL: Npgsql

- **Estado:** Fixada (adotada e implementada pelo responsável). **Etapa:** 2 (02/11/2026).
- **Contexto:** o EF Core precisa de um provedor específico por banco.
- **Decisão:** `Npgsql.EntityFrameworkCore.PostgreSQL`, linha `10.x` (versão em uso: 10.0.3, que traz o EF Core 10.0.4).
- **Alternativas:** Npgsql puro ou Dapper (sem migrações automáticas; o roadmap exige migrações).
- **Motivo:** provedor open source padrão para PostgreSQL, alinhado à linha do EF Core 10.
- **Consequências:** a linha `11.0.0-preview` **não será usada** (mesmo critério da D-002). Atualizações devem
  permanecer na linha 10.x.

## D-009 — Nomes de tabelas e colunas em snake_case

- **Estado:** Fixada (adotada e implementada pelo responsável). **Etapa:** 2 (02/11/2026).
- **Contexto:** por padrão, o EF Core usa o nome do `DbSet` e das propriedades (`Packages`, `RecipientName`). O
  PostgreSQL converte identificadores sem aspas para minúsculas, então nomes em PascalCase exigem aspas em todo SQL
  escrito à mão.
- **Decisão:** `EFCore.NamingConventions` com `UseSnakeCaseNamingConvention()` no registro do `DbContext` (`packages`,
  `recipient_name`, `pk_packages`).
- **Alternativas:** manter PascalCase; mapear nomes manualmente com `ToTable`/`HasColumnName`.
- **Motivo:** convenção da comunidade PostgreSQL; SQL e `psql` mais legíveis; sem mapeamento manual.
- **Consequências:** o plugin é **mantido pela comunidade**, sem suporte da Microsoft. O pacote correto é
  `EFCore.NamingConventions` (versão em uso: 10.0.1); **não** usar o similar `EntityFrameworkCore.NamingConventions`,
  depreciado. A decisão foi tomada **antes da primeira migração**; adicionar ou remover a convenção depois gera uma
  migração que renomeia tudo e recria chaves primárias. As tabelas do Identity (Etapa 3) também ficarão em snake_case.

## D-010 — Configuração das entidades dentro do `OnModelCreating`

- **Estado:** Fixada (decidida pelo responsável); **compatibilidade com o prompt confirmada em 02/11/2026** (ver
  "Revisões"). **Etapa:** 2 (02/11/2026).
- **Contexto:** há uma única entidade; o `ARCHITECTURE.md` não previa classes de configuração separadas.
- **Decisão:** configurar propriedades diretamente no `OnModelCreating` do `AppDbContext`.
- **Alternativa:** uma classe `IEntityTypeConfiguration<T>` por entidade, registrada com
  `ApplyConfigurationsFromAssembly`.
- **Motivo:** menor estrutura enquanto o modelo é pequeno.
- **Consequências:** migrar para classes separadas quando o método crescer (provável na Etapa 7, com `AuditEvent`, ou na
  Etapa 3, com o Identity). A migração entre os estilos é mecânica e **não altera o esquema**. Se o `PROMPT.md` exigir
  uma estrutura específica (por exemplo, `Data/Configurations`), ele prevalece.

## D-011 — PostgreSQL local em Docker; usuário `postgres` somente no desenvolvimento

- **Estado:** Fixada (decidida pelo responsável). **Etapa:** 2 (02/11/2026).
- **Contexto:** o responsável já mantém PostgreSQL em Docker, publicado em `localhost:5432`, com o banco
  `condopackages_dev`.
- **Decisão:** usar esse contêiner no desenvolvimento, com o superusuário `postgres`.
- **Alternativas:** instalador nativo; usuário dedicado de privilégio limitado (`condo_dev`), recomendado pelo
  assistente e **não adotado**.
- **Motivo:** simplicidade no ambiente local.
- **Consequências:** o superusuário é aceitável **só em desenvolvimento local**. Produção (Etapa 10) deve usar um
  usuário limitado ao próprio banco e uma senha nova. A senha atual de desenvolvimento é reaproveitada de um projeto
  antigo e foi compartilhada em uma conversa: **não reutilizar** fora da máquina local. Versão do PostgreSQL da imagem:
  não informada. Sem volume confirmado: os dados podem ser perdidos se o contêiner for removido (aceitável no
  desenvolvimento).

## D-012 — String de conexão no User Secrets, chave `ConnectionStrings:Default`

- **Estado:** Fixada (decidida pelo responsável). **Etapa:** 2 (02/11/2026).
- **Contexto:** a string de conexão contém senha e não pode ir para o repositório.
- **Decisão:** guardar no User Secrets (fora do repositório) com a chave `ConnectionStrings:Default`; o código lê com
  `GetConnectionString("Default")`. Host `localhost`, não o IP do contêiner (`172.17.0.2`), que pode mudar.
- **Alternativas:** `appsettings.json` (iria para o Git); nome `DefaultConnection` (costume dos templates, mas não
  exigido pelo framework).
- **Consequências:** o User Secrets só é carregado em `Development` e **não é um cofre** (texto puro na máquina). Em
  produção, usar variáveis de ambiente (`ConnectionStrings__Default`), na Etapa 10.
- **Observação (02/11/2026):** o `Program.cs` enviado usa `GetConnectionString("Default")` diretamente, **sem**
  verificação explícita de ausência. Se o segredo não for carregado (ambiente diferente de `Development`, por exemplo),
  o erro vem do Npgsql/EF Core e pode não ser claro. Avaliar uma verificação com mensagem clara em etapa futura.

## D-013 — `dotnet-ef` como ferramenta global, sem manifest

- **Estado:** Fixada (decidida pelo responsável). **Etapa:** 2 (02/11/2026).
- **Contexto:** o assistente recomendou ferramenta local com `dotnet new tool-manifest` (versão fixada no repositório);
  o responsável preferiu a instalação global.
- **Decisão:** `dotnet-ef` global, versão 10.0.14.
- **Consequências:** a versão da ferramenta **não é versionada** no repositório e fica por conta de cada máquina; deve
  permanecer na linha 10.x, igual ou mais nova que o EF Core do projeto. O `README.md` documenta a instalação.

## D-014 — Mensagens de commit em português do Brasil

- **Estado:** Fixada (decidida pelo responsável). **Etapa:** 2 (02/11/2026).
- **Decisão:** mensagens de commit em português do Brasil, com o prefixo do Conventional Commits em inglês (`feat:`,
  `docs:`, `chore:`...). Complementa a D-004.
- **Observação:** o commit da Etapa 1 foi sugerido em inglês, então o histórico tem os dois idiomas.

## D-015 — Modelo inicial de `Package` (provisório)

- **Estado:** Proposta (comparada com o `PROMPT.md` em 02/11/2026, sem contradição; ver "Revisões"). **Etapa:** 2
  (02/11/2026).
- **Decisão:** campos `Id`, `Apartment` (máx. 20), `RecipientName` (máx. 200), `ReceivedAtUtc` e `Status` (`Pending`,
  `Delivered`, `Cancelled`). Os tamanhos foram escolhidos pelo assistente e **não** vêm de regra de negócio.
- **Escolhas embutidas:** `Status` gravado como **texto** (legível no banco; reordenar o enum não corrompe dados
  antigos); datas em **UTC** com sufixo `Utc` no nome, coerente com o armazenamento em UTC já previsto nas decisões
  pendentes.
- **Consequências:** campos como quem retirou, justificativa de cancelamento, usuário que registrou e controle de
  concorrência entram nas Etapas 3, 4 e 6, com novas migrações. O `PROMPT.md` pode exigir campos diferentes; qualquer
  divergência deve ser registrada aqui.

## D-016 — Identity pelo núcleo (`AddIdentity` + EF Core) com `AccountController` próprio

- **Data/etapa:** 02/11/2026 — Etapa 3 (Passo 3.1).
- **Contexto:** a Etapa 3 exige login/logout por cookies, papéis `Operator` e `Admin` e nenhum cadastro público. O
  projeto é MVC (Controllers + Views), não Razor Pages.
- **Alternativas consideradas:**
    1. `AddDefaultIdentity` + `Microsoft.AspNetCore.Identity.UI`: UI pronta, mas baseada em Razor Pages e com cadastro
       público, o que conflita com o prompt.
    2. `AddIdentityCore` + configuração manual de cookies, papéis e `SignInManager`: mesmo resultado, com mais
       configuração manual.
    3. `AddIdentity<ApplicationUser, IdentityRole>` + `AddEntityFrameworkStores`: **escolhida**.
    4. Autenticação própria sem Identity: descartada (o prompt exige Identity; reimplementar hash de senha e bloqueio
       aumenta o risco).
- **Decisão:** opção 3, sem o pacote `Identity.UI`. Controller e views de login/logout escritos no projeto.
- **Motivo:** mantém MVC, não traz páginas de cadastro público e usa os recursos nativos do Identity (hash de senha,
  bloqueio, papéis).
- **Consequências:** precisamos implementar manualmente o login (bloqueio por tentativas com `lockoutOnFailure`,
  anti-forgery, validação de `returnUrl` local), a criação de usuários (Etapa 8) e, se necessário, os token providers
  (`AddDefaultTokenProviders`). Passkeys do .NET 10 não serão usados (esquema versão 3 não habilitado); reavaliável.
  Versão do pacote do Identity deve ficar alinhada às do EF Core/Npgsql/Design.
- **Verificação:** documentação consultada em 02/11/2026 (Learn: configuração do Identity e `IdentityDbContext`).

## D-017 — Tabelas do Identity mantêm os nomes padrão do framework (`AspNet*`)

- **Data/etapa:** 03/11/2026 — Etapa 3 (Passo 3.3).
- **Contexto:** o `IdentityDbContext` nomeia suas tabelas explicitamente, e a convenção snake_case (D-009,
  `EFCore.NamingConventions`) não sobrescreve nomes explícitos. A migração `AddIdentity` gerou colunas e constraints em
  snake_case, mas tabelas em PascalCase (`AspNetUsers`, `AspNetRoles` etc.).
- **Alternativas consideradas:** renomear as 7 tabelas com `ToTable(...)` no `OnModelCreating`, para `asp_net_*`.
- **Decisão:** manter os nomes padrão do Identity (exceção ao D-009 apenas para nomes de tabela).
- **Motivo:** segue o padrão do framework, evita configuração extra e mantém a documentação oficial aplicável.
- **Consequências:** nomenclatura mista no banco; consultas SQL manuais precisam de aspas duplas nas tabelas do
  Identity. Renomear depois exige nova migração.
- **Esquema:** versão padrão do Identity; migração revisada, sem tabela de passkeys.

## D-018 — Login por nome de usuário, política de senha e cookie

- **Data/etapa:** 03/11/2026 — Etapa 3 (Passo 3.4).
- **Contexto:** o prompt não exige e-mail para os funcionários e pede cookies seguros e proteção contra tentativas
  excessivas de login.
- **Decisão:** login por **nome de usuário** (e-mail opcional, não coletado); senha com mínimo de **10 caracteres**
  mantendo as exigências padrão de composição; bloqueio após **5 tentativas** por **5 minutos** (valores padrão,
  explícitos); cookie com expiração de **12 horas** com renovação deslizante; `SecurePolicy = Always` fora do ambiente
  `Development`.
- **Alternativas consideradas:** login por e-mail; senha com mínimo de 6 (padrão); cookie de 14 dias (padrão);
  "lembrar-me" persistente.
- **Motivo:** menor coleta de dados; computador compartilhado na portaria justifica sessão curta e sem "lembrar-me";
  senha mais longa reduz risco de adivinhação.
- **Consequências:** o bloqueio depende de `lockoutOnFailure: true` no login; na hospedagem (Render) será preciso
  configurar forwarded headers (Etapa 10); sem e-mail, a redefinição de senha será feita por um administrador (Etapa 8).
  Valores ajustáveis, com novo registro.

## D-019 — Papéis e primeiro administrador criados na inicialização (bootstrap por configuração externa)

- **Data/etapa:** 03/11/2026 — Etapa 3 (Passo 3.7). **Estado:** Fixada; implementada e confirmada por relato do
  responsável em 04/11/2026.
- **Contexto:** o prompt proíbe senha administrativa fixa no código ou no repositório e exige um procedimento
  documentado para ambiente local e produção.
- **Alternativas consideradas:** (A) criação na inicialização a partir de configuração externa; (B) comando separado
  executado uma vez, com senha digitada no terminal (exige terminal no servidor; disponibilidade no plano gratuito do
  Render a confirmar na Etapa 10).
- **Decisão:** opção A. Na inicialização (`IdentityBootstrap.RunAsync`, chamado logo depois de `Build()`), a aplicação
  cria os papéis `Admin` e `Operator` se não existirem. **Somente se não existir nenhum usuário no papel `Admin`**, e se
  `Bootstrap:AdminUserName` e `Bootstrap:AdminPassword` estiverem definidos, cria o administrador inicial. A senha nunca
  é registrada em log. A falha ao criar o administrador não derruba a aplicação; a falha ao criar os papéis derruba.
- **Autorização:** por **papéis** (`RoleManager`, `[Authorize(Roles = ...)]`), não por claims. `Admin` **não** recebe
  também o papel `Operator`; páginas operacionais usam `Roles.OperatorOrAdmin`.
- **Fontes de configuração:** lidas via `IConfiguration` de fontes **fora do repositório**: User Secrets em
  desenvolvimento; variáveis de ambiente (`Bootstrap__AdminUserName`, `Bootstrap__AdminPassword`) em produção, removidas
  após o primeiro acesso. Nunca em `appsettings*.json`, que é versionado.
- **Motivo:** não exige acesso a terminal no servidor e não coloca credenciais no repositório.
- **Consequências:** enquanto a variável com a senha existir no ambiente, ela fica visível a quem tem acesso ao painel;
  **deve ser removida após o primeiro acesso**. Exige que as migrações já estejam aplicadas antes da inicialização (num
  banco vazio a inicialização falha) e roda em qualquer inicialização do host, inclusive em testes de integração
  (considerar na Etapa 9). A política de "último administrador" será definida na Etapa 8.
- **Escolha do responsável (04/11/2026):** no ambiente local, a senha do administrador foi mantida no User Secrets
  (texto puro na máquina local, fora do repositório). Em qualquer ambiente acessível pela rede, usar senha nova.

## D-020 — Cadastro de encomendas: modelo, ViewModel, limites e fluxo

- **Data/etapa:** até 08/11/2026 — Etapa 4 (Passos 4.1 a 4.4). **Estado:** Fixada; implementada e confirmada por relato
  do responsável (sem a saída colada dos comandos).
- **Contexto:** o D-015 adiou `Carrier`, `TrackingCode`, `Description` e `ReceivedByUserId` para a Etapa 4. O prompt
  (§6.1) lista os campos, mas **não define tamanhos**: os limites abaixo são escolhas desta etapa, aprovadas no Passo 4.1.
- **Campos e limites:**

  | Campo | Tipo | Obrigatório | Limite | Quem preenche |
  | --- | --- | --- | --- | --- |
  | `Apartment` | `string` | Sim | 20 | Formulário |
  | `RecipientName` | `string` | Sim | 200 | Formulário |
  | `Carrier` | `string?` | Não | 100 | Formulário (texto livre, sem lista fixa) |
  | `TrackingCode` | `string?` | Não | 50 | Formulário (sem unicidade) |
  | `Description` | `string?` | Não | 200 | Formulário |
  | `ReceivedAtUtc` | `DateTime` | Sim | — | Servidor (`DateTime.UtcNow`) |
  | `ReceivedByUserId` | `string` | Sim | FK para `AspNetUsers.Id` | Servidor (claim `NameIdentifier`) |
  | `Status` | enum | Sim | — | Servidor (`Pending`) |

- **Decisões de desenho:**
  1. **ViewModel separado** (`CreatePackageViewModel`) com só os 5 campos do formulário; `ReceivedByUserId`,
     `ReceivedAtUtc` e `Status` são definidos pelo servidor (proteção contra *overposting*, prompt §8). O ViewModel é um
     `record` (preferência do responsável). **Regra:** se o record for posicional, os atributos de validação ficam nos
     **parâmetros do construtor**, nunca em `[property: ...]` (o MVC lança `InvalidOperationException`). Fontes: issue
     do repositório `dotnet/core`, documentação de pacote e discussão de comunidade; a página oficial não foi aberta.
  2. **FK `ReceivedByUserId` com `DeleteBehavior.Restrict`.** O padrão do EF para relacionamento obrigatório é `Cascade`,
     que apagaria as encomendas de um usuário excluído. Sem propriedade de navegação por enquanto (acrescentar quando uma
     tela precisar mostrar "registrado por"; não altera o esquema). O índice da FK é criado por convenção
     (`ix_packages_received_by_user_id`).
  3. **Limites repetidos, sem constantes compartilhadas.** Uma classe `PackageLimits` foi proposta e **descartada pelo
     responsável**. Os números aparecem no ViewModel e no `OnModelCreating`. **Risco:** divergência entre os dois (o
     formulário aceita um texto que o banco recusa, resultando em erro 500). Mitigação planejada: teste que compara os
     limites do ViewModel com as colunas (D-021).
  4. **Normalização no servidor:** `Trim()` nos textos; campo opcional em branco vira `NULL` (`NullIfBlank`). Espaços
     internos não são colapsados e maiúsculas/minúsculas não são alteradas. Sem validação de formato do apartamento.
  5. **Campos do servidor:** `ReceivedAtUtc = DateTime.UtcNow`, `Status = Pending`, `ReceivedByUserId` lido de
     `User.FindFirstValue(ClaimTypes.NameIdentifier)`, com `throw` se a claim faltar.
  6. **Fluxo:** `GET Create` e `POST Create` (`[ValidateAntiForgeryToken]`), Post/Redirect/Get com `TempData["Success"]`.
     Sem listagem, o POST redireciona ao próprio formulário. `Index` fica reservado à listagem (Etapa 5). `Add`
     síncrono e `SaveChangesAsync` assíncrono. `AppDbContext` injetado direto no controller, sem service nem repositório.
  7. **Privacidade:** texto de ajuda no campo `Description` pedindo para não registrar dados pessoais ou sensíveis além
     do necessário.
  8. **Menu** (`_Layout.cshtml`): "Início", "Registrar encomenda" e "Privacidade", visíveis só para `Operator` ou `Admin`
     (`User.IsInRole(Roles.*)`). É apenas conforto de interface; a proteção é o `[Authorize]` do controller. Textos em
     pt-BR. A página `Privacy` do template continua com o texto original em inglês.
- **Alternativas rejeitadas:** entidade `Package` direto no formulário; `Cascade` na FK; classe `PackageLimits`; campo
  opcional gravado como `""`.
- **Consequências:** limites duplicados exigem atenção ao alterar; um service para as regras de entrega e cancelamento
  será avaliado entre as Etapas 6 e 7 (classe concreta registrada no DI, sem interface, salvo necessidade concreta).

## D-021 — Testes automatizados da Etapa 4 adiados

- **Data/etapa:** 08/11/2026 — Etapa 4 (Passo 4.5). **Estado:** Fixada (decisão do responsável); **pendência aberta**.
- **Contexto:** o prompt (§12 e §15) prevê testes a cada etapa. Para a Etapa 4 foram propostos testes do ViewModel, do
  controller e da gravação no banco.
- **O que foi proposto/fornecido:**
  - Testes do ViewModel (19 casos). Rodados em 08/11/2026 (saída colada): **7 passaram e 12 falharam**, porque o
    `Validator.TryValidateObject` só lê atributos de **propriedades**, e o ViewModel tinha virado record posicional com os
    atributos nos parâmetros do construtor.
  - Infraestrutura com `Testcontainers.PostgreSql` **4.16.0**, imagem `postgres:18-alpine` (o PostgreSQL de
    desenvolvimento é **18.6**) e `NSubstitute` **6.2.0**, com `[SetUpFixture]` e limpeza entre testes. **Sem resultado
    de execução informado.**
- **Decisão do responsável:** parar os testes por ora e **remover o que havia**, por considerar a abordagem complexa
  demais para o porte do sistema. Possibilidade levantada para a retomada: banco em memória do EF Core.
- **Ressalvas para a retomada (não verificadas na documentação atual):** o provedor InMemory do EF Core não aplica
  chaves estrangeiras nem limites de tamanho e não executa as migrações. Servem para regras de negócio puras, mas deixam
  sem cobertura automática a FK `Restrict`, os `varchar(n)` e as próprias migrações (que já tiveram um desvio real na
  Etapa 4: a primeira geração saiu com `Cascade` e sem limites). O prompt desaconselha SQLite como substituto do
  PostgreSQL quando as diferenças importam.
- **Plano mínimo sugerido para a retomada (9 testes):**
  1. o ViewModel expõe só os 5 campos do formulário;
  2. `[Authorize(Roles = Roles.OperatorOrAdmin)]` no controller;
  3. `[ValidateAntiForgeryToken]` no POST;
  4. modelo inválido devolve a view e não grava;
  5. cadastro válido grava com `Pending`, usuário da claim, `ReceivedAtUtc` na janela e redirect com mensagem;
  6. `Trim` e opcional em branco vira `NULL`;
  7. sem claim de Id lança exceção e não grava;
  8. limites do ViewModel batem com as colunas;
  9. excluir usuário com encomendas é recusado (FK `Restrict`).
  Os testes que apenas repetem o que as data annotations já garantem foram descartados de propósito.
- **Lições registradas:** NUnit 5.0.0 (lançado em 27/09/2026) exige `await` em `Assert.ThrowsAsync`,
  `CatchAsync` e `DoesNotThrowAsync`; o `WebApplicationFactory` com o `IdentityBootstrap` precisa de tratamento (Etapa
  9); `[SetUpFixture]` vale para o namespace onde está e os filhos.
- **Consequências:** a Etapa 4 termina **sem testes automatizados**; o fluxo foi verificado manualmente. **Sugestão:**
  retomar no início da Etapa 6, quando as regras de transição de estado tornam os testes de regra de negócio mais
  valiosos, e **antes** da Etapa 9 de qualquer forma.

## D-022 — Dropdown de apartamentos (melhoria planejada)

- **Data/etapa:** 08/11/2026 — pós-Etapa 4. **Estado:** **Fixada** (aprovada pelo responsável em 08/11/2026);
  **implementada em 09/11/2026**, por relato (ver "Revisões").
- **Contexto:** o condomínio tem estrutura fixa, informada pelo responsável: andares 2 a 15, finais 01 a 06 (de `201`
  a `206` até `1501` a `1506`), mais **uma** cobertura. São **85 opções** (84 regulares + 1). _(Corrigido em 08/11/2026:
  a primeira versão dizia andares 10 a 15 e 37 opções; ver "Revisões".)_ Hoje `Apartment` é texto livre de até 20
  caracteres.
- **Proposta (alternativa A):** lista gerada **no código** (andares e finais, mais a cobertura), usada para montar o
  dropdown **e para validar no servidor**. A coluna `apartment` continua `varchar(20)`, **sem migração**; registros
  antigos continuam válidos, pois não há FK para a lista. Valores gravados: `201` a `1506` (3 ou 4 dígitos) e `Cobertura` (rótulo
  **aprovado** pelo responsável em 08/11/2026).
- **Alternativa B (não proposta agora):** tabela `units` no banco com tela de administração. É funcionalidade nova
  (entidade, migração, tela, auditoria) e exigiria aprovação de mudança de escopo.
- **Motivo:** menos digitação e menos erro; o dropdown sozinho **não é validação** (a requisição pode ser montada à
  mão), por isso a checagem no servidor é obrigatória.
- **Consequências:** a lista amarra o sistema a este prédio (para outro condomínio, vira configuração ou dado). Pode ser
  reaproveitada no filtro por apartamento da Etapa 5. Com 85 opções, o `<select>` é mais longo do
  que se previu; alternativa de interface se ficar lento na portaria: `<input>` com `<datalist>`, com a mesma checagem
  no servidor. **Atenção à ordenação:** como `Apartment` é texto, uma ordenação alfabética no SQL põe `1001` antes de
  `201`; no dropdown a ordem é a da lista (por andar), mas na listagem da Etapa 5 isso precisa ser tratado.
- **Dado de teste:** a encomenda fictícia cadastrada nos testes manuais (apartamento `101`, por exemplo) não existe na
  lista e pode ser apagada do banco de desenvolvimento.

---

## D-023 — Renomeação de `Package` para `Delivery`

- **Data/etapa:** 09/11/2026 — entre as Etapas 4 e 5. **Estado:** **Fixada** (decisão do responsável).
- **Contexto:** durante a implementação do D-022, o código novo e alterado não aparecia no `git status`. O responsável
  descobriu que as pastas chamadas `Packages` estavam sendo **ignoradas pelo Git** por uma regra do `.gitignore`
  (modelos de `.gitignore` para .NET costumam ignorar pastas `packages`, pensadas para o NuGet antigo; a regra exata não
  foi conferida: um `grep` pelo nome não a mostrou).
- **Decisão:** renomear o conceito de código `Package`/`Packages` para `Delivery`/`Deliveries` (namespaces, modelo,
  ViewModel, controller e pastas de views). Permanecem como estão: o nome da solução e do projeto `CondoPackages` (D-003),
  o banco `condopackages_dev` e os nomes de migrações já criadas (por exemplo, `AddPackageRegistrationFields`).
- **Alternativas:** (a) manter `Package` e corrigir o `.gitignore` com uma exceção; (b) `Parcel`. O assistente apontou
  que `Delivery` também significa a ação de entregar e pode soar redundante com o status "entregue" da Etapa 6.
  O responsável escolheu `Delivery`.
- **Consequências (riscos aceitos):** `Delivery` é ambíguo (entrega da transportadora x encomenda guardada na portaria);
  vigiar a nomenclatura na Etapa 6, quando entrar o status de entrega ao morador. A regra do `.gitignore` continua
  valendo e ignoraria qualquer nova pasta `Packages`. Documentos anteriores a esta decisão usam os nomes antigos.
- **Mapeamento de nomes:**

| Antes | Depois |
| --- | --- |
| `Package` | `Delivery` |
| `PackageStatus` | `DeliveryStatus` _(confirmado em 09/11/2026)_ |
| `CreatePackageViewModel` | `CreateDeliveryViewModel` |
| `PackagesController` | `DeliveriesController` |
| `Models/Packages/` e namespace `CondoPackages.Web.Models.Packages` | `Models/Deliveries/` e `...Models.Deliveries` |
| `Views/Packages/` | `Views/Deliveries/` |
| rota `/Packages/Create` | `/Deliveries/Create` |
| tabela `packages` | ~~continua `packages`~~ → **`deliveries`** (migração de 10/11/2026; **corrigido em 12/11/2026**, ver "Correção do D-023") |
| `DbSet<Delivery> Packages` | `DbSet<Delivery> Deliveries`, com ~~`ToTable("packages")`~~ `ToTable("deliveries")` (**corrigido em 12/11/2026**) _(09/11/2026; `has-pending-model-changes` sem pendências, por relato)_ |
| migração de renomeação | ~~não houve~~ → **`20261110223256_RenamePackagesTableToDeliveries`** (**corrigido em 12/11/2026**) |

- _(Superado em 12/11/2026: a tabela é `deliveries`; em SQL manual, usar `deliveries`. Ver "Correção do D-023".)_
  **Consequência do nome da tabela (texto original):** a entidade é `Delivery`, mas a tabela no banco segue `packages` (e as colunas e
  índices existentes mantêm os nomes). Em SQL manual, usar `packages`; ver no `AppDbContext` como o mapeamento está
  configurado.
- **Verificação:** `dotnet build` com a saída colada em 09/11/2026 (projetos Web e Tests compilam). O restante foi
  informado por relato do responsável ("zero problemas"): `has-pending-model-changes`, consulta às tabelas e testes
  manuais, **sem saída colada**.
- **Lições:** um `git status` vazio **não** prova que nada mudou: arquivos ignorados não aparecem (conferir com
  `git status --ignored` ou `git check-ignore -v <arquivo>`). O editor do Rider mostra normalmente arquivos ignorados
  pelo Git, então o editor não avisa do problema.

---

## D-024 — Listagem de encomendas (Etapa 5)

- **Data/etapa:** 09/11/2026 — Etapa 5. **Estado:** **Fixada** em 12/11/2026 (itens 3 a 7 aprovados pelo responsável; ver
  "Revisão do D-024" nas revisões). _Estado anterior: Proposta._
- **Contexto:** o PROMPT prevê listagem de encomendas pendentes, pesquisa por apartamento e nome do destinatário,
  filtros por status e período e paginação no banco.
- **Decisões:**
  1. _(do responsável, 09/11/2026)_ A listagem mostra **todos os status** por padrão, com **filtro por status**. A
     "listagem de pendentes" do PROMPT passa a ser obtida pelo filtro.
  2. _(do responsável)_ Paginação por offset com o tipo `PagedResponseOffset<T>`; o `Skip` é `(página - 1) * tamanho`
     (o exemplo original usava `/`, o que devolvia sempre os mesmos registros).
  3. _(proposta)_ Ordem: `ReceivedAtUtc` decrescente e `Id` decrescente como desempate (ordem estável entre páginas).
  4. _(proposta, valor assumido)_ Tamanho da página **fixo no servidor: 20**; não é parâmetro da URL.
  5. _(proposta)_ Filtros por **GET** na query string (`search`, `status`, `from`, `to`, `page`): F5 seguro, botão
     "voltar" e link compartilhável. Valor inválido vira "sem filtro"; `page` menor que 1 vira 1.
  6. _(proposta)_ A consulta usa projeção (`Select`) para `DeliveryListItem`, sem carregar a entidade e **sem
     `Description`** (privacidade, D-020).
  7. _(proposta)_ Rótulos em português definidos num só lugar (`DeliveryStatusExtensions.ToLabel`): Pendente,
     Entregue, Cancelada.
  8. _(do responsável, 09/11/2026)_ Convenção de tipos: os de **saída** são `record` com propriedades `init` e
     `required`, sem valores padrão que escondam um campo esquecido (`DeliveryListItem`, `DeliveryListViewModel`); o
     `CreateDeliveryViewModel` (entrada) segue positional (D-020); o filtro GET (`DeliveryListFilter`) é uma **classe**
     com `set`, por decisão do responsável.
- **Pontos em aberto:** pesquisa em um campo único ou em dois (apartamento e destinatário); fuso horário no filtro de
  período (`ReceivedAtUtc` é UTC e os usuários estão no Brasil); ordenação por apartamento, se houver (ver nota do
  D-022: `length` e depois texto); índices, a decidir com `EXPLAIN`.
- **Alternativas:** paginação por cursor (keyset), descartada por ora: o offset é o padrão do responsável e o volume
  esperado é baixo.
- **Verificação (Passo 3):** `dotnet build` OK (saída colada em 09/11/2026). Os tipos compilam e o binding da query string foi testado num app MVC mínimo (.NET 10):
  `status` inválido e `page=abc` mantêm os valores padrão (e marcam o `ModelState` como inválido); `status=delivered`
  (minúsculo) é aceito; `DateOnly` é aceito; **`page=-5` é aceito como -5**, por isso o controller precisa normalizar.
- **Verificação (Passo 4, 10/11/2026, por relato):** a `Index` (paginação no banco, `Skip((página - 1) * 20)`) e a view
  mínima funcionam com 45 registros de teste, depois de dois problemas resolvidos: (1) a migração vazia (ver "Correção da
  migração"); (2) a guarda do construtor do `PagedResponseOffset` validava a propriedade `PageNumber` em vez do parâmetro
  `pageNumber`, o que lançava exceção em qualquer página. A saída do SQL no console **não** foi informada. O link
  "Encomendas" no menu foi entregue em 10/11/2026. **O D-024 continua Proposta** (itens 3 a 7 sem aprovação).

---

## D-025 — Entrega e cancelamento (Etapa 6): regras, modelo, concorrência e testes

- **Data/etapa:** 15/11/2026 — Etapa 6, passo 6.1. **Estado:** Fixada (decisões do responsável, itens (a) a (g)).
- **Contexto operacional (informado pelo responsável):** há **um porteiro por vez** na torre, e cada porteiro faz
  logout ao fechar o turno. O único risco concreto de concorrência é o **duplo clique** (ou reenvio) do botão. O sistema
  é simples e as soluções devem ser proporcionais a isso. Cada porteiro continua precisando de **conta própria**, para o
  rastro de quem entregou e cancelou fazer sentido (Etapa 8).

### (a) Transições de estado

| De \ Para | `Delivered` | `Cancelled` |
| --- | --- | --- |
| `Pending` | permitida (entrega) | permitida (cancelamento) |
| `Delivered` | — | **proibida** |
| `Cancelled` | proibida | — |

- `Delivered` e `Cancelled` são **estados finais** para `Operator` e `Admin` (regra inicial do PROMPT, seção 8).
- Reabrir uma encomenda cancelada fica **fora do MVP**; se o cancelamento foi engano, registra-se uma encomenda nova.
- Consequência assumida: uma entrega marcada por engano **não tem correção pela interface**. A correção seria por SQL
  direto no banco, que a auditoria da Etapa 7 não registraria. Mitigação: confirmação antes de entregar (passo 6.5), com
  apartamento e destinatário na tela. Ver a pendência de negócio abaixo.

### (b) Quem entrega e cancela

- `Operator` e `Admin`, **sem restrição por autor** do registro (um operador pode cancelar o que outro registrou).
- A autorização já vem do `[Authorize(Roles = Roles.OperatorOrAdmin)]` na **classe** `DeliveriesController`; as novas
  actions herdam a proteção no servidor.
- Os controles são a justificativa obrigatória e o registro de quem cancelou, quando e por quê.

### (c) Colunas novas na `Delivery`

Seis colunas **anuláveis** na própria tabela `deliveries`, sem propriedades de navegação:

| Propriedade | Tipo | Observação |
| --- | --- | --- |
| `DeliveredAtUtc` | `DateTime?` | definida no servidor |
| `DeliveredByUserId` | `string?` | FK para `AspNetUsers`, `Restrict` (como `ReceivedByUserId`) |
| `CollectedByName` | `string?` | quem retirou; máx. **200** |
| `CancelledAtUtc` | `DateTime?` | definida no servidor |
| `CancelledByUserId` | `string?` | FK para `AspNetUsers`, `Restrict` |
| `CancellationReason` | `string?` | justificativa; máx. **500** |

- Todas anuláveis: sem `defaultValue` na migração e sem tratamento das linhas existentes.
- A auditoria da Etapa 7 é **complementar**: o estado fica visível no próprio registro.
- **`CHECK` constraints: não adicionadas** (decidido no 6.2). A coerência entre `Status` e os campos é garantida pelos
  métodos `Try...` e pelos testes.
- **FKs de usuário sem limite explícito:** `ReceivedByUserId`, `DeliveredByUserId` e `CancelledByUserId` ficam `text`,
  como o `AspNetUsers.Id` do Identity (decisão do responsável em 15/11/2026). O aviso do Rider "Possible performance
  issues caused by unlimited string length" é uma inspeção da IDE, escrita com o SQL Server em mente; no PostgreSQL
  `text` e `varchar(n)` têm o mesmo desempenho. O valor real é um GUID em texto (36 caracteres).

### (d) Token de concorrência (versão enxuta)

- Propriedade `uint Version` com o atributo **`[Timestamp]`** na entidade, que o provedor Npgsql mapeia para a coluna de
  sistema **`xmin`** (documentação oficial do Npgsql, `npgsql.org/efcore/modeling/concurrency.html`, consultada em
  15/11/2026). **Não usar `IsRowVersion()` em fluent:** no 6.2 ele gerou uma coluna real
  `version bigint NOT NULL DEFAULT 0`, que o banco nunca atualiza (token inútil, sem nenhum aviso). O atributo
  `[Timestamp]` gerou o mapeamento correto.
- Existe **só para o duplo clique**: sem retry automático e sem campo oculto com a versão na tela. A tela desatualizada
  já é coberta pela regra de estado (a).
- `DbUpdateConcurrencyException` e a recusa pela regra de estado mostram a **mesma mensagem** e atualizam a lista:
  _"Esta encomenda já foi alterada (por outro envio, outra aba ou outro usuário). A lista foi atualizada; confira o
  status atual antes de tentar novamente."_
- **Verificado no 6.2 (15/11/2026):** o `migrations script` não tem coluna `version` nem `xmin`; o snapshot mapeia
  `Version` com `HasColumnName("xmin")`, `HasColumnType("xid")`, `IsConcurrencyToken()` e
  `ValueGeneratedOnAddOrUpdate()`; `information_schema.columns` não tem coluna `version` e `SELECT xmin FROM deliveries`
  devolve valor (800 no registro existente). O relato de bug `npgsql/efcore.pg` issue 3854 (`AddColumn` de `xmin`,
  versão 10.0.1) não se repetiu com a 10.0.3. A confirmação definitiva é o `UPDATE ... WHERE xmin = ...` gerado pelo EF
  no 6.3. O ramo do `DbUpdateConcurrencyException` não terá teste automático nem manual simples (simultaneidade real).

### (e) Onde ficam as regras

- Dois métodos na **própria `Delivery`**, sem `DeliveryService` e sem interface: `TryMarkAsDelivered(...)` e
  `TryCancel(...)`. Cada um confere `Status == Pending`; se for, preenche os campos e devolve `true`; se não for,
  **não altera nada** e devolve `false`.
- Assinaturas propostas (a fixar no 6.2/6.3): `bool TryMarkAsDelivered(string collectedByName, string userId, DateTime
  nowUtc)` e `bool TryCancel(string reason, string userId, DateTime nowUtc)`. O horário e o usuário entram como
  **parâmetros**, o que torna a regra testável sem relógio.
- Os `set` públicos da `Delivery` **não** são trocados por privados (o `Create` usa inicializador de objeto). A regra
  depende da disciplina de usar os métodos, e os testes a protegem.
- **Etapa 7:** a auditoria entra salvando o `AuditEvent` no mesmo `DbContext`, num único `SaveChanges`. Reavaliar um
  `DeliveryService` lá, só se a Etapa 7 pedir mais do que isso.

### (f) Testes

- Só **testes unitários** de NUnit sobre os dois métodos, em `CondoPackages.Tests/DeliveryTransitionsTests.cs`, estilo
  AAA e `Should_ExpectedBehavior_When_StateUnderTest`. **Sem pacote novo**, sem Testcontainers e sem InMemory.
  1. `Should_MarkAsDelivered_When_Pending`
  2. `Should_RefuseDelivery_When_NotPending` (parametrizado: `Delivered` e `Cancelled`; nada muda)
  3. `Should_Cancel_When_Pending`
  4. `Should_RefuseCancellation_When_NotPending` (parametrizado: `Delivered` e `Cancelled`; nada muda)
- **Fora da automação:** obrigatoriedade de nome e justificativa (validação do ViewModel, verificada no navegador),
  fluxo do controller, gravação e FKs (teste manual no 6.6 e `information_schema`) e o duplo clique.
- Os 9 testes planejados no D-021 continuam **adiados**, com revisão antes da Etapa 9.

### (g) Limites e validação

- `CollectedByName`: **200**; `CancellationReason`: **500**. Ambos são escolhas de desenho, sem regra de negócio por
  trás (como no D-015). O limite não afeta o desempenho no PostgreSQL; aumentar depois é uma migração simples, e diminuir
  pode falhar se já houver texto maior.
- Obrigatórios nas suas operações (`Required`, que recusa texto só com espaços), `Trim` antes de gravar e **sem tamanho
  mínimo**.
- Limites **duplicados** no ViewModel e no `OnModelCreating` (como no D-020).
- ViewModels de entrega e de cancelamento como **records posicionais**, com os atributos nos parâmetros
  (`[param: ...]`), nunca em `[property: ...]`.
- Aviso de privacidade nos formulários: não registrar documento (CPF, RG) no nome de quem retirou nem dados pessoais
  desnecessários na justificativa.

### Divergências encontradas entre documentos e código (15/11/2026, a resolver; não bloqueiam o 6.1)

1. `DeliveriesController.cs` anexado estava **desatualizado** (`CreatePackageViewModel` e `AddRange`); o `grep` do
   disco mostra `CreateDeliveryViewModel` nas linhas 62 e 66. Falta confirmar `Add` × `AddRange` no disco.
2. `Create.cshtml` anexado sem `<label>` e sem `<span asp-validation-for>` do apartamento (o passo 5.2 diz que foram
   restaurados).
3. `Index.cshtml` anexado mostra "Recebida em (UTC)" sem `CondominiumTime.ToLocal`, e os **textos dos estados vazios
   estão trocados**; "Nenhuma encomenda registrada ainda" não existe. `max="200"` no campo de busca deveria ser
   `maxlength`.
4. `CondoPackages.Tests.csproj`: **sem** `NSubstitute` e **sem** `Testcontainers.PostgreSql` (o HANDOFF diz "já
   listado"); `Microsoft.NET.Test.Sdk` 18.12.0 (documentado: 18.11.0).
5. `CondoPackages.Web.csproj`: Identity e EF Design em `[10.0.15]`, Npgsql em `[10.0.3]` (documentado: os três em
   `[10.0.3]`); `dotnet-ef` global 10.0.14 (pode gerar aviso de versão).
6. `Program.cs` não chama `UseAuthentication()` (o `ROADMAP`, passo 3.2, diz que chama). Hipótese: o `WebApplication`
   a insere sozinho; recomendado chamá-la de forma explícita antes de `UseAuthorization()`.
7. Migração `AddPackageRegistrationFields` com carimbo `20261110220758`, enquanto os documentos situam a refação e a
   revisão em 09/11. Possível regeneração depois da revisão; conferir com `dotnet ef migrations script`.
8. `PROGRESS.md` (histórico da Etapa 4) ainda diz 37 opções de apartamento; o correto é 85.

### Pendência de negócio (adicionar a "Decisões pendentes")

- **Como corrigir uma entrega registrada por engano**, já que `Delivered` é estado final e não há caminho pela
  interface. A decidir com o responsável pelo condomínio (candidata: operação administrativa excepcional, exclusiva do
  `Admin`, com justificativa e auditoria, na Etapa 8 ou 9).

### Consequências

- O passo 6.2 acrescentou as seis colunas e a `Version` ao modelo. A migração `AddDeliveryAndCancellationFields`
  (`20261115131647`) foi revisada com `migrations script` e aplicada (15/11/2026).
- O passo 6.3 usa `TryMarkAsDelivered`, o 6.4 usa `TryCancel`, e o 6.5 acrescenta os botões, a confirmação e o bloqueio
  de duplo envio.

### Adendo ao D-025 — implementação do 6.3 (entrega), 17/11/2026 (registrado em 20/11/2026)

- **Divisão em dois passos:** 6.3a (tela de confirmação, `GET Deliver`) e 6.3b (`POST Deliver` e mensagens na listagem),
  para conferir a tela antes de gravar. Confirmados por relato; o log do console foi colado.
- **Nomes:** actions são verbos (`Deliver`; no 6.4, `Cancel`) e entidades são substantivos (`Delivery`). O ViewModel de
  entrada segue o mesmo critério (`DeliverViewModel`, depois `CancelViewModel`).
- **ViewModel de entrada mínimo:** `DeliverViewModel` só tem `CollectedByName` (obrigatório, 200, atributos em
  `[param: ...]`). Apartamento e destinatário não fazem parte dele: o formulário não os envia, e o servidor sempre os relê
  do banco; chegam à view por `ViewData` (`SetDeliverySummary`).
- **Consultas:** o `GET` usa `Where` + `Select` + `AsNoTracking` (três colunas, só leitura); o `POST` usa `FindAsync`
  (entidade completa e rastreada, para chamar `TryMarkAsDelivered` e salvar). O token `xmin` vale nos dois casos de
  escrita porque o EF guarda o valor lido.
- **Fluxo do `POST`:** valida o ViewModel; define usuário (claim `NameIdentifier`) e horário (`DateTime.UtcNow`) no
  servidor; aplica `Trim` ao nome **antes** de chamar `TryMarkAsDelivered`, que grava o valor como recebe; `false` do
  método (regra de estado) e `DbUpdateConcurrencyException` mostram a mesma `ConflictMessage` e redirecionam ao `Index`;
  sucesso grava `TempData["Success"]`. Sempre redireciona (Post/Redirect/Get).
- **Mensagens:** o `Index` exibe `TempData["Success"]` (verde) e `TempData["Error"]` (vermelho).
- **Verificação:** o log do console mostra `UPDATE deliveries SET collected_by_name, delivered_at_utc,
  delivered_by_user_id, status WHERE id = @p4 AND xmin = @p5 RETURNING xmin`, a confirmação definitiva do item (d).
- **Em aberto:** a listagem ainda não mostra quem retirou nem o funcionário que registrou ou entregou (ver as decisões
  pendentes). O ramo do `DbUpdateConcurrencyException` continua sem teste (simultaneidade real).
- **Divergências do D-025 (lista de 15/11/2026):** o estado atualizado fica em `PROGRESS.md` e no `HANDOFF.md`, seção 10.

### Adendo ao D-025 — implementação do 6.4 e do 6.5a/6.5b (cancelamento, botões e duplo envio), 20/11/2026

- **6.4 Cancelamento:** `CancelViewModel` só com `CancellationReason` (obrigatória, 500, `[param: ...]`); `GET Cancel` e
  `POST Cancel` no mesmo molde da entrega: `FindAsync`, `Trim` antes de `TryCancel`, `false` e
  `DbUpdateConcurrencyException` com a mesma `ConflictMessage`, `TempData` e redirect. Nada é apagado. A tela avisa que o
  cancelamento é definitivo e pede para não registrar documento nem dados pessoais desnecessários.
- **Duplicação mantida de propósito:** `Deliver` e `Cancel` repetem o fluxo (duas ocorrências). Reavaliar no 6.6, depois
  dos testes, em vez de abstrair cedo.
- **6.5a Botões na listagem:** "Entregar" e "Cancelar" são **links GET** para as telas de confirmação, só nas linhas
  `Pending`, com `aria-label` contendo o apartamento. A confirmação exigida pelo plano é a própria tela (e o `POST` com
  token antifalsificação). Esconder o botão é conveniência; a proteção é o servidor (`Try...` e `xmin`).
- **6.5b Duplo envio:** atributo `data-prevent-double-submit` nos formulários que alteram dados e um trecho em
  `wwwroot/js/site.js`, escrito em **jQuery** (o template já o carrega por causa da validação). O botão só é desabilitado
  depois que a validação do navegador passa, e é reabilitado ao restaurar a página pelo Voltar (`pageshow`). É uma
  melhoria de experiência, **não** substitui o servidor. No `Create`, por ser inserção, é a única proteção contra clique
  duplo.
- **Chave de idempotência — considerada e adiada:** resolveria o `Create` (a única inserção; um registro legítimo
  idêntico não pode ser barrado por unicidade de campos) e o caso de mostrar "sucesso" de novo numa repetição de
  entrega/cancelamento. Custo: coluna nova com índice único (migração revisada), GUID gerado no `GET`, tratamento da
  repetição no `POST`. Decisão do responsável: manter o `site.js`. Reavaliar na Etapa 9 se houver duplicidade real,
  **só para o `Create`**.
- **Cartão de apartamento e destinatário:** o desalinhamento visto no 6.4a veio de um valor de coluna trocado no `dt`/`dd`
  pelo próprio responsável, já corrigido; não havia relação com o tema (`flatly.min.css`).
- **Em aberto:** 6.5d (o que mostrar de quem retirou na listagem) e as divergências das views (6.5c, em `PROGRESS.md`).

### Adendo ao D-025 — implementação do 6.5c e do 6.5d e escolha do 6.5d (21/11/2026)

- **6.5c, em cinco passos pequenos (por relato):** o código passou a seguir o D-024. (1) A data da listagem é convertida
  por `CondominiumTime.ToLocal` na view, com o cabeçalho "Recebida em (Brasília)" (item 11); o `DeliveryListItem` continua
  com o valor em UTC, pois exibir é assunto da tela. (2) Estados vazios distintos (item 13): "Nenhuma encomenda registrada
  ainda" sem filtros; "Nenhuma encomenda encontrada com esses filtros" com o link "Limpar filtros" dentro do alerta.
  (3) `maxlength="200"` no campo de busca (o `max` anterior não limitava texto) e `filter.Search = NullIfBlank(filter.Search)`
  no início da `Index`, reaproveitando o helper do cadastro (item 9: "só `Trim`"). (4) **Acréscimo ao plano:** as datas dos
  filtros e dos links da paginação passam a `yyyy-MM-dd`, o único formato aceito no `value` de `<input type="date">`; o
  que a pessoa vê e digita continua a depender do idioma do navegador (os dos porteiros estarão em pt-BR). (5) `Create.cshtml`:
  o `<select>` do apartamento ganhou `div.mb-3`, `<label>` e `<span asp-validation-for>`.
- **Achado de segurança:** o `POST Deliver` estava sem `[ValidateAntiForgeryToken]`, embora o adendo do 6.5a dissesse que
  os `POST` tinham o token. Corrigido (o atributo havia sido removido sem querer); agora `Create`, `Deliver` e `Cancel`
  seguem o mesmo molde.
- **6.5d (decisão do responsável e implementação por relato, 21/11/2026):** a listagem mostra só **quem retirou** (`CollectedByName`), em uma coluna,
  sem join com `AspNetUsers`. Motivo: hoje só existe o administrador, então o funcionário seria sempre o mesmo nome; passa
  a valer a pena quando cada porteiro tiver conta própria (Etapas 7 e 8). Alternativas descartadas por ora: mostrar o
  funcionário, mostrar os dois, não mostrar nada.
- **Verificação:** por relato ("deu bom", "corrigido"), sem saída do `build` nem prints. Colado: o `SELECT` dos registros
  cancelados 47 e 48 (colunas de cancelamento preenchidas e de entrega vazias).
- **Hipótese não testada:** valores de query string são lidos com cultura invariante, o que tornava ambíguo o formato
  `dd/MM/yyyy` nos links da paginação.
- **Nome do ViewModel da entrega (decisão do responsável, 21/11/2026):** `DeliveryViewModel`, o nome que o código já
  usava. O adendo do 6.3 (17/11/2026, acima) o chamava `DeliverViewModel` e fixava o critério "ação verbo, ViewModel de
  entrada com o mesmo verbo"; para este tipo o critério não vale, e o registro histórico foi mantido sem alteração. O
  `CancelViewModel` segue o critério. O nome do arquivo `.cs` foi presumido igual ao da classe, não confirmado.
- **Em aberto:** `GET Cancel` sem `AsNoTracking` e comentário truncado no `site.js` (6.6); `ARCHITECTURE.md` desatualizado.

### Adendo ao D-025 — fechamento do 6.6 e da Etapa 6 (22/11/2026)

- **Testes automatizados (6.6a):** os 4 métodos de `DeliveryTransitionsTests` (6 execuções) passaram em 22/11/2026
  (`total: 6, failed: 0, succeeded: 6`, saída colada). O teste de mutação opcional não foi informado.
- **Testes manuais (6.6b):** executados pelo responsável, **por relato** ("tudo certo" no banco), sem saídas coladas.
- **Acertos (6.6c, por relato):** `AsNoTracking` no `GET Cancel`; `POST Cancel` com a mesma mensagem de exceção e o mesmo
  `SetDeliverySummary(id, ...)` do `POST Deliver`; `;` final no `site.js`. O comentário simplificado do `site.js` é
  **proposital** (escolha do responsável).
- **Duplicação `Deliver`/`Cancel`: mantida.** As duas cópias tinham divergido em três detalhes (mensagem da exceção,
  argumento do resumo, `AsNoTracking`), o que mostra o custo de manter duas cópias; ainda assim a extração fica para a
  **Etapa 7**, porque a auditoria vai mexer exatamente nesse fluxo e refatorar duas vezes seria desperdício
  (recomendação do assistente, sem objeção do responsável). Relaciona-se ao D-026 (proposta).
- **Redação do item (g):** "atributos nos parâmetros (`[param: ...]`), nunca em `[property: ...]`" vale para atributos de
  **validação**. Os ViewModels usam `[property: Display]` para o rótulo, e isso está correto; o texto do item (g) fica como
  registro histórico.
- **Estado da Etapa 6:** concluída (confirmada pelo responsável em 23/11/2026). Pendências que não bloqueiam: sem log do `UPDATE` do cancelamento, sem teste do
  ramo de `DbUpdateConcurrencyException` (item d) e testes manuais sem saídas coladas.

## D-026 — Services com gatilho concreto e relógio injetado (**Proposta**)

- **Data/etapa:** 21/11/2026 — durante a Etapa 6 (6.6). **Estado:** **Proposta**, ainda **não aprovada** pelo responsável.
  Se aprovada, revisa a consequência do D-020 e o item (e) do D-025.
- **Contexto:** o D-020 deixou "um service para as regras de entrega e cancelamento" para avaliação; o D-025 (item e) o
  dispensou (regras na `Delivery`, sem `DeliveryService`) e mandou reavaliar na Etapa 7 "só se a auditoria pedir mais". O
  PROMPT proíbe camadas "por formalidade" e exige justificar qualquer padrão novo. Hoje as **regras** estão na entidade,
  mas a **orquestração** (carregar, tentar, `SaveChanges`, tratar concorrência, montar a mensagem) está duplicada em
  `Deliver` e `Cancel` no controller. A Etapa 7 exige auditoria na mesma transação; a Etapa 8 orquestra
  `UserManager`/`RoleManager`; o relatório (D-027) precisa de consulta e geração de arquivo.
- **Proposta:** adotar services **somente com gatilho concreto**: (1) **Etapa 7**, `DeliveryService`, absorvendo o fluxo
  duplicado de entrega e cancelamento e gravando o `AuditEvent` na mesma transação; (2) **Etapa 8**,
  `UserAdministrationService` (por exemplo `CreateOperatorAsync`); (3) `MonthlyDeliveryReportService` (D-027).
  **Convenções:** classe concreta, `AddScoped`, **sem interface** (salvo necessidade concreta); resultado tipado
  (`Success`, `NotFound`, `Conflict`) em vez de exceção no fluxo normal; controller fino (autorização, binding,
  `TempData`, redirect); as regras de estado continuam na `Delivery` (D-025, item e); pasta `Services/<Funcionalidade>/`.
- **Relógio:** os services recebem `TimeProvider` por injeção (`builder.Services.AddSingleton(TimeProvider.System)`) e
  repassam `clock.GetUtcNow().UtcDateTime` à entidade, que **continua recebendo `nowUtc` por parâmetro** (os 4 testes do
  D-025 seguem válidos). O `FakeTimeProvider` (`Microsoft.Extensions.TimeProvider.Testing`) só entra no projeto de testes
  quando existir o primeiro service que leia o relógio; hoje nenhuma classe testada o lê (o `NowUtc` estático dos testes é
  só um valor passado como argumento).
- **Alternativas rejeitadas (proposta):** manter tudo no controller (a duplicação cresce com a auditoria); interface e
  repositório para tudo (formalidade, contra o PROMPT).
- **Consequência para o 6.6c:** recomenda-se **não refatorar `Deliver`/`Cancel` agora** e deixar a duplicação para a Etapa 7,
  para não mexer duas vezes. É recomendação do assistente, a confirmar.
- **Em aberto:** aprovação do responsável.
- **Atualização (23/11/2026):** a parte da Etapa 7 foi decidida: **sem `DeliveryService` na Etapa 7**, com reavaliação ao
  fim do 7.5; o `TimeProvider` fica adiado até existir um service que leia o relógio. O `UserAdministrationService`
  (Etapa 8) e o `MonthlyDeliveryReportService` (D-027) seguem em aberto, e a proposta como um todo **continua não
  aprovada**. Ver a "Decisão sobre o D-026 na Etapa 7" nas revisões e o D-028.
- **Atualização (29/11/2026):** aprovada **somente** a parte da Etapa 8, `UserAdministrationService` (D-029, item 7 e
  adendo), como classe concreta, sem interface e sem `TimeProvider`. O restante do D-026 (inclusive o `TimeProvider`, o
  `DeliveryService` e a extração de `Deliver`/`Cancel`) e o D-027 seguem como **proposta não aprovada**.

## D-027 — Relatório mensal de entregas em `.xlsx` com ClosedXML (**Proposta**, mudança de escopo)

- **Data/etapa:** 21/11/2026 — pedido do responsável durante a Etapa 6. **Estado:** **Proposta**, ainda **não aprovada**.
  O relatório **não consta** no PROMPT nem no ROADMAP; pelo ROADMAP, mudança de escopo exige aprovação explícita e este
  registro.
- **Contexto:** será preciso exportar a relação de entregas de **um mês**. O PDF, se necessário, é feito pelo usuário a
  partir do Excel ou do Google Sheets; **sem PDF no backend**.
- **Proposta:** gerar um `.xlsx` com a biblioteca ClosedXML (justificativa exigida pelo PROMPT: o CSV no Excel pt-BR pede
  `;` e BOM UTF-8, não tem formatação nem layout de impressão e tem o mesmo risco de injeção de fórmula).
  Estrutura sugerida (a pasta `Services/` é nova; ver D-026):

  ```text
  CondoPackages.Web/
  ├── Controllers/ReportsController.cs               // [Authorize(Roles = Roles.Admin)]: tela do mês e download
  ├── Models/Deliveries/CondominiumTime.cs           // + MonthRangeUtc(year, month), reaproveitando o fuso
  ├── Models/Reports/MonthlyReportFilter.cs          // Year, Month (1–12, não futuro)
  ├── Models/Reports/MonthlyDeliveryRow.cs           // record: linha do relatório, sem Description
  ├── Services/Reports/MonthlyDeliveryReportService.cs  // consulta (DbContext) + chama o writer; devolve byte[]
  ├── Services/Reports/MonthlyDeliveryWorkbook.cs    // static, só ClosedXML: linhas -> byte[]
  └── Views/Reports/Monthly.cshtml                   // ano/mês + botão "Baixar .xlsx"
  ```

  O `Workbook` é puro (linhas entram, bytes saem): testável sem banco, relendo o `.xlsx`, e isola a biblioteca em um
  arquivo. Testes previstos: `Tests/Reports/MonthlyDeliveryWorkbookTests.cs` (cabeçalho, linhas, fórmula) e um teste do
  `MonthRangeUtc` com a virada de dezembro para janeiro.
- **Verificado em 21/11/2026 (pesquisa):** ClosedXML **0.105.1** (25/07/2026); depende de `SixLabors.Fonts` no intervalo
  [1.0.0, 3.0.0) (segundo uma discussão no GitHub do projeto): a 1.x é Apache 2.0 e a 2.x usa a Six Labors Split License
  (termos comerciais). Conferir com `dotnet list package --include-transitive` e não deixar outro pacote puxar a 2.x.
  Fonte embutida desde a 0.102 (notas de versão). Ritmo de lançamentos lento (0.105.0 em maio/2025) e existem forks
  (XLibur, XlsxSharp). **Não verificado:** a licença MIT do projeto (conhecimento prévio; confirmar na página do pacote)
  e o suporte explícito a `net10` (hipótese; testar rodando).
- **Cuidados de projeto:** (a) **injeção de fórmula**: escrever campos de texto livre como texto e cobrir com um teste que
  gere `=1+1` e confira `HasFormula` falso (se vier verdadeiro, avaliar `IncludeQuotePrefix`); (b) **dados pessoais**:
  exportação só para `Admin` (sugestão), sem `Description` (D-020 e D-024), `Cache-Control: no-store`, nome de arquivo fixo
  `entregas-AAAA-MM.xlsx` e, na Etapa 7, auditoria da exportação; (c) datas gravadas como data real, convertidas por
  `CondominiumTime.ToLocal`, formato `dd/MM/yyyy HH:mm`; (d) larguras de coluna fixas (sem `AdjustToContents`); (e)
  `PageSetup` em paisagem, ajustado à largura de uma página e com o cabeçalho repetido, para o PDF do usuário (confirmar os
  nomes na API).
- **Em aberto (a decidir com o responsável):** (1) **critério do mês**: encomendas **recebidas** no mês, **entregues** no
  mês, ou todas com movimento no mês (inclusive canceladas), pergunta **sem resposta**; (2) quem exporta (`Admin` ou
  também `Operator`); (3) colunas, e se incluem o funcionário (exige join com `AspNetUsers`); (4) posição no roadmap,
  sugerida como **Etapa 8B** (depois da 8, antes da revisão de segurança, para não renumerar); (5) aprovação do escopo.

## D-028 — Auditoria (Etapa 7): escopo, modelo, conteúdo, transação e consulta

- **Data/etapa:** 23/11/2026 — Etapa 7, passo 7.1. **Estado:** Fixada (itens 1 a 9 aprovados pelo responsável em
  23/11/2026, na conversa). **Implementação em andamento:** ver o adendo de 27/11/2026 no fim deste registro.
- **Contexto:** o PROMPT (seções 6.3, 8 e 12) exige `AuditEvent`, gravação na mesma transação da operação, falha de
  auditoria sem persistência parcial e consulta restrita a administradores, sem afirmar imutabilidade absoluta. O D-025
  (item e) previu a auditoria no mesmo `DbContext`, num único `SaveChanges`; este registro **refina** a premissa: ela vale
  para entrega e cancelamento, **não** para o `Create` (o `Id` só existe depois do `INSERT`; ver o item 5).

### 1. Escopo

- Auditar **criação, entrega e cancelamento** de encomendas.
- Ações administrativas (usuários) entram na Etapa 8; a exportação do D-027, só se for aprovada.
- **Não** auditar login, logout nem consultas (fora do PROMPT; minimização de dados).

### 2. Campos do `AuditEvent` (tabela `audit_events`, pasta `Models/Audit/`)

| Propriedade | Tipo | Observação |
| --- | --- | --- |
| `Id` | `long` | chave |
| `OccurredAtUtc` | `DateTime` | UTC, definida no servidor; **o mesmo `nowUtc`** da operação. Segue o padrão do `ReceivedAtUtc`, em vez de `Timestamp` |
| `UserId` | `string?` | FK para `AspNetUsers`, `Restrict`; anulável (ações do sistema), embora hoje seja sempre conhecido |
| `Action` | `AuditAction` | enum gravado como texto: `DeliveryCreated`, `DeliveryDelivered`, `DeliveryCancelled`; ações novas não exigem migração |
| `EntityType` | `string` | `"Delivery"`; limite a fixar no 7.2 (sugestão: 50) |
| `EntityId` | `string` | **texto, sem FK**: na Etapa 8 o alvo será um usuário, cujo `Id` é GUID; limite a fixar no 7.2 (sugestão: 50) |
| `OldValues` | `string?` | `jsonb`, anulável |
| `NewValues` | `string?` | `jsonb`, anulável |
| `Reason` | `string?` | 500 (como `CancellationReason`), anulável |

- O mapeamento de `string` para `jsonb` (`HasColumnType("jsonb")`) e os limites **serão conferidos no script da migração**
  (7.2), antes de aplicar.

### 3. O que vai em `OldValues`/`NewValues` (minimização, LGPD)

Só o que explica a transição. Nomes e demais dados continuam **apenas** na tabela `deliveries`, para não existirem duas
cópias de dado pessoal:

- **Criação:** `OldValues` nulo; `NewValues = {"apartment":"1203","status":"Pending"}`.
- **Entrega:** `{"status":"Pending"}` → `{"status":"Delivered"}` (sem `CollectedByName`).
- **Cancelamento:** `{"status":"Pending"}` → `{"status":"Cancelled"}`, com a justificativa em `Reason`.
- O JSON é montado com `System.Text.Json` (nativo). `Reason` repete o `CancellationReason` por exigência do PROMPT; a
  justificativa pode conter dado pessoal (o formulário já avisa para não registrar documento).

### 4. Quem monta o evento

- **Métodos estáticos em `AuditEvent`** (por exemplo `ForDeliveryCancelled(...)`): funções puras, testáveis sem banco, no
  mesmo estilo dos `TryMarkAsDelivered`/`TryCancel` (D-025, item e). O controller adiciona o evento ao `DbContext` antes do
  `SaveChangesAsync`.
- **Rejeitado:** interceptor/`ChangeTracker` automático (copia tudo, contra a minimização, e não conhece o `Reason`).

### 5. Transação

- **Entrega e cancelamento:** `Add(audit)` e a mudança da entidade no **mesmo** `SaveChangesAsync`. O EF abre uma única
  transação: falha na auditoria desfaz a entrega ou o cancelamento, e um conflito de `xmin` desfaz também o evento.
- **`Create`:** **transação explícita** com dois `SaveChanges` (`BeginTransactionAsync`; grava a encomenda; monta o evento
  com o `Id` gerado; grava o evento; `Commit`). Se o segundo falhar, não há `Commit` e tudo volta.
- Cada action usa **uma única variável `nowUtc`** para o horário da operação e o da auditoria coincidirem.

### 6. Consulta

- `AuditController` com `[Authorize(Roles = Roles.Admin)]`, apenas `GET`, paginação no banco (`PagedResponseOffSet`),
  mais recentes primeiro, filtros só por **ação** e **período**.
- **Join com `AspNetUsers`** para mostrar quem agiu (justificado: tela só do `Admin`, poucas colunas). Horário de Brasília.
- Nenhuma rota de edição ou exclusão. Detalhes no 7.6.

### 7. Limites assumidos

- A aplicação não edita nem exclui eventos, mas **não afirmamos imutabilidade**: quem tem acesso direto ao banco pode
  alterá-los (PROMPT, seção 6.3).
- **Reforço no banco** (`REVOKE UPDATE, DELETE` para o papel da aplicação, ou trigger) fica **documentado como opção para a
  Etapa 10**: hoje o desenvolvimento usa o usuário `postgres` (D-011).
- **Retenção:** `Reason`, `UserId` e os JSON entram na política de retenção/LGPD ainda pendente; nenhum prazo foi inventado.
- **Índices:** adiados, como no D-024 (volume pequeno); reavaliar com `EXPLAIN` se crescer.

### 8. D-026 e 9. D-010

- **D-026:** sem `DeliveryService` na Etapa 7; reavaliar ao fim do 7.5 (ver a revisão do D-026).
- **D-010:** passo próprio **7.2a** para mover a configuração para `IEntityTypeConfiguration<T>` (ver a nota do D-010).

### Passos da Etapa 7 (propostos; o 7.1 é este registro)

7.1 decisões (este D-028) · **7.2a** mover a configuração, sem mudar o esquema · 7.2 `AuditEvent`, configuração e migração
(script revisado antes de aplicar) · 7.3 auditoria do `Create` · 7.4 da entrega · 7.5 do cancelamento (e reavaliação da
duplicação `Deliver`/`Cancel`) · 7.6 página para `Admin` · 7.7 testes e fechamento (`STEP-07.md`).

### Alternativas rejeitadas

- Interceptor automático do `SaveChanges` (ver o item 4).
- Copiar mais campos da encomenda para `OldValues`/`NewValues` (mais rico, porém duplica dado pessoal).
- `EntityId` como `int` ou com FK (não serve ao alvo "usuário" da Etapa 8).
- `DeliveryService` já na Etapa 7 (mais arquivos e conceitos sem ganho claro agora).

### Consequências e em aberto

- A FK `Restrict` de `UserId` impede apagar um usuário com histórico; a Etapa 8 prevê **desativar**, não apagar.
- `EntityId` sem FK: sem integridade referencial entre o evento e a entidade (aceito).
- **Em aberto:** estratégia do teste de consistência/falha da auditoria, que exige PostgreSQL real (Testcontainers ×
  banco de teste no Docker local); decidir no 7.7.
- **A verificar antes do 7.2:** a versão do `dotnet-ef` frente ao EF Core 11 (ver a revisão do D-002).

### Adendo de implementação (27/11/2026)

Registro do que foi feito nos passos 7.2a a 7.6a, com a evidência de cada um. Nada aqui altera as decisões acima.

- **7.2a (por relato, conversa anterior):** `Data/Configurations/DeliveryConfiguration.cs` e `AppDbContext` com
  `ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly)` depois do `base.OnModelCreating`. O script do 7.2 não
  trouxe nenhum `ALTER` fora de `audit_events`, o que confirma que o esquema não mudou. _(Corrigido em 29/11/2026: o
  código usa `ApplyConfiguration(new ...)` uma a uma, e não `ApplyConfigurationsFromAssembly`; ver a revisão do D-010.)_
- **7.2 (24/11/2026):** `AuditAction`, `AuditEvent`, `AuditEventConfiguration` e a migração `AddAuditEvents`
  (`20261124214236`). **Script colado e revisado** antes de aplicar: `audit_events` com `id bigint` (identity),
  `occurred_at_utc timestamptz`, `user_id text` (o EF copia o tipo da chave de `AspNetUsers`), `action`, `entity_type` e
  `entity_id` `varchar(50)` obrigatórios, `old_values` e `new_values` `jsonb`, `reason varchar(500)`, FK `RESTRICT` e o
  índice `ix_audit_events_user_id` (padrão do EF para FKs; não é o índice de consulta adiado no item 7). `dotnet ef`
  11.0.0, igual ao `Design`. Aplicada; a conferência no banco foi **por relato**.
- **7.3 (24/11/2026):** `ForDeliveryCreated` e o `Create` em transação explícita. **Lição:** a primeira versão tinha um só
  `SaveChanges`, e o evento saiu com `entity_id = '0'` (o `Id` só existe depois do `INSERT`); como `EntityId` é texto sem
  FK, o banco não reclamou. Corrigido com dois `SaveChanges`. A guarda (`RequiredId`, no código) passou a lançar exceção
  se a encomenda não tem `Id`, com o teste `Should_Throw_When_DeliveryHasNoId`. **Colado:** `SELECT` do evento da
  encomenda 52 (`entity_id = 52`, instantes iguais, mesmo usuário, `new_values` só com `apartment` e `status`). A prova de
  atomicidade (`EntityId` temporário com 51 caracteres) e o `DELETE` do evento antigo: **por relato**.
- **7.4 (25/11/2026):** `ForDeliveryDelivered`, via `ForStatusChange` (estados `from` e `to` explícitos). **Lição:** o
  `POST Deliver` chamou `DateTime.UtcNow` duas vezes e os instantes diferiram em 1 µs; corrigido com uma variável
  `nowUtc` só. **Colado:** o `SELECT` do evento 3 e a diferença de 1 µs.
- **7.5:** `ForDeliveryCancelled(..., reason)`; a justificativa, já com `Trim`, é a mesma string nas duas tabelas.
  **Colado:** `SELECT` do evento 4 (`Cancelled`, justificativa, `same_reason`, `same_instant` e `same_user`
  verdadeiros). **`dotnet test` (colado): 10 de 10** (6 de `DeliveryTransitionsTests` e 4 de `AuditEventsTest`).
- **7.6a (27/11/2026):** `AuditController` (`[Authorize(Roles = Roles.Admin)]`, só `GET`), `AuditListFilter`,
  `AuditListItem`, `AuditListViewModel` e `AuditActionExtensions.ToLabel()`. O filtro de ação se chama **`ActionType`**, e
  não `Action`: `action` é um valor de rota no MVC e o _model binder_ o preencheria com `"Index"`. O `LEFT JOIN` com
  `AspNetUsers` vem **depois** da paginação, com o `orderby` repetido. `dotnet build` verde (colado).
- **7.6b (27/11/2026, por relato):** `Views/Audit/Index.cshtml` (formulário GET com ação e período, tabela com data em
  Brasília, ação, encomenda, usuário, justificativa e os JSON de "Antes" e "Depois", estados vazios, paginação que
  preserva os filtros) e o link "Auditoria" no `_Layout.cshtml`, dentro de `@if (User.IsInRole(Roles.Admin))`. Build ok,
  listagem e filtro funcionando; commit e push feitos. **Não informados:** a paginação com mais de uma página, o período
  inválido, o valor forjado de `actionType` e o acesso anônimo; o acesso de um `Operator` não pode ser testado ainda
  (nenhum existe).
- **7.7 (28/11/2026):** os testes de integração foram **declinados por ora** (ver a decisão correspondente nas revisões).
  O fechamento (`STEP-07.md`) foi concluído e a etapa confirmada em 28/11/2026, com a ressalva do critério 2.
- **Esclarecido na conversa:** o interceptor do `SaveChanges` continua rejeitado (item 4); o `Add` do EF não acessa o
  banco, então `AddAsync` não é necessário com coluna `identity` no PostgreSQL.

## D-029 — Gerenciamento de usuários (Etapa 8): escopo, papéis, senha, desativação, último administrador, auditoria e orquestração

- **Data/etapa:** 29/11/2026 — Etapa 8, passo 8.1. **Estado:** **Fixada** (itens 1 a 9 aprovados pelo responsável em
  29/11/2026, na conversa: "Aprovo"). A implementação segue em passos pequenos (ver "Passos da Etapa 8" e "Registro do
  que foi feito").
- **Contexto:** o PROMPT (seções 7 e 15, Etapa 8) exige que administradores criem e gerenciem contas, definam o
  comportamento de ativação e desativação, restrinjam mudanças de papéis, impeçam que o sistema fique sem administrador
  funcional e registrem as ações administrativas na auditoria. O D-018 prevê que, sem e-mail, a redefinição de senha seja
  feita por um administrador. O D-019 deixou a política do "último administrador" para esta etapa. Quando a decisão foi
  tomada, só existia o administrador do bootstrap e nenhum `Operator`.
- **Por que a transação explícita (a "hipótese a conferir" das Decisões pendentes):** cada chamada do `UserManager`
  (`CreateAsync`, `AddToRoleAsync`, `SetLockoutEndDateAsync`) faz o seu próprio `SaveChanges`. "Operação + evento de
  auditoria" são, portanto, ao menos duas gravações, o mesmo problema do `Create` na Etapa 7. O `UserManager` usa o mesmo
  `AppDbContext` escopado, então a solução é a mesma do D-028: `BeginTransactionAsync`, as chamadas, `Add(evento)`,
  `SaveChanges` e `Commit` só se tudo der certo (um `IdentityResult` com falha encerra sem `Commit`).
  **Hipótese confirmada por relato em 29/11/2026 (8.4d; ver o registro do 8.4d).**

### 1. Escopo

- **Dentro:** listar usuários; criar conta; desativar e reativar; trocar papel; redefinir senha (feita pelo `Admin`);
  "alterar minha senha"; auditar cada ação.
- **Fora:** excluir usuário (a FK `Restrict` de `AuditEvent.UserId` já impede; usa-se desativar); e-mail e "esqueci a
  senha"; o relatório do D-027; a correção de uma entrega registrada por engano (mexe nos estados finais do D-025 e exige
  decisão própria).

### 2. Papéis

- O `Admin` cria contas `Operator` e `Admin`. **Um papel por usuário** (`Admin` não recebe também `Operator`, D-019).
- O papel vem de **lista fechada** (`Roles.Assignable`), validada no servidor; nunca de texto livre do formulário.
  `OperatorOrAdmin` **não** é um papel atribuível: é só texto para `[Authorize(Roles = ...)]`.
- Trocar papel: só `Admin`, **nunca na própria conta**, sujeito à regra do item 5.
- **Rejeitado:** criar só `Operator` (o sistema nunca teria um segundo `Admin` sem SQL).

### 3. Senha inicial e redefinição

- O sistema **gera** uma senha temporária, mostrada **uma única vez** ao `Admin`; o usuário é **obrigado a trocá-la no
  primeiro acesso**. Motivo: se o `Admin` conhece a senha do porteiro, as ações dele podem ser atribuídas a outra pessoa
  e a auditoria perde valor (PROMPT: uma conta por pessoa).
- **Custo aceito:** coluna `MustChangePassword` (`bool`, `false` nas contas existentes) em `ApplicationUser`, com
  migração; um filtro que redireciona quem precisa trocar; a tela de troca (`ChangePassword` no `AccountController`).
- A **redefinição pelo `Admin`** usa o mesmo mecanismo (remover a senha e definir a temporária, com `MustChangePassword`
  verdadeiro), **sem** `AddDefaultTokenProviders()`.
- **Rejeitado:** o `Admin` escolher a senha e o porteiro trocar se quiser (sem migração, mas sem garantia de que a senha
  deixe de ser conhecida pelo `Admin`).

### 4. Desativação

- **Bloqueio nativo do Identity:** o `LockoutEnd` recebe a constante `UserLockout.DeactivatedUntil` (31/12/9999
  00:00:00 UTC), sem coluna nova. O `PasswordSignInAsync` já recusa essas contas, então não há verificação que possa ser
  esquecida em algum ponto. Distingue-se do bloqueio de 5 minutos por esse valor (a situação "Desativado" é reconhecida
  com `>=` à constante, em `ToUserStatus`). Reativar = limpar o `LockoutEnd`.
  **Revisado em 29/11/2026 (8.4b, aprovado pelo responsável):** a decisão original era `DateTimeOffset.MaxValue`. Foi
  trocada por um instante exato porque o PostgreSQL guarda microssegundos e o `MaxValue` (precisão de 100 ns) poderia
  voltar do banco com valor diferente, fazendo uma conta desativada aparecer como bloqueada temporariamente. Como o
  Npgsql arredonda esse valor **não foi verificado**; a constante e o `>=` dispensam a verificação. O `>=` também
  reconhece um `MaxValue` já gravado.
- **Derrubar a sessão aberta:** recusar o login não encerra o cookie já emitido (12 horas, renovação deslizante). Ao
  desativar, chamar `UpdateSecurityStampAsync` e configurar um **intervalo curto de revalidação do cookie**
  (`SecurityStampValidatorOptions`). O padrão é 30 minutos (**confirmado na documentação oficial em 06/12/2026**); o valor
  escolhido no 8.5 foi **1 minuto**.
- **Mensagem do login:** a mensagem única atual ("... acesso temporariamente bloqueado. Aguarde alguns minutos ...") fica
  enganosa para conta desativada. Decidir o texto no 8.5: manter a mensagem única (evita revelar quais usuários existem)
  ou torná-la mais genérica. **Decidido em 06/12/2026 (8.5):** mensagem única, reescrita (ver o registro do 8.5).
- **Rejeitado:** campo `IsActive` (mais explícito, porém mais um ponto a conferir em cada caminho de autenticação).

### 5. Último administrador

- **"Administrador funcional"** = está no papel `Admin` e **não** está desativado.
- O servidor **recusa** desativar ou rebaixar um `Admin` se, depois da operação, não restar nenhum administrador
  funcional. Além disso, **ninguém desativa nem rebaixa a própria conta**.
- **Riscos assumidos:** (a) dois `Admin` que se desativam ao mesmo tempo poderiam zerar os administradores funcionais
  (risco aceito pelo porte do condomínio); (b) o bootstrap usa `GetUsersInRoleAsync(Admin)`, que **conta administradores
  desativados**: com todos desativados, ele não recria ninguém.
- **Recuperação:** procedimento SQL documentado na Etapa 10, **sem alterar o bootstrap agora**. Esse SQL não passa pela
  auditoria da aplicação.

### 6. Auditoria das ações administrativas

- Ações novas no enum `AuditAction` (gravado como texto, **sem migração**): `UserCreated`, `UserDeactivated`,
  `UserReactivated`, `UserRoleChanged`, `UserPasswordReset`.
- `EntityType = "User"` (constante em `AuditEntityTypes`); `EntityId` = o `Id` do usuário alvo (GUID, cabe nos 50
  caracteres). `UserId` = o `Admin` que agiu.
- `OldValues`/`NewValues` só com o essencial (`role`, `active`), **nunca** senha, hash ou security stamp. O nome do
  usuário alvo **não** é copiado: usuários não são apagados, então o join por `EntityId` o resolve.
  `UserPasswordReset` não leva valores.
- Sem `Reason` obrigatório. Alterar a **própria** senha **não** gera evento (não está na lista aprovada; seria uma ação
  a mais, a decidir à parte).
- Mesma transação da operação (ver o contexto). Eventos montados por métodos estáticos em `AuditEvent`, como no D-028.
- **Página de auditoria:** passa a mostrar **quem agiu** e o **alvo** (ver a divergência 1 abaixo).

### 7. Onde fica a orquestração (D-026, **somente para a Etapa 8**)

- `Services/Users/UserAdministrationService.cs`: classe concreta, `AddScoped`, **sem interface**, **sem `TimeProvider`**
  (um `nowUtc` por operação, como no D-028), resultado tipado em vez de exceção no fluxo normal, controller fino.
- **Gatilho concreto:** cinco operações repetindo transação, `IdentityResult`, regra do último `Admin` e auditoria; no
  controller seria a duplicação do `Deliver`/`Cancel` multiplicada.
- **Alcance:** esta aprovação **não** aprova o restante do D-026 nem o D-027, que seguem como propostas.
- **Rejeitado:** tudo no controller.

### 8. Autorização e interface

- `UsersController` com `[Authorize(Roles = Roles.Admin)]`. Mutações **só por `POST`**, com
  `[ValidateAntiForgeryToken]` e `data-prevent-double-submit`.
- Actions como verbos: `Create`, `Deactivate`, `Reactivate`, `ChangeRole`, `ResetPassword`. Entidades como substantivos.
- Link "Usuários" no menu, **só para `Admin`** (o `[Authorize]` do controller é a proteção real).
- `ChangePassword` no `AccountController` (qualquer usuário autenticado, na própria conta).

### 9. Testes

- **Unitários** só para o que é puro: as fábricas de evento de usuário, o gerador de senha, `Roles.Assignable` e a regra
  do último administrador, extraída como função pura. Estilo: NUnit, AAA, `Should_ExpectedBehavior_When_StateUnderTest`.
- **Integração** segue declinada (28/11/2026, D-028, revisões).
- **Prova manual com um `Operator` real**, que fecha duas pendências antigas: acesso negado de `Operator` em `/Audit` e em
  `/Users` (e acesso normal a `/Deliveries`) e a falha de uma operação sem gravação parcial, ao menos na criação.

### Adendo (29/11/2026, passo 8.4a): resultado tipado, fronteira do serviço e sem interface

**Resultado tipado (detalha o item 7).**
- Cada operação do `UserAdministrationService` devolve uma **union plana** do C# 15 (.NET 11), com **um record por
  resultado possível**. A primeira é `CreateUserOutcome`: `UserCreated(UserId, TemporaryPassword)`, `InvalidRole`,
  `InvalidUserName`, `DuplicateUserName` e `UnexpectedFailure`. Só `UserCreated` carrega dados, então a senha temporária
  não existe em nenhum outro estado.
- `UserCreated.ToString()` é sobrescrito para **não imprimir a senha** (o `ToString` automático de um record imprimiria).
- **Consumo (decisão do responsável, 29/11/2026, 8.4c):** `switch` expression sobre a union, com um braço final
  `_ => throw ...` (exceção a critério do responsável; sugerida: `UnreachableException`) e **sem** `WarningsAsErrors`. A
  proposta original era um `switch` **sem** braço `_` e com o aviso CS8509 tratado como erro de compilação.
  **Risco aceito:** se a union ganhar um resultado novo e algum `switch` não o tratar, o build passa e o erro aparece em
  execução (500 naquela ação), e não na compilação; com cinco operações no serviço e sem testes de integração, só o teste
  manual pegaria um braço esquecido. **Gatilho para reabrir:** um braço esquecido causar erro em uso real.
- **Rejeitado:** `Result<T>` genérico (toda falha vira um `Error` com código em texto, sem checagem de exaustividade) e
  `Outcome<T, TError>` com `switch` aninhado (só compensa com decorators genéricos, que não existem aqui). Referência:
  https://milanjovanovic.tech/blog/csharp-union-types-vs-result-pattern
- **Estado:** `dotnet build` verde em 29/11/2026 (inclusive o `return code switch { ... }` com braços de tipos
  diferentes convertidos para a union).

**Fronteira do serviço.** O serviço conhece o vocabulário do Identity (`IdentityResult`, códigos de erro) e devolve ao
resto da aplicação apenas o vocabulário próprio. O mapeamento de código para resultado acontece **uma vez**, depois do
`CreateAsync` do `UserManager` (único ponto em que a falha pode ser "nome duplicado" ou "nome inválido"); qualquer outro
código, inclusive a falha de `AddToRoleAsync`, é inesperado. O **log dos códigos inesperados fica no serviço** (nunca a
senha nem o nome criado); o controller recebe `UnexpectedFailure` e mostra uma mensagem genérica.

**Sem interface (reforça o item 7).**
- O serviço é registrado como classe concreta: `AddScoped<UserAdministrationService>()`. **A injeção de dependência já
  existe**: o controller recebe o serviço pelo construtor e o contêiner o entrega. A interface não mudaria o código das
  actions; só habilitaria trocar a implementação.
- **Motivo:** uma única implementação, sem testes de controller (integração declinada, D-028 revisões) e sem previsão de
  troca. Uma interface agora seria um arquivo a mais para manter sincronizado a cada método.
- **Gatilhos para reabrir:** (1) testes de controller com serviço falso; (2) uma segunda implementação; (3) o serviço
  sair para outro projeto.
- **Como reabrir (custo baixo):** extrair a interface (no Rider, "Extract Interface" cria `IUserAdministrationService`),
  trocar o registro para `AddScoped<IUserAdministrationService, UserAdministrationService>()` e o tipo no construtor do
  controller. O contrato (métodos e unions) já estará definido.

**Escolhas do 8.4 aprovadas pelo responsável (29/11/2026):**
- **A.** Lista de usuários sem paginação.
- **B.** Situação na lista: "Ativo", "Desativado" (`LockoutEnd >= UserLockout.DeactivatedUntil`) e "Bloqueado temporariamente"; papel vindo de
  uma única consulta (implementada no 8.4b como subconsulta correlacionada no mesmo `SELECT`).
- **C.** A senha temporária é mostrada **devolvendo a página direto do `POST`**, sem redirecionar, com
  `Cache-Control: no-store`; nunca em `TempData`. F5 reenvia o formulário (acusaria "usuário já existe").
- **D.** Nome de usuário: `Trim`, 3 a 50 caracteres e os caracteres padrão do Identity (letras, dígitos e `- . _ @ +`).
- **E.** Senha temporária de 16 caracteres, `RandomNumberGenerator`, uma de cada classe garantida, sem caracteres
  ambíguos (`0 O 1 l I`). **Atenção:** a política de senha mora no `Program.cs` (`RequiredLength = 10`); se for
  elevada acima de 16, toda criação de usuário falha (`UnexpectedFailure` e log).

**Aviso:** o `MustChangePassword` é gravado como `true` desde o 8.4, mas **nada o aplica até o 8.7**. **Nenhuma conta real
deve ser criada antes do 8.7.**

### Passos da Etapa 8 (renumerados em 29/11/2026)

A sequência proposta no início ganhou um passo prévio (8.2) para tratar as divergências da retomada; o 8.4 foi dividido
em quatro partes.

| Passo | O que é | Estado |
| --- | --- | --- |
| 8.1 | Decisões (este D-029) | **Concluído** (29/11/2026) |
| 8.2 | Ajustes prévios (divergências 1, 4 e 5) | **Concluído** (29/11/2026) |
| 8.3 | `MustChangePassword`, migração, ações de auditoria, fábricas de evento | **Concluído** (29/11/2026) |
| 8.4a | `UserAdministrationService.CreateAsync`, gerador de senha, `Roles.Assignable` | **Concluído** (29/11/2026) |
| 8.4b | `UsersController.Index`, view da lista e link "Usuários" | **Concluído** (29/11/2026) |
| 8.4c | `Create` (GET e POST), views e a página da senha temporária | **Concluído** (29/11/2026, por relato) |
| 8.4d | Teste manual com um `Operator` real e prova de falha sem gravação parcial | **Concluído** (29/11/2026, por relato) |
| 8.5a | Intervalo de revalidação do cookie (1 minuto) e regra do último administrador (`LastAdministratorRule`, função pura) com testes | **Concluído** (06/12/2026) |
| 8.5b | `DeactivateAsync` e `ReactivateAsync` no serviço, uma union por operação | **Concluído** (06/12/2026) |
| 8.5c | `Deactivate` (GET e POST), `Reactivate`, telas e nova mensagem de login | **Concluído** (06/12/2026) |
| 8.5d | Teste manual de ponta a ponta com `porteiro1` | **Concluído** (06/12/2026, por relato e SQL colado); caminho `LastFunctionalAdmin` **não exercitado** |
| 8.6a | `ChangeRoleAsync`, `ChangeRoleOutcome`, `UserRoleChanged`, `RoleUnchanged` e a contagem de administradores funcionais num método único | **Concluído** (06/12/2026) |
| 8.6b | `ChangeRoleViewModel`, `ChangeRole` (GET e POST), `ChangeRole.cshtml` e a lista com "Trocar papel" e `Roles.ToLabel` | **Concluído** (06/12/2026) |
| 8.6c | Teste manual de ponta a ponta | **Concluído** (06/12/2026, por relato; sem SQL colado); `LastFunctionalAdmin` e o papel forjado **não informados** |
| 8.7 | Redefinir e alterar senha, troca forçada (`MustChangePassword`) | Pendente |
| 8.8 | Testes e fechamento (`STEP-08.md`) | Pendente |

### Registro do que foi feito (8.2 a 8.4a)

- **8.2 (29/11/2026):** (1) `return RedirectToLocal(returnUrl);` no GET do `Login`; (2) `UseAuthentication()` chamado
  de forma explícita; (3) página de auditoria: `UserName = u.UserName` no `select`, `EntityType` no `AuditListItem`,
  coluna "Alvo" (com `TargetLabel` na view) e "data inicial" corrigido na mensagem. O registro manual das configurações
  foi mantido (ver a revisão do D-010). `dotnet build` e `dotnet test` (10 de 10): **saídas coladas**. Verificações
  manuais: **por relato**. **Incidente:** a primeira versão trocou a ordem para `UseAuthorization()` seguido de
  `UseAuthentication()`; o login funcionava (o `POST` devolvia `302` com cookie), mas toda página protegida
  redirecionava ao login. Diagnóstico com `curl` (o `GET /` com o cookie voltava `302` para o login); corrigido e
  confirmado por relato.
- **8.3 (29/11/2026):** `ApplicationUser.MustChangePassword` e a migração `AddMustChangePassword` (`20261129205045`):
  **script colado e revisado** (só `ALTER TABLE "AspNetUsers" ADD must_change_password boolean NOT NULL DEFAULT FALSE` e
  o histórico); aplicada; conferência no banco por capturas de tela (`boolean`, `NO`, default `false`, administrador com
  `false`). Cinco ações novas no `AuditAction`, rótulos em `AuditActionExtensions` (e o rótulo "Entregada registrada"
  corrigido para "Encomenda entregue"), `AuditEntityTypes`, fábricas `ForUser*` e 7 execuções de teste novas: **17 de 17**
  (saída colada). `has-pending-model-changes`: nenhuma mudança (saída colada).
- **8.4a (29/11/2026):** `Roles.Assignable`, `TemporaryPasswordGenerator`, `CreateUserOutcome` (union),
  `UserAdministrationService.CreateAsync` e o registro no `Program.cs`; 3 execuções de teste novas: **20 de 20**
  (saídas coladas de `dotnet build` e `dotnet test`). O serviço **ainda não tem chamador**: só será exercitado no 8.4c e
  provado no 8.4d.
- **8.4b (29/11/2026):** `UsersController.Index` (`[Authorize(Roles = Roles.Admin)]`, só `GET`), `Views/Users/Index.cshtml`
  (Usuário, Papel, Situação e Senha), link "Usuários" no `_Layout` (só `Admin`), `UserListItem`, `UserStatus`,
  `UserStatusExtensions.ToUserStatus` (função pura) e `UserLockout.DeactivatedUntil`. O papel vem de uma subconsulta
  correlacionada no mesmo `SELECT`: **uma só consulta** (SQL do console **colado e conferido**). Página aberta como
  `admin`: **captura de tela** (`admin`, "Administrador", "Ativo", sem selo de senha). `dotnet build` e `dotnet test`:
  **25 de 25** (saídas coladas). O acesso anônimo a `/Users` foi exercitado no 8.4d (por relato).
- **8.4c (29/11/2026):** `CreateUserViewModel` (**request**: `UserName` com `^\S{3,50}$` e `Role` obrigatório),
  `UserCreatedViewModel` (**response**: só existe para desenhar a página `Created`, com `ToString` que não imprime a
  senha), `UsersController.Create` GET e POST (`[ValidateAntiForgeryToken]`, `[ResponseCache(NoStore = true, Location =
  ResponseCacheLocation.None)]` no POST, `switch` sobre `CreateUserOutcome` com braço final `_ => throw`, erro de cada
  resultado no campo certo e mensagem genérica para `UnexpectedFailure`), `Views/Users/Create.cshtml` (papéis de
  `Roles.Assignable`), `Views/Users/Created.cshtml` (senha mostrada uma única vez, sem redirecionar), botão "Criar
  usuário" na lista e `Roles.ToLabel` (devolve "Admin"/"Operator"; o registro dizia "Administrador"/"Operador", corrigido em 06/12/2026). **Incidente:** o texto de ajuda do campo
  continha um `@` solto, e o Razor reclamou (`@` literal precisa ser `@@`); corrigido. `[ResponseCache]` só escreve
  cabeçalhos: nenhum middleware de cache foi registrado nem é necessário. **Evidência:** build da parte 1 colado; o
  restante (build das partes 2 e 3 e os testes manuais: criação do `porteiro1`, cabeçalho `Cache-Control`, lista,
  validações inclusive papel forjado e nome duplicado, auditoria e o SQL de `audit_events`) **por relato** ("foi
  certinho"), **sem saídas coladas** (conta gratuita).
- **8.4d (29/11/2026, por relato):** (A) acesso do `Operator`: anônimo em `/Users` leva ao login; `porteiro1` entra com a
  senha temporária; o menu não mostra "Auditoria" nem "Usuários"; `/Users` e `/Audit` levam a `/Account/AccessDenied`;
  `/Deliveries` funciona; "Sair" funciona. Isso fecha a pendência "acesso do Operator" do STEP-07. (B) prova de falha:
  com uma edição **temporária** no serviço (`EntityId` do evento com 60 caracteres, estourando o `varchar(50)`), a criação
  falhou e o usuário não ficou no banco: **hipótese da transação confirmada por relato** (o responsável disse "deu bom";
  o número do `count` não foi informado). **Pendência:** a reversão da edição temporária não foi confirmada (conferir
  com `git diff`).

### Registro do 8.5 (06/12/2026)

**Escolhas aprovadas pelo responsável (06/12/2026, todas as recomendações):** (1) revalidação do cookie a cada **1
minuto**; (2) **mensagem única** de login, reescrita ("Usuário ou senha inválidos, ou acesso indisponível. Se precisar,
fale com o administrador."), sem revelar quais usuários existem; (3) reativar **só** quem está `Deactivated` (recusa
`TemporarilyLocked`, que seria "desbloquear", ação fora da lista de auditoria) e zerar o contador de falhas ao reativar;
desativar vale para `Active` e `TemporarilyLocked`; (4) **uma union por operação** (`DeactivateUserOutcome`,
`ReactivateUserOutcome`); (5) "Desativar" com tela de confirmação (GET + POST, no molde do `Cancel`) e "Reativar" como
POST direto na lista.

**Documentação oficial (Microsoft Learn) conferida:** o intervalo padrão de revalidação do security stamp é de 30
minutos (`SecurityStampValidatorOptions.ValidationInterval`); `SetLockoutEndDateAsync` bloqueia até a data informada e
uma data no passado desbloqueia. As páginas de referência **não** descrevem a ordem das verificações do
`PasswordSignInAsync`: que a conta desativada é recusada mesmo com a senha certa foi **provado no teste manual** (8.5d).

- **8.5a:** `Configure<SecurityStampValidatorOptions>` com 1 minuto, registrado depois do `AddIdentity` no `Program.cs`;
  `LastAdministratorRule.IsRemovalAllowed(targetIsFunctionalAdmin, functionalAdminCount)` (função pura, reaproveitável no
  8.6) e `LastAdministratorRuleTests` (4 métodos, 6 execuções): `dotnet test` **31 de 31** (saída colada). Teste de
  mutação opcional: não informado.
- **8.5b:** `DeactivateAsync` verifica, nesta ordem, a própria conta, a existência, "já desativado" e a regra do último
  administrador, e só então grava (`SetLockoutEndDateAsync`, `UpdateSecurityStampAsync` e o evento, numa transação). A
  contagem dos administradores funcionais usa `GetUsersInRoleAsync` e `ToUserStatus`, para que a definição de
  "desativado" fique num único lugar. `ReactivateAsync` também recusa a própria conta (o cookie antigo ainda vale durante
  a janela de revalidação), recusa quem não está `Deactivated` e zera `AccessFailedCount`. `Unexpected` ganhou o nome da
  operação no log. Build e 31 de 31 (saída colada).
- **8.5c:** `UsersController` com `ActorUserId`, `Deactivate` GET, `DeactivateConfirmed` com `[ActionName("Deactivate")]`
  (mesma assinatura do GET causaria CS0111), `Reactivate` POST, `id` em branco devolve 404 antes do serviço e
  `TempData["Success"]`/`["Error"]` na lista. `Index.cshtml` com a coluna "Ações" ("Sua conta" na linha de quem está
  logado, "Desativar" que leva à confirmação e "Reativar" por POST). `AccountController` com a mensagem única nova.
  Build e 31 de 31 (saída colada). A aparência da lista não foi descrita pelo responsável.
- **8.5d (por relato, com SQL colado):** desativação, sessão derrubada, login recusado com a senha certa, reativação e
  novo login: passos 1 a 7 "deu bom". `lockout_end` do `porteiro1` = `9999-12-31 00:00:00 +00:00` (o Npgsql devolveu a
  constante exata; o caso `MaxValue` segue não verificado). Eventos 7 (`UserReactivated`) e 6 (`UserDeactivated`) com
  `{"active": false}`/`{"active": true}` e o `entity_id` do `porteiro1`. `lockout_enabled` = `true` para `admin` e
  `porteiro1` (SQL colado). **O opcional dos dois administradores foi pulado.**
- **Convenção (06/12/2026, escolha do responsável):** um tipo por arquivo, com o nome do arquivo igual ao do tipo
  (`UserDeactivated`, `UserReactivated`, `UserNotFound`, `CannotActOnOwnAccount`, `LastFunctionalAdmin`,
  `AlreadyDeactivated`, `NotDeactivated`, cada um no seu `.cs`).
- **Correção de texto (06/12/2026):** os registros do 8.4c diziam que `Roles.ToLabel` devolve "Administrador"/"Operador";
  o código devolve "Admin"/"Operator", e a `Index.cshtml` tem uma `RoleLabel` própria com os nomes em português. Decisão
  tomada no 8.6 (ver o registro do 8.6).

**Riscos aceitos e limites do 8.5:** (a) até cerca de 1 minuto depois da desativação, o cookie antigo ainda vale e o
`[Authorize(Roles = ...)]` lê o papel do cookie; (b) a contagem do serviço e o resultado `LastFunctionalAdmin` não têm
teste (só a regra pura tem); (c) a corrida entre dois `Admin` segue aceita (item 5); (d) com a mensagem única, quem erra
a senha 5 vezes deixa de ver a dica "aguarde alguns minutos"; (e) `SetLockoutEndDateAsync` falhar com `LockoutEnabled =
false` é **hipótese**, não documentada, mas todas as contas atuais têm `true`.

### Registro do 8.6 (06/12/2026)

**Escolhas aprovadas pelo responsável (06/12/2026, "aprovo tudo"):** (1) `ChangeRoleOutcome` reaproveita
`InvalidRole`, `UserNotFound`, `CannotActOnOwnAccount`, `LastFunctionalAdmin` e `UnexpectedFailure`, com dois resultados
novos (`UserRoleChanged` e `RoleUnchanged`); (2) ordem das verificações: papel válido (`Roles.Assignable`), própria conta,
existência, "exatamente um papel", mesmo papel e regra do último administrador, que só vale ao **rebaixar um administrador
funcional** (promover, ou rebaixar um `Admin` já desativado, nunca zera os administradores funcionais); (3) usuário com zero
ou mais de um papel: `UnexpectedFailure` e log, sem adivinhar o papel antigo; (4) `UpdateSecurityStampAsync` na troca,
porque o cookie carrega o papel; (5) tela `ChangeRole` (GET + POST) com `ChangeRoleViewModel` só com o `Role`, nome e papel
atual por `ViewData` e o seletor montado de `Roles.Assignable`, com o papel atual pré-selecionado; (6) `RoleUnchanged`,
`InvalidRole` e `UnexpectedFailure` mostram o erro no formulário; `UserNotFound`, `CannotActOnOwnAccount` e
`LastFunctionalAdmin` redirecionam à lista com alerta; (7) a contagem de administradores funcionais virou um método
privado único (`CountFunctionalAdminsAsync`), usado por `DeactivateAsync` e `ChangeRoleAsync`; (8) **rótulo dos papéis:
vale o que está no código**, "Admin"/"Operator" em `Roles.ToLabel`, e a `Index.cshtml` passa a usá-lo (a `RoleLabel` própria
foi removida).

- **8.6a:** `ChangeRoleAsync` grava, numa transação, `RemoveFromRoleAsync`, `AddToRoleAsync`, `UpdateSecurityStampAsync` e o
  evento `UserRoleChanged` (`ForUserRoleChanged`, que já existia); se qualquer passo falhar, o método sai sem `Commit` e
  tudo é desfeito. O refactor do `DeactivateAsync` (contagem no método privado) manteve a lógica provada no 8.5d.
  `dotnet build` e `dotnet test` (**31 de 31**): **saídas coladas**. Sem teste novo: a regra pura já está coberta e o
  resto do serviço depende do banco.
- **8.6b:** `UsersController` com `ChangeRole` GET e POST (sem `[ActionName]`: o POST recebe também o view model, então a
  assinatura difere), `SetRoleSummaryAsync` (reconsulta o banco para redesenhar a tela quando o POST volta com erro) e
  `RoleFormErrorAsync`; o GET da própria conta já redireciona com erro. `ChangeRole.cshtml` e `Index.cshtml` (botão
  "Trocar papel" em todas as linhas menos na própria; `Roles.ToLabel` no lugar da `RoleLabel`). Build e **31 de 31**:
  **saídas coladas**. A abertura da tela foi confirmada por relato.
- **8.6c (por relato):** o responsável disse que "deu bom" e que já havia testado a troca de papel. **Nenhuma saída
  foi colada** (nem a consulta de `audit_events`, nem o SQL do `LastFunctionalAdmin`), e **não foi informado** quais passos
  do roteiro foram executados (promover, rebaixar, mesmo papel, própria conta, papel forjado, auditoria). O opcional
  cronometrado do `LastFunctionalAdmin` **não foi informado**.

**Riscos aceitos e limites do 8.6:** (a) a contagem do serviço e o resultado `LastFunctionalAdmin` continuam sem teste e
sem prova manual (só a regra pura tem testes); (b) usuário com número de papéis diferente de um vira `UnexpectedFailure`
(só aconteceria por SQL manual, e fica no log); (c) a sessão da pessoa cai na primeira revalidação do cookie (até cerca
de 1 minuto), e ela entra de novo com o papel novo; (d) a troca de papel não tem `Reason` (como as demais ações de usuário);
(e) a corrida entre dois `Admin` segue aceita (item 5); (f) o que a troca de papel de fato faz no cookie (a sessão
cai e o login traz o papel novo) vem do relato do responsável, sem saída colada.

### Alternativas rejeitadas

- `IsActive` próprio; senha escolhida pelo `Admin`; só `Operator` criável; tudo no controller; interface no serviço (por
  ora); `Result<T>` genérico; reescrever o bootstrap para contar só administradores ativos (por ora).

### Consequências e em aberto

- A criação de usuário e a atribuição do papel dependem da transação explícita (hipótese **confirmada por relato** no 8.4d, com a falha forçada do evento).
- ~~**A confirmar na documentação oficial (8.5):** intervalo padrão de revalidação do security stamp e como configurá-lo no
  .NET 11; se o bloqueio nativo é efetivamente recusado pelo `PasswordSignInAsync` em todos os caminhos usados.~~
  **Resolvido em 06/12/2026 (8.5):** padrão de 30 minutos confirmado e escolhido 1 minuto; o bloqueio nativo foi provado no teste manual.
- **Em aberto:** ~~texto da mensagem de login para conta desativada~~ (resolvido em 06/12/2026); recuperação por SQL sem auditoria (Etapa 10);
  retenção dos dados de auditoria de usuários (política LGPD pendente, nenhum prazo inventado).
- **Risco aceito (29/11/2026, 8.4b):** os testes que protegiam o `>=` em `ToUserStatus` (`MaxValue` e `MaxValue` com
  precisão perdida) foram removidos pelo responsável para simplificar. O teste restante usa exatamente a constante,
  então trocar `>=` por `==` **não** faria nenhum teste falhar. **Gatilho para reabrir:** se alguma conta desativada
  aparecer como "Bloqueado temporariamente", acrescentar o teste com `DateTimeOffset.MaxValue.AddTicks(-9)`; o
  comentário `>=` no código fica como aviso.

### Divergências encontradas na retomada (29/11/2026)

1. **Página de auditoria sem "quem agiu" — confirmada e corrigida no 8.2.** O `AuditListItem` tinha `UserName` e a view
   exibia `item.UserName ?? "—"`, mas o `select` do `AuditController` nunca atribuía `UserName`: a coluna mostrava "—" em
   todas as linhas, e o `LEFT JOIN` não era usado. Também faltava `EntityType` para distinguir eventos de usuário.
   D-028 (item 6), STEP-07 e HANDOFF afirmavam que a página mostrava quem agiu.
2. **`ARCHITECTURE.md` enviado em 29/11/2026 era a versão antiga** (04/11/2026, Etapas 1 a 3). HANDOFF e STEP-07 dizem que
   foi refeito em 28/11/2026. **A conferir no disco pelo responsável**; de qualquer forma, será atualizado no fechamento
   da Etapa 8.
3. **`AppDbContext` usa `ApplyConfiguration(new ...)`** uma a uma; HANDOFF, STEP-07, o 7.2a do DECISIONS e a nota do D-010
   diziam `ApplyConfigurationsFromAssembly`. **Resolvida em 29/11/2026 pelo responsável: fica o registro manual** (o
   código está certo; os documentos mudaram; ver a revisão do D-010). Risco aceito: configuração nova não registrada é
   ignorada sem erro; a defesa é registrá-la no mesmo passo em que a classe é criada e revisar o script de cada migração
   (o `has-pending-model-changes` **não** acusa esse esquecimento, porque a migração seguinte refletiria o mapeamento por
   convenção).
4. **`AccountController.Login` (GET) sem `return`** — corrigida no 8.2: `RedirectToLocal(returnUrl);` não retornava o
   resultado, e um usuário já autenticado via o formulário. Não estava documentado.
5. **`Program.cs` sem `UseAuthentication()`**, contra o `ARCHITECTURE.md` antigo e o passo 3.2 do ROADMAP. Hipótese (não
   verificada): o `WebApplication` a insere sozinho desde o .NET 7. Resolvida no 8.2 com a chamada explícita (e o
   incidente da ordem, acima).
6. **D-026:** HANDOFF e PROGRESS pediam para "considerar o `UserAdministrationService`", mas o D-026 não estava aprovado.
   Resolvido apenas para a Etapa 8 (item 7).
7. **Menores:** mensagem do `AuditController` com "dara inicial" (corrigida no 8.2); o `PROMPT.md` ainda em
   ASP.NET Core 10, `Package` e "comece pela Etapa 1", sem a nota de vigência (pendência já registrada); o
   `AuditEventsTest.cs` enviado tinha 3 testes e não 4, e o teste da guarda (`Should_Throw_When_DeliveryHasNoId`) está em
   outro arquivo (a classe a esclarecer); as 7 execuções do 8.3 foram previstas como 6 (erro de contagem: um
   `[TestCase]` com dois casos conta duas vezes).

### Lições da Etapa 8 (até o 8.4d)

- **Ordem do pipeline:** `UseRouting`, depois `UseAuthentication`, depois `UseAuthorization`. A autenticação identifica
  quem é o usuário (lê o cookie) e a autorização decide se ele pode; errar a ordem não gera erro, só um comportamento
  silenciosamente errado (login que "funciona" e páginas protegidas que redirecionam). Hipótese não verificada: ao
  chamar `UseAuthentication()` de forma explícita, a inserção automática do framework deixa de acontecer.
- **Conferir o código, não só o texto:** a documentação afirmava que a página de auditoria mostrava o usuário e o código
  nunca atribuía o campo.
- **Resultado como record vaza:** o `ToString` automático imprime todas as propriedades; quem carrega segredo precisa de
  `ToString` próprio (ou de uma classe).
- **O serviço é a fronteira:** traduz o vocabulário do Identity para o nosso; o log dos códigos fica nele.
- **Um modelo por direção:** `CreateUserViewModel` (request) e `UserCreatedViewModel` (response) são tipos diferentes; o
  de entrada nunca carrega a senha (over-posting e reexibição do formulário) e o de saída nunca é parâmetro de action.
- **Razor:** um `@` literal no texto precisa ser escrito `@@`.
- **`[ResponseCache]` só escreve cabeçalhos HTTP** (aqui, `no-store` para a página da senha); não guarda nada e não
  exige `AddResponseCaching()`.
- **Um teste só protege uma decisão se falhar quando ela for violada:** o teste do `DeactivatedUntil` sozinho não
  protege o `>=` (passaria com `==`); por isso a remoção dos outros dois ficou registrada como risco aceito.

### Lições do 8.5 (06/12/2026)

- **Recusar o login não derruba quem já entrou:** o cookie carrega os papéis (claims) e só é revalidado a cada
  `ValidationInterval`. Por isso desativar = bloqueio + `UpdateSecurityStampAsync` + intervalo curto; e, durante essa
  janela, o desativado ainda age, o que justifica `ReactivateAsync` recusar a própria conta.
- **Dois métodos com a mesma assinatura não compilam (CS0111):** o `GET Deactivate(string? id)` e o `POST` com só o `id`
  colidem; a saída é o `[ActionName("Deactivate")]` num método com outro nome (`DeactivateConfirmed`).
- **Uma definição, um lugar:** contar administradores funcionais com `ToUserStatus`, e não com uma condição repetida em
  SQL, evita que a contagem e a lista discordem se o `DeactivatedUntil` mudar.
- **A mensagem única tem custo:** esconde quais usuários existem, mas também a dica "aguarde alguns minutos" do bloqueio
  de 5 tentativas.
- **Conferir o código, de novo:** os documentos diziam que `Roles.ToLabel` devolvia "Administrador"/"Operador" e o código
  devolvia "Admin"/"Operator".

### Lições do 8.6 (06/12/2026)

- **O papel mora no cookie:** trocar o papel no banco não muda quem está logado. Por isso a troca também chama
  `UpdateSecurityStampAsync`: a sessão cai e o login seguinte já traz o papel novo.
- **Uma lista fechada, uma fonte:** o seletor da tela vem de `Roles.Assignable` e o rótulo de `Roles.ToLabel`; um papel novo
  no futuro não pede mexida na tela, e a `RoleLabel` duplicada da view saiu.
- **Quem redesenha o formulário é o servidor:** quando o POST volta com erro, o nome e o papel atual vêm de nova consulta
  (`SetRoleSummaryAsync`), e não do que o navegador reenviou.
- **Erro de formulário × alerta na lista:** o que a pessoa pode corrigir ali mesmo (papel igual, papel inválido) fica na
  tela; o que não depende dela (usuário sumiu, própria conta, último administrador) volta para a lista.
- **Confirmar o que foi testado:** "deu bom" sem detalhar os passos nem colar o SQL deixa a auditoria e o papel forjado como
  "não informados"; o documento registra exatamente isso.

---

## Revisões de decisões (adicionadas sem apagar o histórico)

### Revisão do D-003 — Estrutura de pastas (02/11/2026, fim da Etapa 2)

- **Decisão original:** solução `CondoPackages`, com `src/CondoPackages.Web` e `tests/CondoPackages.Tests`.
- **Esclarecimento:** `src/` e `tests/` existem como **pastas de solução** (agrupamento lógico dentro do
  `CondoPackages.slnx`, exibido no Solution Explorer do Rider) e **não como diretórios no disco**. O `ls` na raiz do
  repositório mostra o disco: `CondoPackages.Web/`, `CondoPackages.Tests/`, `CondoPackages.slnx` e `docs/` diretamente
  na raiz. O prompt não prescreve estrutura de pastas.
- **Evidência (conteúdo do `.slnx`, colado em 02/11/2026):**

  ```xml
  <Solution>
    <Folder Name="/src/">
      <Project Path="CondoPackages.Web/CondoPackages.Web.csproj" />
    </Folder>
    <Folder Name="/tests/">
      <Project Path="CondoPackages.Tests/CondoPackages.Tests.csproj" />
    </Folder>
  </Solution>
  ```

- **Alternativas consideradas:**
    - A) Manter o layout atual (agrupamento lógico na solução, projetos na raiz do disco) e documentar a distinção.
    - B) Mover os projetos fisicamente para `src/` e `tests/` (exigiria ajustar o `.slnx`, o `ProjectReference` do
      projeto de testes e a configuração do Rider).
- **Decisão (confirmada pelo responsável em 02/11/2026):** alternativa A.
- **Motivo:** mantém a organização visual desejada sem mexer em arquivos de solução e referências, sem perda funcional.
- **Consequências:** na documentação, caminhos de arquivos e comandos usam o disco (`CondoPackages.Web/...`,
  `--project CondoPackages.Web`); `src/` e `tests/` só se referem ao agrupamento na solução. Quem clonar o repositório
  não verá essas duas pastas. Mover os projetos fisicamente continua possível no futuro.

### Revisão do D-015 — Modelo inicial de `Package` (02/11/2026, fim da Etapa 2)

- **Contexto:** o modelo foi proposto sem que o `PROMPT.md` tivesse chegado à conversa. Em 02/11/2026 ele foi comparado
  com o §6.1 do prompt.
- **Resultado:** sem contradição. O modelo atual é um subconjunto coerente dos campos "iniciais sugeridos". Está em
  `CondoPackages.Web/Models/Packages/Package.cs` e `PackageStatus.cs` (namespace `CondoPackages.Web.Models.Packages`).
- **Campos atuais:** `Id`, `Apartment` (máx. 20), `RecipientName` (máx. 200), `ReceivedAtUtc` e `Status` (`Pending`,
  `Delivered`, `Cancelled`). O prompt não define tamanhos; estes foram escolhas da Etapa 2.
- **Campos adiados:**
    - `Carrier`, `TrackingCode`, `Description` — Etapa 4.
    - `ReceivedByUserId` — depende do Identity (Etapas 3 e 4).
    - `DeliveredAt`, `DeliveredByUserId`, `CollectedByName` e o token de concorrência — Etapa 6.
    - Índices úteis às consultas — Etapa 5.
- **`Status` gravado como texto** (`HasConversion<string>()`): o banco fica legível. Custo: renomear um membro do enum
  no futuro exige uma migração de dados.
- **Atenção:** preencher `ReceivedAtUtc` com `DateTime.UtcNow`; o Npgsql rejeita `DateTime` que não seja UTC em
  `timestamp with time zone`.
- **Estado:** continua **provisório** até as Etapas 4 a 6, mas não está mais pendente de comparação com o prompt.

### Confirmação do D-010 — Configuração inline no `OnModelCreating` (02/11/2026)

O prompt não menciona `Data/Infra` nem classes de configuração (o §5 apenas pede organização clara, sem camadas por
formalidade). A decisão é compatível com o prompt. Reavaliar `IEntityTypeConfiguration<T>` (recurso nativo do EF Core,
sem pacote extra) na Etapa 7, quando o `AuditEvent` entrar, ou antes, se o `OnModelCreating` crescer o suficiente para
prejudicar a leitura.

### Revisão de D-012 — String de conexão e User Secrets (03/11/2026, atualizada em 04/11/2026)

- **Mudança (03/11/2026):** a string de conexão de desenvolvimento deixou de ficar no User Secrets, por escolha do
  responsável, que mantém o controle da credencial local por outro meio (o local não foi registrado aqui). Nessa data o
  `UserSecretsId` estava comentado no `.csproj`.
- **Atualização (04/11/2026):** o `UserSecretsId` foi **reativado** no `.csproj` para guardar `Bootstrap:AdminUserName` e
  `Bootstrap:AdminPassword` (D-019). O meio atual da string de conexão local continua não registrado, a pedido do
  responsável; **não foi verificado** se há credencial em arquivo versionado.
- **Mantém-se:** nenhuma credencial em arquivo versionado. A chave continua sendo `ConnectionStrings:Default`, o que
  permite fornecê-la por variável de ambiente (`ConnectionStrings__Default`) na hospedagem.
- **Consequência:** README e ARCHITECTURE descrevem as opções de configuração local sem afirmar qual delas está em uso.
  Histórico anterior preservado.

### Revisão do D-015 — Modelo de `Package` na Etapa 4 (até 08/11/2026)

- **Campos adicionados:** `Carrier` (100), `TrackingCode` (50), `Description` (200) e `ReceivedByUserId` (FK para
  `AspNetUsers.Id`, `Restrict`). Detalhes no D-020. Migração `AddPackageRegistrationFields`.
- **Ocorrência na revisão da migração:** a primeira geração (conteúdo colado) saiu com `onDelete: Cascade`, sem
  `maxLength` nas três colunas novas e com `defaultValue: ""` na coluna não anulável. O `AppDbContext` que estava no
  disco **não correspondia** ao aprovado (faltavam os `HasMaxLength` e o `Restrict`). A migração foi removida **antes de
  aplicar**, o contexto foi corrigido e a migração regenerada. A versão aplicada foi confirmada por relato; seu conteúdo
  final não foi colado. A tabela `packages` estava vazia, então a coluna `NOT NULL` não exigiu tratamento de dados.
- **Continuam adiados:** `DeliveredAt`, `DeliveredByUserId`, `CollectedByName` e o token de concorrência (Etapa 6);
  índices úteis às consultas (Etapa 5).
- **Estado:** o modelo deixa de ser provisório quanto aos campos de cadastro; as Etapas 5 e 6 ainda podem acrescentar
  índices e campos de entrega.

### Nota sobre o D-010 (08/11/2026)

O `OnModelCreating` agora tem cinco propriedades e uma relação. O responsável **prefere `IEntityTypeConfiguration<T>`**
e considerou mais organizado; a mudança é mecânica e não altera o esquema. Mantida a reavaliação na Etapa 7 (entrada do
`AuditEvent`), ou antes, se o método crescer. Nada foi alterado nesta etapa.

### Aprovação do D-022 (08/11/2026)

O responsável confirmou a Etapa 4 e **aprovou o D-022 (alternativa A)** com o rótulo **`Cobertura`**. O estado passou de
**Proposta** para **Fixada**. O valor gravado na coluna `apartment` para a cobertura é `Cobertura`. A alternativa B
(tabela `units`) continua **não aprovada** e fora do escopo. Não há migração prevista.

### Correção do D-022 — faixa de andares (08/11/2026)

O responsável corrigiu a informação de partida: o prédio tem andares **2 a 15** (de `201` a `206` até `1501` a `1506`),
mais a `Cobertura`, e não 10 a 15. Total: **85 opções** (14 × 6 + 1), e não 37. A decisão (alternativa A, lista no
código, validação no servidor, sem migração) **não muda**; muda só a faixa. O responsável confirma que a estrutura
**nunca muda**, o que reforça a escolha da alternativa A.

### Implementação do D-022 (09/11/2026)

Feita em passos pequenos, **sem migração**: (1) `ApartmentCatalog` (lista gerada por laços: andares 2 a 15, finais 01
a 06, mais `Cobertura`; 85 itens); (2) atributo `[ValidApartment]` no parâmetro `Apartment` do ViewModel (validação no
servidor; valor vazio fica com o `[Required]`; o `[StringLength(20)]` do `Apartment` foi removido por ficar
redundante, e a coluna continua `varchar(20)`); (3) `<select>` na view, lendo o catálogo diretamente, com opção vazia
"Selecione…", e `Add` no lugar de `AddRange` no controller.

**Mudança de plano:** o controller **não** alimenta a lista do dropdown. Como a lista é estática, a view a lê direto,
o que evita o erro clássico de esquecer de repopular a lista quando o POST volta inválido. Se a lista vier do banco
(alternativa B), isso precisa ser revisto.

**Verificação (por relato):** requisição forjada com valor `999` recusada pelo servidor, após o reinício do app e depois
da renomeação do D-023. Antes, o `999` chegou a ser aceito; a causa **não foi confirmada** (hipótese: o app em execução
não tinha o código novo). **Estado do D-022: implementado.**

---

### Correção da migração `AddPackageRegistrationFields` (09/11/2026) — revisão do D-020 e do D-015

- **Problema:** o `Up()` da migração aplicada estava **vazio**: o SQL gerado por `dotnet ef migrations script` trazia só o
  `INSERT` em `__EFMigrationsHistory`. O banco tinha as 5 colunas da Etapa 2 e não as da Etapa 4, e o cadastro falhava
  com `column "carrier" of relation "packages" does not exist`. O `has-pending-model-changes` não detectou, porque
  compara o código com o _snapshot_ de migrações, **não com o banco**. Causa provável (não confirmada): arquivos de
  migração apagados à mão em vez de `migrations remove`, o que deixa o _snapshot_ adiantado e a migração seguinte vazia.
- **Correção:** (1) `database update 20261103221634_AddIdentity` (só removeu a linha do histórico); (2) `migrations
  remove`; (3) `migrations add AddPackageRegistrationFields`; (4) conteúdo **colado e revisado**: três colunas
  anuláveis (100, 50 e 200), `received_by_user_id` `NOT NULL`, índice, FK com `Restrict` e nenhum
  `DropTable`/`CreateTable`/`RenameTable`; (5) `defaultValue: ""` da coluna `received_by_user_id` **removido à mão**
  (decisão da Etapa 4: sem valor padrão; a tabela estava vazia, 0 linhas); (6) `database update`.
- **Estado:** aplicada; cadastro refeito com sucesso (**relato**; as consultas de conferência não tiveram a saída colada).
- **Lições:** (a) `has-pending-model-changes` não olha o banco; (b) depois de aplicar uma migração, conferir as colunas
  em `information_schema.columns`; (c) `dotnet ef migrations script <de> <para>` mostra o SQL sem tocar no banco e é a
  revisão mais confiável; (d) nunca apagar arquivos de migração à mão: usar `migrations remove`; (e) em migração, o
  relato não substitui o conteúdo colado.

### Correção do D-023 — a tabela é `deliveries` (12/11/2026)

- **Fato verificado em 11/11/2026 (saídas coladas):** `AppDbContext` com `e.ToTable("deliveries")`; `grep` em
  `Migrations/` mostrando a migração `20261110223256_RenamePackagesTableToDeliveries` (com `RenameTable` de `packages`
  para `deliveries` e operações sobre índices e chaves da tabela); `ToTable("deliveries")` no _snapshot_;
  `information_schema.tables` listando `deliveries` e **não** `packages`; `has-pending-model-changes` sem mudanças.
  O projeto tem **4 migrações**: `InitialCreate`, `AddIdentity`, `AddPackageRegistrationFields` e a de renomeação.
- **O que estava errado:** o D-023, o HANDOFF e o checkpoint parcial da Etapa 5 afirmavam que a tabela continuava
  `packages`, que "não houve migração de renomeação" e que o `AppDbContext` tinha `ToTable("packages")`. A ordem dos
  eventos que levou a isso não foi reconstituída.
- **Impacto:** em SQL manual usar `deliveries`; o `DELETE` dos dados de teste passa a ser
  `DELETE FROM deliveries WHERE recipient_name LIKE 'Teste %';`. Os dados foram preservados pelo `RenameTable`.
- **Pendente:** o conteúdo completo da migração de renomeação não foi revisado numa conversa; conferir com
  `dotnet ef migrations script AddPackageRegistrationFields RenamePackagesTableToDeliveries --project CondoPackages.Web`.
- **Lição:** um documento (ou um relato) não é o estado real; conferir a pasta `Migrations/` e o banco.

### Revisão do D-024 — fechamento da Etapa 5 (12/11/2026)

- **Estado:** **Fixada.** Itens 3 a 7 **aprovados pelo responsável** em 12/11/2026. Os itens 9 a 17 abaixo resolvem os
  "pontos em aberto" do D-024 e foram aprovados na mesma data.
- **Decisões acrescentadas:**
  9. **Busca única** (`search`): `EF.Functions.ILike` "contém" em `Apartment` **ou** `RecipientName`. Só `Trim` (o cadastro
     também só faz `Trim`; colapsar espaços internos faria a busca não achar nomes gravados com espaço duplo). Os
     curingas `%`, `_` e `\` são escapados (`ESCAPE '\'`); sem isso, buscar `%` devolveria tudo.
  10. **Período:** "de" e "até" são **dias no horário de Brasília** (`America/Sao_Paulo`), convertidos para UTC por
      `CondominiumTime.StartOfDayUtc`: `ReceivedAtUtc >= início do dia "de"` e `ReceivedAtUtc < início do dia seguinte ao
      "até"` (as duas pontas inclusivas). Tratamento de bordas: dia sem meia-noite (horário de verão, como 04/11/2018:
      sem a guarda, `ConvertTimeToUtc` lança `ArgumentException`) e `DateOnly.MaxValue` (o `AddDays(1)` estoura; o limite
      superior é simplesmente omitido). **Alternativa descartada:** filtrar pela data em UTC, que empurra para o dia
      seguinte as encomendas recebidas entre 21h e 23h59 em Brasília. O `DateTime` enviado ao Npgsql tem `Kind = Utc`
      (exigido pelo `timestamptz`).
  11. **Exibição:** a data da lista aparece em horário de Brasília (`CondominiumTime.ToLocal`), com o cabeçalho
      "Recebida em (Brasília)".
  12. **Validação:** `From` maior que `To` ignora o período e mostra uma mensagem (erro do formulário, chave vazia no
      `ModelState`); valor inválido de campo (binder) é ignorado com um aviso genérico em português, sem expor a mensagem
      em inglês do binder; `page` menor que 1 vira 1 e maior que o total vira a última página (`Math.Clamp`).
  13. **Estados vazios distintos:** "Nenhuma encomenda registrada ainda" (sem filtros) e "Nenhuma encomenda encontrada
      com esses filtros" (com link para limpar).
  14. **Redirect do cadastro:** continua voltando ao `Create` (registro em sequência).
  15. **Índices adiados:** `ILIKE '%texto%'` não usa um índice B-tree comum e o volume é baixo; reavaliar com `EXPLAIN` se
      o volume crescer (por exemplo, índice de trigramas com `pg_trgm`).
  16. **Correção do `PagedResponseOffSet`:** a guarda duplicada de `pageSize` passou a validar `pageNumber`.
  17. **Nome do tipo:** o código mantém `PagedResponseOffSet`; os documentos passam a segui-lo (o texto histórico do D-024
      usa `PagedResponseOffset`). Renomear é opcional e vai em commit próprio.
- **Verificação:** `dotnet build` e `has-pending-model-changes` com saída colada (11/11/2026). O restante do 5a e do 5b foi
  confirmado **por relato** ("deu bom"); **o SQL do console não foi informado**. O assistente testou a lógica de fuso
  (console .NET 8) e a renderização da view (app MVC mínimo) fora do projeto; o controller real não foi compilado por ele.
- **Pendência registrada:** o `DeliveriesController` enviado em 11/11/2026 ainda usava `CreatePackageViewModel` e
  `AddRange`, e o `grep` pelos nomes de ViewModel não retornou nada (relato); não esclarecido. Ver `STEP-05.md`, seção 7.
- **Próximo:** Etapa 6 (cancelamento é a exclusão lógica; colunas de quem entregou e de quem cancelou na `Delivery`,
  a decidir no passo 6.1).

### Revisão do D-002 e do D-008 — .NET 11 e EF Core 11 (23/11/2026)

- **Estado:** Fixada (decisão do responsável, confirmada em 23/11/2026). A data exata da atualização não foi
  registrada: os documentos de 15/11/2026 ainda descreviam `10.0.x`.
- **Contexto:** o D-002 fixou o .NET 10 (LTS) e dizia que o .NET 11 não seria usado (na época só havia prévia). O
  .NET 11 foi lançado em 10/11/2026 como STS (dois anos de suporte). O responsável atualizou o projeto para `net11.0`;
  os `.csproj` anexados em 23/11/2026 mostram `Npgsql.EntityFrameworkCore.PostgreSQL`,
  `Microsoft.EntityFrameworkCore.Design`, `Microsoft.AspNetCore.Identity.EntityFrameworkCore` e `EFCore.NamingConventions`
  em `11.0.0`, sem trava exata, e o projeto de testes também em `net11.0`.
- **Fonte:** página oficial de política de suporte do .NET (dotnet.microsoft.com/platform/support/policy/dotnet-core),
  consultada em 23/11/2026: .NET 11 (STS) e .NET 10 (LTS) têm o mesmo fim de suporte, 14/11/2028.
- **Decisão:** manter .NET 11 e EF Core 11. Onde os documentos dizem "ASP.NET Core 10" ou provedor Npgsql 10.x (D-008),
  vale a pilha 11.
- **Consequências:**
  - A pendência "versões exatas diferentes (`[10.0.3]`/`[10.0.15]`), alinhar antes da Etapa 9" fica **superada**: os
    quatro pacotes estão em `11.0.0`.
  - **A verificar antes do 7.2:** a versão do `dotnet-ef` global (era 10.0.14, D-013) frente ao `Design` 11.0.0.
  - **Etapa 10:** confirmar o suporte ao .NET 11 no Render (runtime ou imagem Docker).
  - Não se sabe se o `dotnet test` de 22/11/2026 (6 de 6) já rodava em `net11.0`.
  - Migrações já aplicadas não mudam. HANDOFF §2, §3 e §10, PROGRESS e ARCHITECTURE seguem a atualizar.

### Confirmação da Etapa 6 e divergências da retomada (23/11/2026)

- **Confirmação:** o responsável confirmou a Etapa 6 em 23/11/2026 (critérios atendidos em grande parte por relato; ver
  `checkpoints/STEP-06.md`). O `ROADMAP.md` foi atualizado.
- **Divergências encontradas ao cruzar documentos e código nesta retomada:**
  1. Projeto em `net11.0` e pacotes `11.0.0`, com os documentos em .NET 10 (ver a revisão do D-002 e do D-008).
  2. Bug no `IdentityBootstrap` (ver a correção do D-019).
  3. A premissa "um único `SaveChanges`" não vale para o `Create` (ver o D-028, item 5).
  4. `ROADMAP.md` ainda mostrava a Etapa 6 "em andamento" (corrigido).
  5. Menores: o `POST Cancel` usa `delivery.Id` (e não `id`) em `SetDeliverySummary`, o que é equivalente, mas o texto do
     STEP-06 e do HANDOFF diz `id`; `coverlet.collector` está em 10.1.1 no código e 10.1.0 nos documentos; o
     `Index.cshtml` não foi enviado nesta rodada; `UseAuthentication()` continua ausente (hipótese já registrada).

### Correção do D-019 — verificação do papel no bootstrap (23/11/2026)

- **Problema:** em `IdentityBootstrap.RunAsync`, o `if` logo depois de `AddToRoleAsync` testava `createResult.Succeeded`,
  que ali é sempre verdadeiro (a criação já tinha dado certo, senão o método teria saído antes). A remoção do usuário e o
  log de erro nunca executavam, e o `roleResult` nunca era lido. Se a atribuição do papel falhasse, o usuário ficaria sem
  papel e o bootstrap seguinte falharia no `CreateAsync` (nome duplicado): sem administrador funcional. Causa informada
  pelo responsável: bloco copiado sem ajuste.
- **Correção:** `if (!roleResult.Succeeded)`, uma linha.
- **Estado:** correção fornecida em 23/11/2026 e **aplicada e commitada** (confirmado pelo responsável em 27/11/2026, sem saída colada). O ramo não é
  exercitável pela aplicação em execução (já existe um `Admin`, e o método sai em `admins.Count > 0`); a cobertura real
  exigiria um teste de integração com o `UserManager` (Etapa 9).
- **Relação com a Etapa 8:** criar o usuário e atribuir o papel são duas gravações separadas; o `DeleteAsync` do bootstrap
  é uma compensação, não uma transação (hipótese da Etapa 8 mantida).

### Decisão sobre o D-026 na Etapa 7 (23/11/2026)

- **Decisão:** **não** criar `DeliveryService` na Etapa 7. Com o D-028, a auditoria não pede mais do que o controller
  aguenta (poucas linhas por action e a transação explícita do `Create`), então o gatilho do D-025 (item e), "só se a
  Etapa 7 pedir mais", não foi atendido.
- **Ponto de decisão:** ao fim do 7.5, com o código real, reavaliar a duplicação `Deliver`/`Cancel`; extrair só se a
  orquestração das três actions for de fato a mesma.
- **`TimeProvider`:** adiado até existir um service que leia o relógio.
- **Etapa 8:** o `UserAdministrationService` tem gatilho mais firme (`UserManager`, `RoleManager`, transação, regra do
  último administrador, auditoria); a decisão fica para lá.
- **Estado do D-026:** continua **Proposta** (não aprovada como um todo); apenas a parte da Etapa 7 foi decidida.
- **Resultado do ponto de decisão (27/11/2026):** com as três actions auditadas e o `DeliveriesController` real à vista, o
  responsável concordou em **não extrair**. `GET Deliver` e `GET Cancel` são idênticos, exceto pelo ViewModel; `POST
  Deliver` e `POST Cancel` diferem em seis pontos (ViewModel, campo lido, método `Try`, fábrica do evento, mensagem de
  sucesso e `id` × `delivery.Id`); o `Create` é de outra natureza (transação explícita). Até aqui a divergência entre os
  gêmeos foi só cosmética, e o custo é de cerca de 50 linhas repetidas num controller de uns 230.
- **Gatilhos para reabrir:** (1) uma quarta transição (por exemplo, a correção de entrega por engano); (2) o teste de
  consistência do 7.7 ficar pesado de montar com o controller (`HttpContext` e `TempData` falsos); (3) a Etapa 8 criar o
  `UserAdministrationService` e fazer sentido padronizar.

### Nota sobre o D-010 (23/11/2026)

- **Decisão (aprovada):** mover a configuração das entidades para classes `IEntityTypeConfiguration<T>` em
  `Data/Configurations/` (`DeliveryConfiguration` e, depois, `AuditEventConfiguration`), com
  `modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly)` **depois** de `base.OnModelCreating`.
- **Como:** passo próprio, o **7.2a**, antes de criar o `AuditEvent`. O esquema **não muda**: depois de mover, o comando
  `dotnet ef migrations has-pending-model-changes --project CondoPackages.Web` deve acusar **nenhuma mudança** (ele compara
  o código com o _snapshot_).
- A partir do 7.2a isto substitui a configuração inline do D-010, que fica como histórico. **Ainda não implementado.**
- _(Corrigido em 29/11/2026: o registro é **manual**, com `ApplyConfiguration(new ...)`, e não por
  `ApplyConfigurationsFromAssembly`; ver a revisão do D-010 abaixo.)_

### Testes de integração com Testcontainers na Etapa 7: declinados por ora (28/11/2026)

- **Proposta (opção A do 7.7):** `Testcontainers.PostgreSql` + `WebApplicationFactory<Program>` + NUnit, com testes do
  controller contra PostgreSQL real: caminho feliz (`Create` e `Deliver`) e falha da auditoria (`Create`, `Deliver` e
  `Cancel`), forçada por uma `CHECK (false) NOT VALID` em `audit_events`.
- **Decisão do responsável (28/11/2026):** **declinar por ora**, por custo × benefício (pacotes novos, Docker ligado nos
  testes e complexidade para um projeto de uma pessoa). O código preparado **não entra no repositório**; os pacotes
  `Microsoft.AspNetCore.Mvc.Testing` e `Testcontainers.PostgreSql` **não** são adicionados e o `Program.cs` não ganha
  `public partial class Program;`. O D-025 (item f, sem Testcontainers) continua valendo.
- **O que fica sem cobertura automatizada:** a atomicidade da auditoria no `Create`, no `Deliver` e no `Cancel` (ordem dos
  `SaveChanges` e `nowUtc` único). **Evidência existente:** a prova manual da falha no `Create` (por relato); o desenho
  (um `SaveChanges` em `Deliver` e `Cancel`, transação explícita no `Create`); os `SELECT`s colados dos três caminhos
  felizes; os 10 testes unitários (fábricas e guarda `RequiredId`). A prova manual da falha no `Deliver` e no `Cancel`
  **não foi executada**.
- **Risco aceito:** uma regressão futura na ordem dos `SaveChanges` ou no `nowUtc` passa sem alarme. Os dois bugs reais da
  etapa (`entity_id = '0'` e o `nowUtc` duplicado) passaram pelos testes unitários e só apareceram nos `SELECT`s.
- **Quando reabrir:** (1) Etapa 9, quando os testes de autenticação e autorização exigirem `WebApplicationFactory`;
  (2) antes do deploy (Etapa 10); (3) ao mexer de novo no fluxo (quarta transição ou os gatilhos do D-026).
- **Notas técnicas para quando reabrir (aprendidas no desenho):**
  - Subir o host com ambiente `Testing`: o `UserSecretsId` do projeto Web faria os User Secrets (e a connection string de
    desenvolvimento) sobrescreverem a do contêiner. Manter uma trava que confere a connection string antes de qualquer
    teste.
  - Passar a connection string com `UseSetting("ConnectionStrings:Default", ...)`, sem substituir o `DbContextOptions`
    (perderia o `UseSnakeCaseNamingConvention`).
  - Migrar com um contexto avulso **antes** de criar o host: o `Program.cs` roda o `IdentityBootstrap` ao subir.
  - Forçar a falha com `ALTER TABLE audit_events ADD CONSTRAINT ... CHECK (false) NOT VALID` (removida no `TearDown`);
    ler com `AsNoTracking`; dar `RequestServices` ao controller para o `TempData` no caminho feliz; sem paralelismo na
    classe de testes.

### Confirmação da Etapa 7 (28/11/2026)

- **Confirmação:** o responsável confirmou a Etapa 7 em 28/11/2026, em grande parte por relato e **com a ressalva do critério
  2** (falha de auditoria sem gravação parcial): atendido por desenho e provado por falha forçada só no `Create`, sem
  teste automatizado. O `checkpoints/STEP-07.md` registra a evidência e o que não foi executado.
- **Desvio em relação ao PROMPT, seção 12:** a lista de testes inclui "consistência transacional entre alteração de
  negócio e auditoria" e "falha de auditoria sem persistência parcial da operação". O texto manda preferir um PostgreSQL
  de teste isolado ("Testcontainers se for viável, ou outra estratégia documentada") e não introduzir infraestrutura
  desproporcional. Com os testes de integração declinados, a "estratégia documentada" é a evidência manual, o desenho e os
  `SELECT`s colados, e esses dois itens ficam **sem teste automatizado**. Aceito pelo responsável.
- **`PROMPT.md`:** a versão enviada em 28/11/2026 é idêntica à anterior. Ela diz "ASP.NET Core 10" (a pilha agora é .NET
  11, revisão do D-002). Recomenda-se uma nota de vigência no topo, sem alterar o corpo.
- **`ARCHITECTURE.md`:** refeito em 28/11/2026 (estava parado na Etapa 3). Corrigiu também o pipeline: o `Program.cs` não
  chama `UseAuthentication()` explicitamente, ao contrário do que o documento antigo afirmava.
- **Nota técnica para os testes de integração, se voltarem:** o PostgreSQL de desenvolvimento é a versão 18.x (Alpine); a
  imagem do contêiner de teste deve ser alinhada a ela (a proposta de 28/11 usava `postgres:17-alpine`).

---

### Revisão do D-010 (29/11/2026): configurações registradas uma a uma

- **Decisão (responsável, 29/11/2026):** as classes `IEntityTypeConfiguration<T>` de `Data/Configurations/` continuam,
  mas são registradas **manualmente** no `OnModelCreating`, com `modelBuilder.ApplyConfiguration(new XConfiguration())`
  depois de `base.OnModelCreating`. **Não** se usa `ApplyConfigurationsFromAssembly`.
- **Motivo:** preferência por registro explícito, sem varredura do assembly. O código já era assim desde o 7.2a; a
  nota de 23/11/2026 e os registros que citavam `ApplyConfigurationsFromAssembly` estavam desatualizados.
- **Consequência:** toda configuração nova precisa ser registrada no mesmo passo em que a classe é criada. O
  esquecimento não gera erro: a entidade seria mapeada por convenção (por exemplo, sem os limites de tamanho). A defesa
  é revisar o script de cada migração antes de aplicar.

## Decisões pendentes (a confirmar com o responsável pelo condomínio, em etapas futuras)

- Política de retenção e exclusão de dados (LGPD) — o prazo **não** será inventado.
- Quem pode consultar os registros e por quanto tempo.
- ~~Fuso horário do condomínio para exibição (armazenamento em UTC).~~ — **resolvido em 12/11/2026** para o filtro e a
  exibição da listagem (`America/Sao_Paulo`, fixo em `CondominiumTime`). Em aberto: torná-lo configurável e garantir o
  `tzdata` na produção (Etapa 10).
- Estratégia de backup e plano de hospedagem (Etapa 10).
- ~~Rótulo da cobertura (D-022)~~ — **resolvido em 08/11/2026:** `Cobertura`.
- Retomada dos testes automatizados e escolha da estratégia de banco de teste (D-021) — **parcialmente resolvido em 15/11/2026:** para a Etapa 6, o D-025 (item f) fixa 4 testes unitários sem banco; os 9 testes do ViewModel e a estratégia de banco de teste (se um dia for necessária) seguem pendentes, com revisão antes da Etapa 9.
- **Chave de idempotência para o `Create` (adiada em 20/11/2026):** coluna com índice único, migração e tratamento da repetição,
  só se aparecer duplicidade real. Reavaliar na revisão de segurança (Etapa 9).
- **Como corrigir uma entrega registrada por engano (D-025):** `Delivered` é estado final e não há caminho pela interface; a correção hoje seria SQL direto, que a auditoria da Etapa 7 não registraria. Decidir com o responsável pelo condomínio (candidata: operação administrativa excepcional, exclusiva do `Admin`, com justificativa e auditoria, na Etapa 8 ou 9).
- **Funcionário que registrou ou entregou, na listagem (pedido de 20/11/2026):** a coluna "Retirado por" (`CollectedByName`)
  foi decidida e implementada no 6.5d (21/11/2026). Mostrar o funcionário exige join com `AspNetUsers` (hoje só há o `Id`)
  e só vale a pena com contas por porteiro: reavaliar nas Etapas 7 e 8. O botão "Editar" não está no escopo (estados
  finais, D-025).
- **Serviços, relógio injetado e relatório mensal (propostas de 21/11/2026):** ver D-026 e D-027, **não aprovadas**. A
  pergunta do critério do relatório (recebidas, entregues ou com movimento no mês) continua sem resposta.
- ~~**Contas dos porteiros (intenção do responsável, 21/11/2026)**~~ **decidido em 29/11/2026 (D-029):** o `Admin` cria
  `Operator` e `Admin`; senha temporária gerada, com troca obrigatória no primeiro acesso (`MustChangePassword`);
  desativação pelo bloqueio nativo (`LockoutEnd = UserLockout.DeactivatedUntil`, revisto no 8.4b) com derrubada da
  sessão; regra do último administrador;
  transação explícita para a criação (hipótese confirmada por relato no 8.4d). Em aberto: recuperação por SQL (Etapa 10); o texto da
  mensagem de login para conta desativada foi resolvido no 8.5 (06/12/2026).
- **Auditoria (D-028, 23/11/2026):**
  - **Teste de consistência e de falha sem gravação parcial:** exige PostgreSQL real; **declinado por ora em
    28/11/2026** (ver a decisão sobre testes de integração); reabrir na Etapa 9 ou antes do deploy.
  - **Retenção:** `Reason`, `UserId` e os JSON do `AuditEvent` entram na política de retenção/LGPD pendente; nenhum prazo
    será inventado.
  - **Reforço no banco** (`REVOKE UPDATE, DELETE` ou trigger): avaliar na Etapa 10, quando houver um papel de banco próprio
    da aplicação (hoje o desenvolvimento usa `postgres`).
- **Funcionário que registrou ou entregou (atualização de 23/11/2026):** a página de auditoria (7.6) mostrará quem agiu,
  por join com `AspNetUsers`; a **listagem** de encomendas continua sem essa coluna (reavaliar nas Etapas 7 e 8).
- **D-026 (atualização de 23/11/2026):** a parte da Etapa 7 está decidida (sem `DeliveryService`, reavaliação ao fim do
  7.5); a Etapa 8 e o D-027 seguem em aberto. **Atualização de 29/11/2026:** a parte da Etapa 8
  (`UserAdministrationService`, sem interface) foi aprovada no D-029; o restante do D-026 e o D-027 seguem **não aprovados**.
- **.NET 11 (revisão do D-002, 23/11/2026):** `dotnet-ef` 11.0.0 conferido em 24/11/2026 (resolvido); resta o suporte ao
  .NET 11 no Render (Etapa 10).
- ~~**Bootstrap (correção do D-019, 23/11/2026):** confirmar a aplicação do `roleResult`, o `dotnet build` e o commit.~~ **Resolvido em 27/11/2026** (aplicada e commitada, por relato).
- **Auditoria (27/11/2026):**
  - A consulta de duplicidade de eventos (`GROUP BY ... HAVING count(*) > 1`) **veio vazia em 28/11/2026** (por relato);
    o teste das duas abas com a auditoria ligada continua sem saída colada.
  - ~~7.6b~~ **concluído em 27/11/2026** (view e link no menu; commit e push feitos, por relato).
  - A guarda chama-se `RequiredId` no código (o texto original dizia `RequireId`); é só nome e não bloqueia.
- **Prova manual da falha da auditoria no `Deliver` e no `Cancel` (28/11/2026):** não executada (só a do `Create` foi
  feita, por relato). A Etapa 7 foi **confirmada sem essa prova** (28/11/2026); o `STEP-07` registra "não verificada".
- **Etapa 8 (29/11/2026):**
  - **Nenhuma conta real antes do 8.7:** `MustChangePassword` é gravado, mas nada o aplica até lá (D-029).
  - ~~**Mensagem de login para conta desativada**~~ **resolvido em 06/12/2026 (8.5)**, e **recuperação por SQL** quando não houver `Admin` funcional (o
    bootstrap conta administradores desativados): decidir na Etapa 10.
  - **Alterar a própria senha não gera evento de auditoria** (não está na lista aprovada): decidir à parte se vale a pena.
  - ~~**Intervalo de revalidação do cookie** (padrão que conheço: 30 minutos) e o bloqueio nativo no `PasswordSignInAsync`:
    confirmar na documentação oficial no 8.5.~~ **Resolvido em 06/12/2026 (8.5):** padrão de 30 minutos confirmado e
    escolhido 1 minuto; o bloqueio nativo foi provado no teste manual.
  - ~~**Rótulo dos papéis (aberto desde 06/12/2026):** `Roles.ToLabel` devolve "Admin"/"Operator", os documentos diziam
    "Administrador"/"Operador" e a `Index.cshtml` tem uma `RoleLabel` própria.~~ **Resolvido em 06/12/2026 (8.6):** vale o
    que está no código, "Admin"/"Operator" em `Roles.ToLabel`; a `RoleLabel` da `Index.cshtml` foi removida e a view usa
    `Roles.ToLabel`. O `RolesTests` só testa `Roles.Assignable`: nenhum teste protege o rótulo.
  - **Convenção (06/12/2026):** um tipo por arquivo, com o nome do arquivo igual ao do tipo.
  - **Sem prova manual do `LastFunctionalAdmin`** (opcional pulado no 8.5d e não informado no 8.6c): a regra pura tem
    testes, a contagem do serviço não. Risco aceito.
  - **`ARCHITECTURE.md`:** conferir no disco se é a versão refeita em 28/11/2026 (a enviada em 29/11/2026 era a antiga) e
    atualizá-la no fechamento da Etapa 8.
  - **Corrigido no 8.2:** a página de auditoria não mostrava o usuário que agiu (D-029, divergência 1); a pendência
    "Funcionário que registrou ou entregou" referente à **página de auditoria** está resolvida (a **listagem** de
    encomendas continua sem essa coluna).
- **Reorganização futura da estrutura de pastas (intenção do responsável, 29/11/2026).** O responsável pretende pedir ao
  GitHub Copilot uma refatoração da organização de diretórios e pastas, para deixar o projeto mais limpo. **Ainda não
  decidida nem planejada; não faz parte da Etapa 8.** Quando for feita, deve ser uma mudança **sem alteração de
  comportamento**, em ramo e PR próprios, e revisada pelo responsável. A refatoração **não pode violar** o que está
  decidido:
  1. **Valores gravados no banco como texto não podem ser renomeados.** `AuditAction` (coluna `action`), `DeliveryStatus`
     (coluna `status`) e as constantes de `AuditEntityTypes` (`"Delivery"`, `"User"`) estão gravados nas linhas
     existentes. Renomear um membro do enum ou uma constante quebraria os dados antigos sem erro de compilação.
  2. **Nomes de tabelas, colunas e constraints não mudam** (snake_case; tabelas do Identity em PascalCase, D-017).
  3. **Migrações já aplicadas não têm o conteúdo alterado.** Mudar namespace ou pasta de entidades pode alterar o
     snapshot: depois da refatoração, rodar `dotnet ef migrations has-pending-model-changes` (esperado: nenhuma mudança).
     Se acusar mudança, **não** aplicar nenhuma migração gerada sem revisar o script (risco de `DROP`/`CREATE`).
  4. **Configurações do EF continuam registradas uma a uma** no `OnModelCreating` (revisão do D-010, 29/11/2026), e não
     por varredura do assembly.
  5. **Sem novas camadas** (interfaces, repositórios, "application/domain/infrastructure") **sem decisão registrada**
     (D-029, item 7 e adendo; D-026 e D-027 não aprovados). Manter **dois projetos** (`CondoPackages.Web` e
     `CondoPackages.Tests`).
  6. **Ordem do pipeline no `Program.cs`:** `UseRouting`, depois `UseAuthentication`, depois `UseAuthorization`.
  7. **Autorização:** sem política global; cada controller com o seu `[Authorize]`; `AuditController` e o futuro
     `UsersController` só para `Admin`.
  8. **Transações e tempo:** transação explícita onde há mais de um `SaveChanges`, e uma única variável `nowUtc` por
     operação (D-028 e D-029).
  9. **Verificação mínima ao final:** `dotnet build` verde, `dotnet test` com **todos** os testes passando (20 em
     29/11/2026, ou o total vigente), `has-pending-model-changes` sem mudanças e um login real do administrador.
  - **Sugestão:** quando chegar a hora, registrar esses nove pontos no arquivo de instruções do repositório para o Copilot
    (`.github/copilot-instructions.md`, recurso que conheço do GitHub Copilot; **confirmar na documentação oficial**),
    e dividir o pedido em PRs pequenos (por exemplo, um por pasta).
