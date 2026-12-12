# Handoff — retomada em nova conversa

_Última atualização: 11/12/2026._ **Etapas 1 a 9 concluídas** (a 9 em 11/12/2026, em grande parte por relato; ver `checkpoints/STEP-09.md`). **A próxima é a Etapa 10** (preparação e implantação no Render), começando pelo 10.1 (decisões e
pesquisa na documentação oficial). Pilha **.NET 11 / EF Core 11**. Último `dotnet test` com saída colada: **31 de 31** (06/12/2026); o 9.4
acrescentou 3 execuções (`AuthorizationRulesTests`), **sem relato** do resultado.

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
  cookies, NUnit, Git; Render como opção de hospedagem (Etapa 10). Sem frontend separado, API independente, microsserviços,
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

- Funciona: login e papéis; cadastro, listagem com filtros e paginação, entrega e cancelamento de encomendas (com `xmin` e
  auditoria); página de auditoria (só `Admin`); usuários (listar, criar, desativar, reativar, trocar papel, **redefinir senha
  pelo `Admin`**); alterar a própria senha (8.7a); troca forçada da senha temporária por filtro global (8.7b). O 8.7 inteiro
  foi exercitado em 09/12/2026 (por relato): redefinição, login com a temporária, troca forçada, troca, sessão derrubada e
  recusa da própria conta. A auditoria da redefinição foi confirmada por SQL.
- **Não existe:** testes de integração (declinados, D-028), relatórios, `services` para
  encomendas (a orquestração delas fica nos controllers).
- **Contas reais:** a condição do D-029 (8.7 validado) foi cumprida; a decisão de criar contas reais é do responsável.
  Ressalvas: o administrador do `IdentityBootstrap` **não** é obrigado a trocar a senha (decisão de 09/12: manter; reavaliar
  na Etapa 10) e a senha de desenvolvimento foi compartilhada em conversa. Hoje existem o administrador do bootstrap e
  contas de teste (`porteiro1`, `Operator`).
- Banco de desenvolvimento: PostgreSQL 18.6 em Docker (`localhost:5432`, `condopackages_dev`, usuário `postgres`, só
  desenvolvimento). 7 migrações aplicadas (até `AddMustChangePassword`); o 8.7 não criou migração. O banco foi recriado antes
  de 08/12/2026 (a auditoria recomeça no id 1). Detalhes de modelo e fluxo: `ARCHITECTURE.md`.
- **Ajustes pós-Etapa 9 (11/12/2026, por relato):** nova Home (busca de pendentes, contagem e pendente mais antiga; `HomeController` com `AppDbContext`) e `_Layout.cshtml` sem o CSS duplicado e sem o resto do link de Privacidade.
- **Etapa 9 (D-030):** política de *fallback* (autenticado) e `AutoValidateAntiforgeryToken` globais; página de auditoria
  corrigida (usuário e alvo); só o tema Flatly no layout; página `Privacy` removida; `GET Deactivate` recusa a própria conta;
  roteiro manual (bloqueio, papel forjado, `LastFunctionalAdmin`, logout, `Operator`) por relato.
- Testes (31 execuções + 3 do 9.4, sem relato): `DeliveryTransitionsTests` (7, com a guarda `RequiredId`), `AuditEventsTest` (10),
  `LastAdministratorRuleTests` (6), `UserStatusExtensionsTests` (5), `TemporaryPasswordGeneratorTests` (2), `RolesTests` (1), `AuthorizationRulesTests` (3, reflexão sobre os controllers).
  Só lógica pura; os `ToString` com senha não têm teste (proposto e recusado em 10/12/2026).

## 4. Convenções e lições que valem no dia a dia

**Código**

- **Um tipo por arquivo**, com o nome do arquivo igual ao do tipo. Resultados do serviço são **unions** (uma por operação),
  consumidas por `switch` com braço final `_ => throw new UnreachableException(...)`.
- **O serviço é a fronteira do Identity:** traduz os códigos de erro e registra os inesperados no log; controllers só
  conhecem o vocabulário próprio. Transação explícita onde há mais de um `SaveChanges`; **uma variável `nowUtc` por operação**.
