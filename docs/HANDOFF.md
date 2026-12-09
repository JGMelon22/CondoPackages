# Handoff — retomada em nova conversa

_Última atualização: 08/12/2026._ Etapas 1 a 7 concluídas. **Etapa 8 em andamento:** 8.1 a 8.6c concluídos; 8.7a e 8.7b
aplicados (por relato; o roteiro de teste do filtro não foi detalhado); **o próximo é o 8.7c** (redefinição de senha pelo
`Admin`). Pilha **.NET 11 / EF Core 11**. Último `dotnet test` com saída colada: **31 de 31** (06/12/2026).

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
  auditoria); página de auditoria (só `Admin`); usuários (listar, criar, desativar, reativar, trocar papel); alterar a
  própria senha (8.7a); troca forçada da senha temporária por filtro global (8.7b).
- **Não existe:** redefinição de senha pelo `Admin` (8.7c), testes de integração (declinados, D-028), relatórios, política
  global de autorização, `services` para encomendas (a orquestração delas fica nos controllers).
- **Nenhuma conta real antes de o 8.7 estar validado de ponta a ponta.** Hoje existem o administrador do bootstrap e contas de
  teste (`porteiro1`, `Operator`).
- Banco de desenvolvimento: PostgreSQL 18.6 em Docker (`localhost:5432`, `condopackages_dev`, usuário `postgres`, só
  desenvolvimento). 7 migrações aplicadas (até `AddMustChangePassword`). Detalhes de modelo e fluxo: `ARCHITECTURE.md`.
- Testes (31 execuções): `DeliveryTransitionsTests`, `AuditEventsTest`, `TemporaryPasswordGeneratorTests`, `RolesTests`,
  `UserStatusExtensionsTests`, `LastAdministratorRuleTests`. Só lógica pura.

## 4. Convenções e lições que valem no dia a dia

**Código**

- **Um tipo por arquivo**, com o nome do arquivo igual ao do tipo. Resultados do serviço são **unions** (uma por operação),
  consumidas por `switch` com braço final `_ => throw new UnreachableException(...)`.
- **O serviço é a fronteira do Identity:** traduz os códigos de erro e registra os inesperados no log; controllers só
  conhecem o vocabulário próprio. Transação explícita onde há mais de um `SaveChanges`; **uma variável `nowUtc` por operação**.
- **Um modelo por direção:** ViewModel de entrada (request) só com o que a pessoa digita; modelo de saída (response) separado
  e nunca parâmetro de action. Um `record` imprime todas as propriedades no `ToString`: **sobrescrever** em todo modelo que
  tenha senha (`UserCreated`, `UserCreatedViewModel`, `LoginViewModel`, `ChangePasswordViewModel`).
- **Senha temporária:** só aparece na resposta do POST que a cria, sem redirecionar, sem `TempData` e com `[ResponseCache(NoStore
  = true, Location = ResponseCacheLocation.None)]` (que só escreve cabeçalhos).
- Trocar a senha troca o `security_stamp`: depois de `ChangePasswordAsync`, **reemitir o cookie** com `RefreshSignInAsync`. O
  Identity não proíbe repetir a senha atual: a regra "nova ≠ atual" é nossa.
- Filtro global, e não middleware, para a troca forçada (o middleware pegaria os arquivos estáticos). Todo controller novo
  precisa do seu `[Authorize]`; não há política global.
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
nenhuma conta real antes do 8.7 (D-029). **D-026 (fora da Etapa 8) e D-027 são propostas não aprovadas: não implementar.**

## 7. Pendências

Em `PROGRESS.md` (higiene do código, documentação, testes e segurança, implantação, riscos aceitos). Mais antigo e útil
lembrar: a reorganização de pastas pelo Copilot tem **nove travas** registradas no `DECISIONS.md`.

## 8. Próxima tarefa concreta: 8.7c — redefinição de senha pelo Admin

Escolhas já aprovadas em 08/12/2026 (detalhe no `DECISIONS.md`, D-029): tela de confirmação (GET) e POST que devolve a página
com a senha temporária uma única vez, com `NoStore`; `ResetPasswordAsync(actor, target)` com transação (recusa a própria conta,
permite conta desativada, não mexe no bloqueio; `RemovePasswordAsync`, `AddPasswordAsync`, `MustChangePassword = true`,
`UpdateSecurityStampAsync` e o evento `UserPasswordReset`); union `PasswordReset`, `UserNotFound`, `CannotActOnOwnAccount`,
`UnexpectedFailure`; ViewModel de resposta próprio; botão "Redefinir senha" na lista (menos na própria linha); atualizar o texto
de `Created.cshtml`. Depois: 8.7d (roteiro de ponta a ponta e documentos) e 8.8 (testes e `STEP-08.md`).

## 9. Como continuar em uma conversa nova

1. **Anexar (limite de 20)**, versões **atuais do disco** (os documentos, de 08/12/2026): `PROMPT.md`, `HANDOFF.md`,
   `DECISIONS.md`, `PROGRESS.md`, `Program.cs`, `Controllers/UsersController.cs`, `Services/Users/UserAdministrationService.cs`,
   `Models/Audit/AuditEvent.cs`, `Models/Audit/AuditActionExtensions.cs`, `Views/Users/Index.cshtml`, `Views/Users/Created.cshtml`,
   `Views/Users/Deactivate.cshtml`, `Models/Users/DeactivateUserConfirmationViewModel.cs`, `Models/Users/UserCreatedViewModel.cs`,
   `Services/Users/CreateUserOutcome.cs`, `Services/Users/UserCreated.cs`, `Services/Users/DeactivateUserOutcome.cs`,
   `Models/Users/UserNotFound.cs`, `Models/Users/CannotActOnOwnAccount.cs` e `Services/Users/UnexpectedFailure.cs` (20 arquivos).
   Fora desta rodada (pedir se precisar): `ROADMAP.md`, `ARCHITECTURE.md`, `STEP-07.md`, `_Layout.cshtml`, `_LoginPartial.cshtml`,
   os testes e o `.csproj`.
2. **Mensagem sugerida:** "Leia o PROMPT.md e o HANDOFF.md. As Etapas 1 a 7 estão concluídas e a Etapa 8 está em andamento
   (8.1 a 8.7b aplicados em 08/12/2026). Siga a seção 8 e o PROGRESS.md (Próxima ação): comece pelo 8.7c (redefinição de senha
   pelo Admin), cujas escolhas já foram aprovadas. Destaque as contradições entre os documentos e o código e avance em passos
   pequenos, parando ao final de cada um para minha confirmação. O D-026 (fora da parte da Etapa 8) e o D-027 são propostas
   não aprovadas: não os implemente. Sempre que precisar de arquivos meus, diga explicitamente quais anexar (limite de 20) e
   quais devo colar como bloco de código."
3. **Regra combinada:** em toda retomada, e nos pedidos de arquivos durante a conversa, o assistente diz explicitamente (a) o
   texto a colar na primeira mensagem, (b) a lista numerada de anexos (até 20) e (c) o que colar como bloco de código quando
   passar de 20.
4. Nunca enviar senhas, tokens ou strings de conexão reais.
