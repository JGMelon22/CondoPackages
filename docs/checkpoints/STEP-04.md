# Checkpoint — Etapa 4: Cadastro de encomendas

**Estado:** 🟡 Aguardando validação do responsável (08/11/2026). O critério foi atendido **por relato**: a maior parte
das verificações não teve a saída colada (a seção 5 indica o que teve). Os **testes automatizados foram adiados por
decisão do responsável** (D-021). Quando o responsável confirmar, trocar este estado por
`✅ Concluída — confirmada pelo responsável em <data>` aqui, no `ROADMAP.md`, no `PROGRESS.md` e no `HANDOFF.md`.

## 1. Objetivo da etapa

Modelo, validações, formulário MVC, associação ao usuário autenticado e testes. **Critério:** um usuário autorizado
registra uma encomenda válida.

## 2. O que foi implementado

- **Modelo (`Package`):** acrescentados `Carrier` (100), `TrackingCode` (50), `Description` (200), todos opcionais, e
  `ReceivedByUserId` (`string`, obrigatório). Limites de `Apartment` (20) e `RecipientName` (200) mantidos.
- **`AppDbContext`:** `HasMaxLength` nos três campos novos e relação `HasOne<ApplicationUser>().WithMany()` com
  `HasForeignKey(ReceivedByUserId)`, `IsRequired()` e `DeleteBehavior.Restrict`. Sem propriedade de navegação. Os limites
  seguem como números literais (sem `PackageLimits`, decisão do responsável).
- **Migração `AddPackageRegistrationFields`:** 3 colunas anuláveis com `varchar(n)`, a coluna `received_by_user_id`
  (`NOT NULL`, sem valor padrão), o índice `ix_packages_received_by_user_id` e a FK para `AspNetUsers` com `Restrict`.
- **`CreatePackageViewModel`:** `record` com os 5 campos do formulário e as mensagens de validação em português.
  `ReceivedByUserId`, `ReceivedAtUtc` e `Status` **não** fazem parte dele.
- **`PackagesController`** (`[Authorize(Roles = Roles.OperatorOrAdmin)]`): `GET Create` mostra o formulário; `POST Create`
  (`[ValidateAntiForgeryToken]`) valida, aplica `Trim` e `NullIfBlank`, define `ReceivedAtUtc = DateTime.UtcNow`,
  `Status = Pending` e `ReceivedByUserId` a partir da claim `NameIdentifier`, grava e redireciona (Post/Redirect/Get)
  com `TempData["Success"]`.
- **View `Views/Packages/Create.cshtml`:** formulário com tag helpers (`asp-for`, token antifalsificação automático),
  validação no navegador via `_ValidationScriptsPartial`, texto de ajuda de privacidade em `Description`, mensagem de
  sucesso.
- **Menu (`_Layout.cshtml`):** "Início", "Registrar encomenda" e "Privacidade" só para `Operator`/`Admin`; textos em pt-BR
  (menu, rodapé e `aria-label` do botão). A página `Privacy` do template ainda está em inglês.

## 3. Arquivos criados e alterados

Caminhos relativos à raiz do repositório.

- **Novos:** `CondoPackages.Web/Models/Packages/CreatePackageViewModel.cs`,
  `CondoPackages.Web/Controllers/PackagesController.cs`, `CondoPackages.Web/Views/Packages/Create.cshtml`,
  `CondoPackages.Web/Migrations/<data>_AddPackageRegistrationFields.cs` e `.Designer.cs`,
  `docs/checkpoints/STEP-04.md`.
- **Alterados:** `CondoPackages.Web/Models/Packages/Package.cs`, `CondoPackages.Web/Data/AppDbContext.cs`,
  `CondoPackages.Web/Views/Shared/_Layout.cshtml`, `CondoPackages.Web/Migrations/AppDbContextModelSnapshot.cs`,
  `docs/DECISIONS.md`, `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/HANDOFF.md`.
- **Projeto de testes:** os testes escritos nesta etapa foram **removidos** pelo responsável (D-021). O `.csproj` do
  projeto de testes pode ainda listar `NSubstitute` 6.2.0 e `Testcontainers.PostgreSql` 4.16.0 sem uso: **conferir** e
  remover se não forem usados.
- A atualizar pelo responsável (não enviados): `README.md`, `docs/ARCHITECTURE.md` (ver a seção 7).

## 4. Decisões tomadas

D-020 a D-022 em [`../DECISIONS.md`](../DECISIONS.md):

- **D-020** — cadastro: campos e limites, ViewModel separado, FK `Restrict`, limites sem constantes compartilhadas,
  normalização, fluxo Post/Redirect/Get, menu por papel.
- **D-021** — testes automatizados da Etapa 4 adiados; plano mínimo de 9 testes para a retomada.
- **D-022** — dropdown de apartamentos (**Proposta**, ainda não aprovada).
- Revisão do D-015 (campos adicionados e o desvio encontrado na migração) e nota sobre o D-010.

## 5. Comandos fornecidos e estado

| Comando / ação | Estado |
| --- | --- |
| `SELECT count(*) FROM packages;` | Relato: sem linhas de teste |
| `dotnet ef migrations add AddPackageRegistrationFields` (1ª geração) | **Conteúdo colado e recusado**: `Cascade`, sem `maxLength`, `defaultValue: ""` |
| `dotnet ef migrations remove` e nova geração | Feitos pelo responsável (relato: "agora está certo"); conteúdo final **não colado** |
| `dotnet ef database update` | Aplicado (relato) |
| `dotnet build` | OK (relato) |
| `dotnet ef migrations has-pending-model-changes` (Passo 4.3) | Solicitado; resultado **não informado** |
| `dotnet run` e `GET /Packages/Create` | 404 na primeira tentativa (ver seção 7); depois OK (relato) |
| Validações no navegador e no servidor; conferência por `SELECT` com `JOIN` em `AspNetUsers` | OK (relato: "as validações funcionaram e confirmei no banco") |
| Link no menu (Passo 4.4b) | OK (relato: "deu certo"); saída não colada |
| `dotnet test` (08/11/2026) | **Saída colada:** 19 testes do ViewModel, 7 passaram e 12 falharam (record posicional x `Validator`) |
| Remoção dos testes | Feita pelo responsável (relato) |
| `git commit` do código da etapa | **Não informado** |