- **Um modelo por direção:** ViewModel de entrada (request) só com o que a pessoa digita; modelo de saída (response) separado
  e nunca parâmetro de action. Um `record` imprime todas as propriedades no `ToString`: **sobrescrever** em todo modelo que
  tenha senha (`UserCreated`, `UserCreatedViewModel`, `LoginViewModel`, `ChangePasswordViewModel`, `PasswordReset`,
  `PasswordResetViewModel`).
- **Senha temporária:** só aparece na resposta do POST que a cria, sem redirecionar, sem `TempData` e com `[ResponseCache(NoStore
  = true, Location = ResponseCacheLocation.None)]` (que só escreve cabeçalhos). Vale também para a redefinição pelo `Admin` (8.7c); F5 nessa página reenvia o POST e gera
  outra senha (a tela avisa).
- Trocar a senha troca o `security_stamp`: depois de `ChangePasswordAsync`, **reemitir o cookie** com `RefreshSignInAsync`. O
  Identity não proíbe repetir a senha atual: a regra "nova ≠ atual" é nossa.
- Filtro global, e não middleware, para a troca forçada (o middleware pegaria os arquivos estáticos). Todo controller novo
  precisa do seu `[Authorize(Roles = ...)]`: a política de *fallback* (autenticado) e o `AutoValidateAntiforgeryToken` globais (D-030)
  cobrem o esquecimento, mas não substituem o papel. Os arquivos estáticos são liberados com `MapStaticAssets().AllowAnonymous()` (sem isso, a tela de login fica sem CSS).
- A ordem do pipeline é `UseRouting`, `UseAuthentication`, `UseAuthorization` (trocar faz o login "funcionar" e toda página
  protegida redirecionar ao login).
- Atributos de validação em record posicional vão nos parâmetros (`[param: ...]`), nunca `[property: ...]`; o rótulo
  (`[property: Display]`) fica na propriedade. `@` literal no Razor é `@@`. O filtro de ação não pode se chamar `Action`
  (valor de rota do MVC). `Add` não acessa o banco: `AddAsync` é desnecessário.
- Uma configuração nova do EF precisa ser registrada à mão no `OnModelCreating` (D-010).

**Banco e migrações**

- Revisar o conteúdo de **toda** migração antes de aplicar (`dotnet ef migrations script <de> <para>`); depois conferir as
  colunas em `information_schema.columns`. `has-pending-model-changes` compara com o snapshot, não com o banco, e não detecta
  migração vazia. Nunca apagar migração à mão: usar `dotnet ef migrations remove` (só se ainda não aplicada).
- Token de concorrência no Npgsql: `[Timestamp]` num `uint` (o `IsRowVersion()` gerou uma coluna real). O nome da coluna vem do
  nome da propriedade. `timestamptz` exige `DateTime` com `Kind = Utc`.
- `<input type="date">` precisa de `yyyy-MM-dd` no `value`. `maxlength` limita texto; `max` não.
- O `.gitignore` ignora pastas chamadas `packages`: não crie pastas com esse nome.

**Método**

- Documento não é estado real: **confira o código**, não só o texto. Saída vazia de comando precisa ser entendida antes de
  concluir. Um teste só protege uma decisão se falhar quando ela for violada. Um `[TestCase]` com dois casos conta duas
  execuções.
- A senha de desenvolvimento foi compartilhada em conversa: não reutilizá-la fora da máquina local.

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
(D-028); testes de integração declinados (D-028); `UserAdministrationService` concreto, sem interface, resultados em union,
nenhuma conta real antes do 8.7 (D-029; condição cumprida em 09/12/2026); D-030 (Etapa 9: fallback autenticada, antifalsificação global, teste de autorização por reflexão; integração segue declinada). **D-026 (fora da Etapa 8) e D-027 são propostas não aprovadas: não implementar.**

## 7. Pendências

