# Checkpoint — Etapa 11: Reorganização de pastas

_13/12/2026 · Estado: **concluída no ramo `refactor/organizacao-pastas`** (por relato); falta o merge na `main`._

## 1. Objetivo

Organizar os diretórios **sem mudar comportamento**, respeitando as nove travas do `DECISIONS.md`.

## 2. O que foi feito

- 25 tipos de resultado reunidos em `Services/Users/Results` (11 saíram de `Models/Users`, 14 de `Services/Users`).
- Removidos `Views/Account/Login.cshtml.cs` e `Views/Users/Created.cshtml.cs` (classes vazias de Razor Pages).
- README atualizado movido de `docs/README.md` para a raiz.
- Testes organizados em `Audit/`, `Deliveries/` e `Users/`.
- Controllers, entidades, views, migrações e banco **não** mudaram.

Não foram adotadas pastas por funcionalidade (`Features/`): exigiriam configurar a localização das views, com pouco ganho.

## 3. Validação

| Verificação | Estado |
| --- | --- |
| `dotnet build`, `dotnet test` e rotas como `Admin` e `Operator` (após mover os resultados) | Por relato; commit feito |
| Limpeza (11.3) e testes por área (11.4) | Por relato ("Ok"), sem saídas |
| Remoção do `_Layout.cshtml.css` (dependia do `grep`) | **Não informado** |
| `has-pending-model-changes` (trava 9) | **Não informado** |

## 4. Pendências e riscos

- **`AuthorizationRulesTests` não está no repositório** e não será criado (risco assumido em 13/12/2026). Os testes são 31.
  A autorização por papel não tem teste automatizado.
- Linhas em branco em `UserNotFound.cs` e `UnexpectedFailure.cs` e a declaração do `UnexpectedFailure`: não tratadas.

## 5. Próxima etapa

**Etapa 12 — Polimento visual** (proposta; escopo a definir).
