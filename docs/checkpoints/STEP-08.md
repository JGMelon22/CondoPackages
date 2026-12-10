# Checkpoint — Etapa 8: Gerenciamento de usuários

_Período: 29/11/2026 a 10/12/2026 · Estado: **concluída, com a ressalva do `LastFunctionalAdmin`** (confirmada pelo responsável em 10/12/2026)._

> A maior parte da validação foi **por relato** do responsável. Ficam indicadas as saídas coladas na conversa (script da
> migração, `dotnet test`, `SELECT`s, capturas de tela) e o que não foi executado.

## 1. Objetivo da etapa

Permitir que o `Admin` gerencie as contas (criar, listar, desativar, reativar, trocar papel e redefinir senha) e que cada
pessoa altere a própria senha, com a senha temporária trocada obrigatoriamente no primeiro acesso. O sistema nunca fica sem
um administrador funcional, a autorização é validada no servidor e as ações administrativas são auditadas na mesma
transação (ROADMAP, Etapa 8; PROMPT, seção 5; D-029).

## 2. O que foi implementado

- **8.1 Decisões (D-029):** escopo, papéis, senha temporária com troca obrigatória, desativação pelo bloqueio nativo, regra do
  último administrador, auditoria, `UserAdministrationService` concreto com resultados em union (aprova só esta parte do
  D-026), interface e testes.
- **8.2 Ajustes prévios:** `return` no `Login` GET, `UseAuthentication()` explícito e a coluna "Usuário" da auditoria (que
  mostrava "—"), com `EntityType` e a coluna "Alvo".
- **8.3 Modelo:** `MustChangePassword` no `ApplicationUser`, migração `AddMustChangePassword`, ações `UserCreated`,
  `UserDeactivated`, `UserReactivated`, `UserRoleChanged` e `UserPasswordReset`, fábricas `ForUser*` e `AuditEntityTypes`.
- **8.4 Criar e listar:** `CreateAsync`, `TemporaryPasswordGenerator` (16 caracteres, sem caracteres ambíguos),
  `Roles.Assignable`, `UsersController` (`Index`, `Create`), senha temporária mostrada uma vez (sem `TempData`, com
  `NoStore`), `UserStatus`, `UserLockout.DeactivatedUntil` e o link "Usuários". Teste manual com `porteiro1`.
- **8.5 Desativar e reativar:** `DeactivateAsync` e `ReactivateAsync`, `LastAdministratorRule`, `SecurityStampValidator` a
  cada 1 minuto e mensagem única de login.
- **8.6 Trocar papel:** `ChangeRoleAsync`, com a regra do último administrador e a troca do stamp.
- **8.7a Alterar a própria senha:** `ChangeOwnPasswordAsync`, regra "nova ≠ atual", `RefreshSignInAsync` depois do sucesso.
- **8.7b Troca forçada:** `RequirePasswordChangeFilter`, filtro de ação global; libera `Account/ChangePassword`,
  `Account/Logout` e `Home/Error`.
- **8.7c Redefinição pelo `Admin`:** `ResetPasswordAsync` (`RemovePasswordAsync` + `AddPasswordAsync`,
  `MustChangePassword = true`, stamp e evento), tela de confirmação e resposta com `NoStore`; recusa a própria conta.
- **8.7d Roteiro de ponta a ponta:** redefinição, login com a temporária, troca forçada, troca, sessão derrubada e recusa da
  própria conta.
- **8.8 Testes:** o 8.7 não criou lógica pura que justificasse teste novo. O teste dos `ToString` que escondem a senha foi
  proposto e **recusado pelo responsável** (10/12/2026). O filtro não ganhou teste (exigiria montar o contexto do MVC; uma
  regressão aparece como laço de redirecionamento no primeiro login).

## 3. Arquivos criados e alterados

Lista de referência (o detalhe está no Git). Caminhos relativos a `CondoPackages.Web/`, exceto os testes.