Em `PROGRESS.md` (higiene do código, documentação, testes e segurança, implantação, riscos aceitos). Mais antigo e útil
lembrar: a reorganização de pastas pelo Copilot tem **nove travas** registradas no `DECISIONS.md` e será feita num refactor
**depois do MVP** (inclui mover os 10 tipos de resultado de `Models/Users` para `Services/Users`).

## 8. Próxima tarefa concreta

**Primeiro, na conversa nova:** confirmar o `AllowAnonymous` dos estáticos (sair, abrir `/Account/Login` e ver a tela estilizada; `curl` em `/css/flatly.min.css`, `/lib/bootstrap/dist/css/bootstrap.min.css` e `/js/site.js`, todos 200). A aplicação e o resultado **não foram relatados**.

**Depois, Etapa 10 — Preparação e implantação (Render), passo 10.1 (decisões e pesquisa; nada de implementar antes da aprovação).** O responsável optou por publicar o MVP **antes** do módulo de chaves (11/12/2026) e tem uma ideia própria de publicação: perguntar qual é e comparar com o Render.
Consultar a documentação **oficial atual** do Render (plano gratuito, suspensão e partida a frio, persistência, expiração e backups do
PostgreSQL gratuito, suporte ao .NET 11) e diferenciar o confirmado, a limitação conhecida e o que só o painel mostra. Pontos já
levantados: forwarded headers e HTTPS atrás do proxy; `tzdata` para o `CondominiumTime`; procedimento do administrador do bootstrap
(trocar a senha e remover `Bootstrap:AdminPassword`; reavaliar `MustChangePassword = true`); recuperação sem `Admin` funcional (SQL
fora da auditoria); `REVOKE UPDATE, DELETE` em `audit_events`; backup; reavaliar rate limiter por IP e cabeçalhos de segurança (a
medição do `X-Frame-Options` do 9.6 não foi informada); repetir em produção o teste "tela de login estilizada sem estar logado";
reabrir os testes de integração (D-028) **antes do deploy**; política de retenção/LGPD e texto de privacidade (do condomínio);
formato `dd/mm/aaaa` nos navegadores dos porteiros. Pendências menores: o **Alvo** dos eventos de usuário na auditoria mostra só
"Usuário" (decisão do responsável). A Etapa 8B (D-027) continua proposta não aprovada.

## 9. Como continuar em uma conversa nova

1. **Anexar (limite de 20)**, versões **atuais do disco**: 1 `PROMPT.md`, 2 `HANDOFF.md`, 3 `DECISIONS.md`, 4 `PROGRESS.md`,
   5 `ROADMAP.md`, 6 `ARCHITECTURE.md`, 7 `checkpoints/STEP-09.md`, 8 `Program.cs`, 9 `Data/IdentityBootstrap.cs`, 10 o `.csproj` do
   projeto Web, 11 o `.csproj` do projeto de testes, 12 `appsettings.json`, 13 `README.md`, 14 `.gitignore`,
   15 `Models/Deliveries/CondominiumTime.cs`, 16 `Views/Shared/_Layout.cshtml`. Se o assistente pedir mais, colar como bloco de código.
2. **Mensagem sugerida:** "Leia o PROMPT.md e o
   HANDOFF.md. As Etapas 1 a 9 estão concluídas. Siga a seção 8 do HANDOFF e o PROGRESS.md (Próxima ação):
   comece pela Etapa 10, passo 10.1 (decisões e pesquisa na documentação oficial do Render), sem implementar antes da minha aprovação. Destaque as contradições entre os documentos e o
   código e avance em passos pequenos, parando ao final de cada um para minha confirmação. O D-026 (fora da parte da Etapa 8)
   e o D-027 são propostas não aprovadas: não os implemente. Sempre que precisar de arquivos meus, diga explicitamente quais
   anexar (limite de 20) e quais devo colar como bloco de código."
3. **Regra combinada:** em toda retomada, e nos pedidos de arquivos durante a conversa, o assistente diz explicitamente (a) o
   texto a colar na primeira mensagem, (b) a lista numerada de anexos (até 20) e (c) o que colar como bloco de código quando
   passar de 20.
4. Nunca enviar senhas, tokens ou strings de conexão reais.
