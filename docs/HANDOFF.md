# Handoff — retomada em nova conversa

_Última atualização: 01/11/2026 — Etapa 1 pendente de validação._

## 1. Objetivo do projeto

Sistema web simples de **controle de encomendas** recebidas na portaria de um condomínio, para substituir o caderno físico. Porteiros (`Operator`) e administradores (`Admin`) registram, consultam e marcam encomendas como entregues, com histórico de auditoria. Foco exclusivo em encomendas.

## 2. Stack e restrições obrigatórias

- C#, ASP.NET Core 10, **MVC com Controllers + Views** (não Razor Pages), Bootstrap do template padrão.
- EF Core + PostgreSQL; ASP.NET Core Identity com cookies; NUnit; Git; Render como opção de hospedagem (a avaliar na Etapa 10 com documentação oficial atual).
- **Ambiente:** somente Claude Web gratuito (claude.ai). O assistente **não** acessa meu computador, não executa comandos, não faz commits nem deploy. Eu crio os arquivos e rodo tudo localmente.
- Sem frontend separado, API independente, microsserviços, filas, cache, CQRS/MediatR, abstrações sem necessidade.
- Responder em português brasileiro, em etapas pequenas, parando ao fim de cada etapa.
- Nunca pedir senhas, tokens, strings de conexão reais ou dados reais de moradores.

## 3. Estado real da implementação

- **Nada foi confirmado como executado.** Os comandos e documentos da Etapa 1 foram **fornecidos**, mas eu (usuário) ainda não compartilhei resultados.
- Não existe código de negócio. Quando os comandos forem executados, haverá apenas o template MVC padrão e um projeto NUnit com o teste de exemplo.

## 4. Etapa atual e critérios pendentes

**Etapa 1 — Fundação do projeto** (aguardando validação).

Pendente de confirmação:
- [ ] `dotnet --list-sdks` mostra um SDK 10.0.x.
- [ ] `dotnet build` conclui sem erros.
- [ ] `dotnet test` conclui e o teste de exemplo passa.
- [ ] `dotnet run --project src/CondoPackages.Web` abre a página inicial no navegador.
- [ ] Bootstrap presente em `src/CondoPackages.Web/wwwroot/lib/bootstrap`.
- [ ] Documentos salvos no repositório; estrutura compreendida.

## 5. Estrutura de diretórios esperada

```text
condo-packages/
├── CondoPackages.slnx
├── .gitignore
├── README.md
├── docs/ (ROADMAP, PROGRESS, ARCHITECTURE, DECISIONS, HANDOFF, checkpoints/STEP-01.md)
├── src/CondoPackages.Web/        # MVC
└── tests/CondoPackages.Tests/    # NUnit (referencia o projeto Web)
```

## 6. Arquivos importantes

| Arquivo | Propósito |
| --- | --- |
| `docs/HANDOFF.md` | Este arquivo: retomada. |
| `docs/ROADMAP.md` | Etapas, estados, critérios. |
| `docs/PROGRESS.md` | Progresso real e confirmado. |
| `docs/DECISIONS.md` | Decisões técnicas (D-001 a D-006) e pendências. |
| `docs/checkpoints/STEP-01.md` | Registro da Etapa 1. |

## 7. Decisões já tomadas (não rediscutir sem motivo)

D-001 MVC monolítico · D-002 .NET 10 LTS (suporte até 14/11/2028, fonte oficial) · D-003 nome `CondoPackages`, pastas `src/` e `tests/` (proposta) · D-004 código em inglês, UI/docs em pt-BR (proposta) · D-005 solução `.slnx` (padrão do .NET 10) · D-006 testes referenciam o Web. Detalhes em `DECISIONS.md`.

## 8. Comandos relevantes (na raiz do repositório)

```bash
dotnet --list-sdks
dotnet build
dotnet test
dotnet run --project src/CondoPackages.Web
```

A sequência completa de criação está em `docs/checkpoints/STEP-01.md`.

## 9. Resultados de testes confirmados por mim

Nenhum até o momento.

## 10. Erros conhecidos e questões em aberto

- Nenhum erro reportado.
- Em aberto: versão do NUnit e arquivos gerados pelo template `dotnet new nunit` no meu SDK (conferir o `.csproj` gerado).
- Em aberto (futuro): retenção de dados/LGPD, fuso horário, backup/hospedagem.

## 11. Próxima tarefa concreta

Executar os comandos da Etapa 1, compartilhar as saídas e, após a validação, atualizar `ROADMAP`, `PROGRESS`, `HANDOFF` e `STEP-01`. Só então iniciar a **Etapa 2 — PostgreSQL e EF Core**.

## 12. Como continuar em uma conversa nova

1. Enviar: o prompt completo do projeto, este `HANDOFF.md`, o checkpoint mais recente, `PROGRESS.md`, `ROADMAP.md` e as saídas/erros de comandos recentes.
2. Pedir ao assistente que leia o estado documentado, identifique a próxima tarefa, **não repita etapas confirmadas** e destaque contradições entre a documentação e o código.
3. Enviar os arquivos de código relevantes para a tarefa (o assistente não vê meu repositório).
4. Trabalhar em uma etapa pequena e parar ao final para confirmação.