Novos: `Services/Users/UserAdministrationService.cs`, `LastAdministratorRule.cs`, `TemporaryPasswordGenerator.cs` e os
resultados (um tipo por arquivo); `Filters/RequirePasswordChangeFilter.cs`; `Controllers/UsersController.cs`; em
`Models/Users/`, `UserStatus`, `UserStatusExtensions`, `UserLockout`, `UserListItem` e os ViewModels (`CreateUserViewModel`,
`UserCreatedViewModel`, `DeactivateUserConfirmationViewModel`, `ChangeRoleViewModel`, `ResetPasswordConfirmationViewModel`,
`PasswordResetViewModel`); `Models/Account/ChangePasswordViewModel.cs`; `Models/Audit/AuditEntityTypes.cs`; views
`Users/Index`, `Create`, `Created`, `Deactivate`, `ChangeRole`, `ResetPassword`, `PasswordReset` e `Account/ChangePassword`;
a migração `AddMustChangePassword` e o snapshot; os testes `TemporaryPasswordGeneratorTests`, `RolesTests`,
`UserStatusExtensionsTests` e `LastAdministratorRuleTests`; `docs/checkpoints/STEP-08.md`.

Alterados: `Program.cs`, `Controllers/AccountController.cs`, `Controllers/AuditController.cs`, `Data/IdentityBootstrap.cs`,
`Models/Users/ApplicationUser.cs`, `Models/Users/Roles.cs`, `Models/Account/LoginViewModel.cs` (`ToString`),
`Models/Audit/AuditAction.cs`, `AuditEvent.cs` e `AuditActionExtensions.cs`, `Views/Shared/_Layout.cshtml`, o link "Alterar
senha" no menu, `AuditEventsTest`, e os documentos em `docs/`.

## 4. Decisões tomadas

- **D-029 (Fixada em 29/11/2026)**, itens 1 a 9, com os registros do 8.5 e do 8.6 (06/12), as escolhas do 8.7 (08/12) e o
  fechamento do 8.7 (09/12).
- **D-026, parte da Etapa 8:** aprovado só o `UserAdministrationService`; o resto continua proposta.
- **D-010 (revisão de 29/11/2026):** configurações do EF registradas uma a uma.
- **Item 4 do D-029 revisto no 8.4b:** `UserLockout.DeactivatedUntil` (31/12/9999) em vez de `MaxValue`.
- **Administrador do bootstrap (09/12/2026):** continua sem troca forçada; procedimento na Etapa 10.
- **Testes do 8.8 (10/12/2026):** nenhum teste novo; o teste de `ToString` foi recusado (risco aceito, seção 6).
- **Reorganização de pastas (10/12/2026):** intenção do responsável de fazê-la num refactor **depois do MVP**, com as nove
  travas do `DECISIONS.md`.

## 5. Comandos fornecidos e o que foi confirmado

| Comando ou verificação | Estado |
| --- | --- |
| `dotnet ef migrations script` da `AddMustChangePassword` | **Saída colada e revisada** |
| Coluna `must_change_password` no banco | **Capturas de tela** (`boolean`, `NO`, `false`) |
| `dotnet ef migrations has-pending-model-changes` (8.3) | **Saída colada:** sem mudanças |
| `dotnet test` | **Saídas coladas:** 17 (8.3), 20 (8.4a), 25 (8.4b) e **31 de 31** (8.5a a 8.6b, 06/12/2026). Do 8.7 em diante, por relato |
| `dotnet build` | Colados até o 8.6b; do 8.7 por relato |
| SQL do 8.4b (lista em uma só consulta) | **Colado e conferido** |
| SQL do 8.5d (`lockout_end` e eventos 6 e 7) | **Colado** |
| SQL do 8.7c (evento `UserPasswordReset`) | **Colado** |
| Roteiros manuais 8.4d, 8.5d, 8.6c e 8.7d | Por relato |

### 5.1 Testes e resultados

