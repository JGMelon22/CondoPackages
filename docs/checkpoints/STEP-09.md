# Checkpoint — Etapa 9: Revisão de segurança e testes

_Período: 11/12/2026 · Estado: **concluída** (confirmada pelo responsável em 11/12/2026)._

> Quase toda a validação foi **por relato**. Ficam indicados o que teve print (a página de auditoria antes da correção e os
> três `curl` do 9.3) e o que **não** foi relatado.

## 1. Objetivo da etapa

Rever a segurança do que existe (autorização, antifalsificação, login, interface) e os testes, decidir o que entra agora e o que
fica para a Etapa 10, sem ampliar o escopo (ROADMAP, Etapa 9; D-030).

## 2. O que foi implementado

- **9.1 Decisões (D-030, itens 1 a 11):** aprovadas em 11/12/2026 ("Aprovo 1 a 11").
- **9.2 Página de auditoria:** `UserName = u.UserName` no `select` do `AuditController` e `@TargetLabel(item)` na linha 123 da view
  (antes, `#@item.@TargetLabel(item)` imprimia o `ToString` do record). Os documentos do 8.2 davam isso como corrigido; o código não tinha.
- **9.3 `Program.cs`:** `FallbackPolicy = RequireAuthenticatedUser()` e `AutoValidateAntiforgeryToken` como filtro global (os
  atributos explícitos ficaram). Conclusão inicial errada (ver "Ajustes pós-etapa"): os estáticos **foram** bloqueados para quem não está logado.
- **9.4 Teste de autorização por reflexão** (`AuthorizationRulesTests`, 3 execuções): `UsersController` e `AuditController` exigem
  `Admin`; o conjunto de actions anônimas é exatamente `Login` (GET e POST), `AccessDenied` e `Error`.
- **9.5 Higiene:** `_Layout.cshtml` só com o `flatly.min.css` (antes do `site.css`) e sem links de Privacidade; `HomeController` sem
  `Privacy` (a view foi apagada); `GET Deactivate` recusa a própria conta.
- **9.6 Roteiro manual:** cabeçalhos de segurança (medição) e roteiro de bloqueio, papel forjado, `LastFunctionalAdmin`, logout e
  `Operator` sem acesso, por relato.

## Ajustes pós-etapa (11/12/2026)

- **Correção do 9.3:** a tela de login apareceu sem CSS (print). Causa provável: o `MapStaticAssets()` não tem regra de autorização e
  cai na fallback. Correção: `MapStaticAssets().AllowAnonymous()`. O `curl` do 9.3 testou um só arquivo e levou à conclusão errada.
- **`_Layout.cshtml`:** o do responsável não era o entregue no 9.5 (ainda tinha o `bootstrap.min.css` e um `<a>` vazio no rodapé); trocado.
- **Nova Home:** busca de pendentes, contagem e pendente mais antiga. Novo `Models/Home/HomeIndexViewModel.cs`; alterados
  `HomeController.cs` (injeta o `AppDbContext`) e `Views/Home/Index.cshtml`. Relato: "Feito".

## 3. Arquivos criados e alterados

Novos: `CondoPackages.Tests/AuthorizationRulesTests.cs`; `docs/checkpoints/STEP-09.md`.
Alterados: `Program.cs`, `Controllers/AuditController.cs`, `Controllers/HomeController.cs`, `Controllers/UsersController.cs`,
`Views/Audit/Index.cshtml`, `Views/Shared/_Layout.cshtml`, e os documentos em `docs/`.
Apagado: `Views/Home/Privacy.cshtml`.

## 4. Decisões tomadas

- **D-030 (Fixada em 11/12/2026):** itens 1 a 11 e os resultados registrados no próprio documento. Revisa a trava 7 da
  reorganização e encerra o D-021 como declinado. Integração segue declinada (D-028).

## 5. Comandos fornecidos e o que foi confirmado

| Comando ou verificação | Estado |
| --- | --- |
| Página `/Audit` antes da correção | **Print** (coluna Usuário "—"; `ToString` do record em Alvo) |
| 3 `curl` do 9.3 | **Print:** 200, 200 e 302 |
| `dotnet build` e fluxo do navegador (9.2, 9.3, 9.5) | Por relato |
| `dotnet test` do 9.4 (esperado 34) e prova de mutação (A e B) | **Sem relato** |
| `grep "Privacy"` e versões do Bootstrap (9.5) | **Não colados** |
| Medição dos cabeçalhos e roteiro do 9.6 | Por relato ("tudo ok"), sem detalhe por passo |

## 6. Problemas conhecidos e pendências

- O alvo dos eventos de usuário na auditoria mostra só "Usuário" (decisão do responsável).
- Sem rate limiter por IP, sem CSP; hipótese do `X-Frame-Options` sem confirmação. Reavaliar na Etapa 10.
- `AllowAnonymous` dos estáticos: aplicação e `curl` sem relato; repetir em produção (login estilizado sem estar logado).
- Teste do `ValidApartmentAttribute` dispensado. Atomicidade do `Deliver` e do `Cancel` sem teste (um só `SaveChanges`).
- Texto de privacidade e retenção (LGPD): do condomínio.
- Herdadas: `git diff` da edição do 8.4d; `TestResults/` no `.gitignore`; arquivos suspeitos em `Views/`; refactor de pastas pós-MVP.

## 7. Critérios de conclusão e estado real

| Critério | Estado |
| --- | --- |
| Riscos e limitações identificados | Atendido (D-030 e seção 6) |
| Testes relevantes executados | Roteiro manual por relato; `dotnet test` do 9.4 **sem relato** |
| Autorização validada no servidor | Atendido no código; teste por reflexão fornecido, sem relato |

**Estado: concluída (confirmada pelo responsável em 11/12/2026), com os itens "sem relato" da seção 5.**

## 8. Próxima etapa sugerida

**Etapa 10 — Preparação e implantação (Render)**, passo 10.1 (decisões e pesquisa na documentação oficial). Antes do deploy,
reabrir os testes de integração (D-028).

## 9. Como continuar em uma conversa nova

Seguir `docs/HANDOFF.md`, seção 9. Não repetir as Etapas 1 a 9.