## 6. Testes

- **Automatizados:** nenhum permanece no repositório (D-021). O plano mínimo para a retomada está no D-021.
- **Manuais (relato):** formulário vazio, limite de 20 caracteres no apartamento, cadastro válido com `Trim` na
  transportadora e campos opcionais `NULL`, `Status` `Pending`, usuário correto na FK, ausência de reenvio no F5.
- **Não informados individualmente:** redirecionamento do anônimo na nova rota; comportamento em tela estreita.
- **Não exercitado:** acesso de um usuário `Operator` (não existe até a Etapa 8).

## 7. Problemas conhecidos, lições e pendências

Nenhuma pendência bloqueia a Etapa 5.

- **Testes automatizados da Etapa 4 (D-021).** Retomar, no mais tardar, antes da Etapa 9.
- **Melhoria dos apartamentos (D-022, Proposta).** Rótulo da cobertura a confirmar.
- **Limites duplicados** entre `CreatePackageViewModel` e `OnModelCreating` (sem teste que vigie a divergência).
- **Preferência por `IEntityTypeConfiguration<T>`** registrada (nota do D-010); adiada.
- **Dado de teste** na tabela `packages` do banco de desenvolvimento (por exemplo, apartamento `101`).
- **Lição 1 — o 404:** a action `GET` tinha sido nomeada `Index`, e `/Packages/Create` só tinha o `POST`. Uma action só
  com `[HttpPost]` e nenhuma `GET` para a mesma URL devolve 404. `Index` fica para a listagem (Etapa 5).
- **Lição 2 — migração revisada antes de aplicar:** a revisão pegou a FK com `Cascade` e os limites ausentes (causa: o
  `AppDbContext` no disco não era o aprovado).
- **Lição 3 — record posicional e MVC:** os atributos de validação ficam nos parâmetros do construtor; `[property: ...]`
  gera `InvalidOperationException` no MVC. O `Validator.TryValidateObject` só lê propriedades.
- **Lição 4 — `Add` x `AddAsync`:** `Add` só marca a entidade no change tracker; o `await` fica no `SaveChangesAsync`.
- **Para a Etapa 5:** pesquisa sem diferenciar maiúsculas de minúsculas e tratamento de espaços internos
  ("Maria  Silva"); índices; destino do redirect após o cadastro; link "Encomendas" no menu; avaliar a propriedade de
  navegação para mostrar "registrado por".
- **Para a Etapa 8:** o cookie é um retrato do momento do login; mudanças de papel ou desativação de conta só valem depois
  da revalidação da sessão (o intervalo padrão do framework deve ser confirmado na documentação antes).
- **Pendências herdadas:** pacotes `[10.0.3]` (atualizar juntos antes da Etapa 9), bootstrap e testes de integração,
  política global de autorização, forwarded headers (Etapa 10), página `Privacy` do template, retenção/LGPD, fuso
  horário, backup e hospedagem.

**Para `README.md` e `docs/ARCHITECTURE.md`** (a atualizar pelo responsável): acrescentar `PackagesController`, a view
`Create`, o modelo atual de `Package` com a FK `Restrict`, o fluxo de cadastro (ViewModel → controller → banco), a lista
de migrações e a versão do PostgreSQL de desenvolvimento (**18.6**, em Docker).

## 8. Critérios de conclusão e estado real

| Critério | Estado |
| --- | --- |
| Usuário autorizado registra uma encomenda válida | ✅ Relato: gravada e conferida no banco, com o usuário correto |
| Validações no servidor | ✅ Relato (formulário vazio e limite excedido) |
| Dados definidos pelo servidor (usuário, data, status) | ✅ Relato (conferido no banco) |
| Modelo e migrações sincronizados | ⚠️ `has-pending-model-changes` não informado |
| Testes automatizados | ❌ Adiados por decisão do responsável (D-021) |
| Acesso de `Operator` | ⏳ Só possível após a Etapa 8 |
| Documentação atualizada | ✅ Fornecida; **precisa ser salva e commitada** |

## 9. Próxima etapa sugerida

Primeiro, a **confirmação da Etapa 4** pelo responsável. Em seguida, a melhoria dos apartamentos (D-022), se aprovada, e
a **Etapa 5 — Listagem, pesquisa e filtros** (consulta sem carregar todos os registros; paginação no banco).

## 10. Para continuar em uma conversa nova

Enviar o `PROMPT.md`, `docs/HANDOFF.md`, este checkpoint, `docs/PROGRESS.md`, `docs/ROADMAP.md`, `docs/DECISIONS.md`,
`CondoPackages.Web/CondoPackages.Web.csproj`, `CondoPackages.Web/Program.cs`, `CondoPackages.Web/Data/AppDbContext.cs`,
`CondoPackages.Web/Models/Packages/Package.cs`, `PackageStatus.cs` e `CreatePackageViewModel.cs`,
`CondoPackages.Web/Controllers/PackagesController.cs` e a saída de `ls` na raiz. Ver `docs/HANDOFF.md`, seção 12.