- **Automatizados:** 31 execuções, só lógica pura: `DeliveryTransitionsTests` (7, incluindo a guarda `RequiredId`),
  `AuditEventsTest` (10), `LastAdministratorRuleTests` (6), `UserStatusExtensionsTests` (5),
  `TemporaryPasswordGeneratorTests` (2) e `RolesTests` (1).
- **Manuais (por relato):** acesso negado de `porteiro1` em `/Users` e `/Audit`; falha forçada do evento desfez a criação do
  usuário; desativar, reativar e sessão derrubada; trocar papel; troca forçada, troca da senha e recusa da própria conta.
- **Não executados:** `LastFunctionalAdmin` na prática (dois administradores); papel forjado; o evento da segunda
  redefinição; testes do serviço (integração declinada, D-028).

## 6. Problemas conhecidos e pendências

- **Riscos aceitos (D-029):** nenhum teste protege o `>=` do `ToUserStatus` nem os `ToString` que escondem a senha; o
  `switch` com `_ => throw` sem `WarningsAsErrors`; a contagem de administradores do serviço sem teste; corrida entre dois
  `Admin`; o bootstrap conta administradores desativados; a sessão antiga vale por até ~1 minuto; o `Admin` que redefine
  conhece a temporária até a troca; F5 na tela da senha gera outra senha (a tela avisa).
- **Administrador do bootstrap** sem troca forçada e senha de desenvolvimento compartilhada em conversa (Etapa 10).
- `UpdateSecurityStampAsync` na redefinição talvez redundante (hipótese, não verificada; mantido).
- `ChangeOwnPasswordAsync` grava a senha e a flag sem transação (direção segura) e não gera evento de auditoria (decidido).
- Tipos de resultado em `Models/Users` que deveriam estar em `Services/Users` e linhas em branco de `UserNotFound.cs` e
  `UnexpectedFailure.cs`: entram no refactor de pastas pós-MVP (10/12/2026).
- O `_Layout.cshtml` carrega `bootstrap.min.css` e `flatly.min.css` (este depois do `site.css`); conferir na Etapa 9.
- Pendências herdadas: `git diff` da edição temporária do 8.4d; página `Privacy` do template; conferir que
  `CondoPackages.Tests/TestResults/` está no `.gitignore`.

## 7. Critérios de conclusão e estado real

| Critério | Estado |
| --- | --- |
| Contas criadas só pelo `Admin`, sem cadastro público | Atendido no código; criação exercitada (por relato) |
| Desativar, reativar, trocar papel e redefinir senha funcionam | Atendido por relato; SQL colado da desativação e da redefinição |
| Senha temporária trocada no primeiro acesso | Atendido por relato (8.7d); exceção decidida: o administrador do bootstrap |
| O sistema nunca fica sem administrador funcional | Atendido no desenho; regra pura com teste; recusa na prática **não exercitada** |
| Autorização validada no servidor | Atendido: `[Authorize(Roles = Roles.Admin)]` no `UsersController`; `porteiro1` recebeu acesso negado (por relato) |
| Ações administrativas auditadas na mesma transação | Atendido no desenho; falha forçada provada só no `CreateAsync` (por relato) |

**Estado: concluída, com a ressalva do critério 4 (confirmada pelo responsável em 10/12/2026).**

## 8. Próxima etapa sugerida

**Etapa 9 — Revisão de segurança e testes.** A Etapa 8B (relatório `.xlsx`, D-027) continua proposta não aprovada. Pontos
já levantados: política global de autorização e `AutoValidateAntiforgeryToken`; reabrir ou não os testes de integração
(D-028) para autorização e atomicidade; os testes de ViewModel adiados (D-021); a chave de idempotência do `Create`; o CSS
duplicado do layout.

## 9. Como continuar em uma conversa nova

Seguir `docs/HANDOFF.md`, seção 9. Não repetir as Etapas 1 a 8.
