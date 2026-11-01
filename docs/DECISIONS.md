# Registro de decisões

Cada decisão registra: contexto, alternativas, motivo, consequências e etapa/data. Mudanças de decisão devem ser **adicionadas** (sem apagar o histórico).

Estados: `Fixada` (vem do prompt do projeto) · `Proposta` (aguardando confirmação) · `Substituída`.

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
- **Verificado em fonte oficial:** .NET 10 é LTS, lançado em 11/11/2025, com suporte até 14/11/2028 (https://dotnet.microsoft.com/platform/support-policy). Uma prévia do .NET 11 existe, mas não é indicada para produção e **não será usada**.
- **Consequências:** qualquer SDK `10.0.x` serve. Pacotes devem ser compatíveis com `net10.0`.

## D-003 — Nome do projeto e organização de pastas
- **Estado:** Fixada (confirmada na validação da Etapa 1, 01/11/2026). **Etapa:** 1.
- **Decisão:** solução `CondoPackages`, com `src/CondoPackages.Web` e `tests/CondoPackages.Tests`.
- **Alternativas:** nome em português (ex.: `Encomendas`), projeto único sem pasta `src/`.
- **Motivo:** convenção comum, separa código de testes, escala sem reorganizar.
- **Consequências:** renomear depois custa trabalho; se preferir outro nome, altere **antes** de executar os comandos.

## D-004 — Idioma
- **Estado:** Fixada (confirmada na validação da Etapa 1, 01/11/2026). **Etapa:** 1.
- **Decisão:** identificadores de código em inglês (`Package`, `Apartment`, `RecipientName`, como no modelo do prompt); interface e documentação em português do Brasil.

## D-005 — Formato do arquivo de solução: `.slnx`
- **Estado:** Fixada (confirmada na validação da Etapa 1, 01/11/2026). **Etapa:** 1 (01/11/2026).
- **Contexto:** a partir do .NET 10, `dotnet new sln` gera `.slnx` por padrão (https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/10.0/dotnet-new-sln-slnx-default).
- **Alternativa:** `dotnet new sln --format sln` (formato clássico).
- **Motivo:** é o padrão atual do SDK, em XML legível e com diffs menores.
- **Consequências:** ferramentas muito antigas podem não abrir `.slnx`; o SDK e editores atuais suportam.

## D-006 — Projeto de testes referencia o projeto Web
- **Estado:** Fixada (confirmada na validação da Etapa 1, 01/11/2026). **Etapa:** 1.
- **Motivo:** permitirá testar regras e, nas etapas seguintes, a aplicação completa.
- **Consequências:** pacotes de teste adicionais (ex.: testes de integração, Testcontainers) só entram quando houver necessidade, com justificativa.

## D-007 — IDE e arquivos de IDE
- **Estado:** Fixada. **Etapa:** 1 (01/11/2026).
- **Contexto:** o responsável usa JetBrains Rider. O Rider cria a pasta `.idea/` e agrupamentos visuais (como `config`) na árvore de projetos.
- **Decisão:** esses itens são do IDE e não fazem parte da arquitetura. O projeto não depende de um IDE específico: tudo funciona com `dotnet` na linha de comando.
- **Observação:** a árvore do Rider mostrou arquivos soltos (`nunit.engine*.dll`, `NUnit3.TestAdapter.*`, `testcentric*.dll`) e uma pasta `net8.0` no projeto de testes. O responsável os considerou um comportamento do Rider; **não foram investigados** e não foi verificado se entraram no commit. Se houver dúvida, ver `docs/PROGRESS.md` (Problemas pendentes).

---

## Decisões pendentes (a confirmar com o responsável pelo condomínio, em etapas futuras)

- Política de retenção e exclusão de dados (LGPD) — o prazo **não** será inventado.
- Quem pode consultar os registros e por quanto tempo.
- Fuso horário do condomínio para exibição (armazenamento em UTC).
- Estratégia de backup e plano de hospedagem (Etapa 10).
