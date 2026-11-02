# Handoff — retomada em nova conversa

_Última atualização: 02/11/2026 — Etapa 1 concluída; Etapa 2 em andamento (falta o Passo 2.6)._

## 1. Objetivo do projeto

Sistema web simples de **controle de encomendas** recebidas na portaria de um condomínio, para substituir o caderno físico. Porteiros (`Operator`) e administradores (`Admin`) registram, consultam e marcam encomendas como entregues, com histórico de auditoria. Foco exclusivo em encomendas.

## 2. Stack e restrições obrigatórias

- C#, ASP.NET Core 10 (LTS), **MVC com Controllers + Views** (não Razor Pages), Bootstrap do template padrão.
- EF Core + PostgreSQL (provedor Npgsql); ASP.NET Core Identity com cookies; NUnit; Git; Render como opção de hospedagem (a avaliar na Etapa 10 com documentação oficial atual).
- **Ambiente:** somente Claude Web gratuito (claude.ai). O assistente **não** acessa meu computador, não executa comandos, não faz commits nem deploy. Eu crio os arquivos e rodo tudo localmente. IDE: JetBrains Rider.
- Sem frontend separado, API independente, microsserviços, filas, cache, CQRS/MediatR, abstrações sem necessidade.
- Responder em português brasileiro, em etapas pequenas, parando ao fim de cada etapa. Sugerir mensagens de commit em português (prefixo Conventional Commits em inglês, D-014).
- Nunca pedir senhas, tokens, strings de conexão reais ou dados reais de moradores.

## 3. Estado real da implementação

- **Etapa 1 concluída** (confirmada em 01/11/2026, por relato).
- **Etapa 2 em andamento.** Passos 2.1 a 2.5 feitos:
  - PostgreSQL em Docker (`localhost:5432`), banco `condopackages_dev`, usuário `postgres` (somente desenvolvimento).
  - Pacotes: Npgsql 10.0.3 (EF Core 10.0.4), `Microsoft.EntityFrameworkCore.Design`, `EFCore.NamingConventions` (snake_case). `dotnet-ef` 10.0.14, global, **sem manifest**.
  - User Secrets com a chave `ConnectionStrings:Default`.
  - `Models/Package.cs` (+ enum `PackageStatus`), `Data/AppDbContext.cs` (configuração dentro do `OnModelCreating`), registro no `Program.cs` com `UseNpgsql` e `UseSnakeCaseNamingConvention`.
  - Migração `InitialCreate` aplicada: tabela `packages` vista no DBeaver (saída do comando não foi colada).
- **Não existe:** Identity, regras de negócio, telas de encomendas. O `AppDbContext` ainda não é usado por nenhum controller.
- O assistente **não viu** o conteúdo atual do `.csproj` do projeto Web nem o `Program.cs` final. Peça esses arquivos.

## 4. Etapa atual e critérios pendentes

**Etapa 2.** Critério: a aplicação acessa o banco local e as migrações funcionam.
- As migrações funcionam: confirmado.
- **A aplicação acessa o banco: pendente (Passo 2.6).**

Pendências que **não bloqueiam**: versões do `EFCore.NamingConventions`, do pacote `Design` e do PostgreSQL não registradas; arquivos soltos de NUnit no projeto de testes (atribuídos ao Rider, não investigados); push ao GitHub não confirmado; commits da migração e da documentação não informados.

## 5. Estrutura de diretórios

Planejada (D-003):

```text
condo-packages/
├── CondoPackages.slnx
├── .gitignore
├── README.md
├── docs/
│   ├── ROADMAP.md  PROGRESS.md  ARCHITECTURE.md  DECISIONS.md  HANDOFF.md
│   └── checkpoints/STEP-01.md  STEP-02.md
├── src/CondoPackages.Web/        # MVC: Controllers/, Models/, Data/, Migrations/, Views/, wwwroot/, Program.cs
└── tests/CondoPackages.Tests/    # NUnit; referencia o projeto Web
```

⚠️ **Divergência não resolvida:** um log de build da Etapa 2 mostrou os projetos em `CondoPackages.Web/` e `CondoPackages.Tests/` **na raiz** do repositório local (sem `src/` e `tests/`), dentro de uma pasta chamada `CondoPackages`. Verificar com `ls` na raiz e decidir: corrigir a documentação ou mover os projetos. Até lá, os comandos devem ser executados **a partir da pasta do projeto Web**.

`.idea/` e as pastas `config` aparecem por causa do Rider e não fazem parte da arquitetura.

## 6. Arquivos importantes

| Arquivo | Propósito |
| --- | --- |
| `docs/HANDOFF.md` | Este arquivo. |
| `docs/ROADMAP.md` | Etapas, estados, critérios. |
| `docs/PROGRESS.md` | Progresso real e pendências. |
| `docs/DECISIONS.md` | Decisões D-001 a D-015 e pendências de negócio. |
| `docs/ARCHITECTURE.md` | Arquitetura e modelo de dados atuais. |
| `docs/checkpoints/STEP-01.md`, `STEP-02.md` | Registro de cada etapa. |
| `Program.cs` (projeto Web) | Configuração da aplicação (registro do `DbContext`; será alterado na Etapa 3). |
| `Data/AppDbContext.cs`, `Models/Package.cs`, `Migrations/` (projeto Web) | Camada de dados. |

## 7. Decisões já tomadas (não rediscutir sem motivo)

D-001 MVC monolítico · D-002 .NET 10 LTS · D-003 nome `CondoPackages`, pastas `src/` e `tests/` (**divergência a resolver**) · D-004 código em inglês, UI/docs em pt-BR · D-005 `.slnx` · D-006 testes referenciam o Web · D-007 Rider · D-008 provedor Npgsql 10.x · D-009 snake_case via `EFCore.NamingConventions` · D-010 configuração inline no `OnModelCreating` · D-011 PostgreSQL em Docker, `postgres` só em desenvolvimento · D-012 `ConnectionStrings:Default` no User Secrets · D-013 `dotnet-ef` global, sem manifest · D-014 commits em pt-BR · D-015 modelo inicial de `Package` (**provisório**). Detalhes em `DECISIONS.md`.

## 8. Comandos relevantes

Na raiz do repositório:

```bash
dotnet build
dotnet test
dotnet run --project <pasta do projeto Web>
```

Na pasta do projeto Web:

```bash
dotnet ef migrations add <Nome>
dotnet ef database update
dotnet user-secrets list      # imprime a senha: não colar a saída na conversa
```

## 9. Resultados de testes confirmados por mim

- `dotnet build`: OK (log de build com 0 erros e 0 avisos; reconfirmado por relato).
- `dotnet test`: o teste de exemplo passou na Etapa 1 (relato); **não** reexecutado e informado na Etapa 2.
- `dotnet ef database update`: OK; tabela `packages` vista no DBeaver.
- Aplicação lendo o banco em execução: **ainda não validado** (Passo 2.6).

## 10. Erros conhecidos e questões em aberto

- Nenhum erro conhecido.
- **Passo 2.6 pendente** e **divergência de estrutura de pastas** (seção 5).
- **O `PROMPT.md` não chegou à conversa anterior.** O modelo de `Package` (campos e tamanhos) foi proposto sem compará-lo com o prompt, e a dúvida sobre classes de configuração em `Data/Infra` também depende dele. Enviar o `PROMPT.md` e **comparar** (D-010, D-015).
- Senha de desenvolvimento reaproveitada de um projeto antigo e já compartilhada em uma conversa: não reutilizar fora da máquina local; usar senha nova em qualquer ambiente acessível pela rede (Etapa 10).
- Em aberto (futuro): retenção de dados/LGPD, fuso horário do condomínio, backup e plano de hospedagem.
- Recomendação ainda não aplicada: salvar o `PROMPT.md` em `docs/PROMPT.md`, para versioná-lo junto com o projeto.

## 11. Próxima tarefa concreta

1. **Passo 2.6:** validar o acesso ao banco **pela aplicação**. Adicionar, de forma **temporária**, logo após `var app = builder.Build();`, um bloco que cria um escopo, obtém o `AppDbContext`, imprime `CanConnectAsync()` e `Packages.CountAsync()`; rodar em `Development` (esperado: `True` e `0`); **remover o bloco** e não commitá-lo.
2. Resolver a divergência de estrutura de pastas e comparar o modelo de `Package` com o `PROMPT.md`.
3. Com a minha confirmação, marcar a **Etapa 2 como `Concluída`** (atualizar `ROADMAP.md`, `PROGRESS.md`, `HANDOFF.md`, `STEP-02.md`).
4. Só então começar a **Etapa 3 — Identity e autorização**, em passos pequenos, parando ao final.

## 12. Como continuar em uma conversa nova

1. Enviar ao assistente: o `PROMPT.md` completo, este `HANDOFF.md`, `docs/checkpoints/STEP-02.md`, `docs/PROGRESS.md`, `docs/ROADMAP.md`, `<pasta do projeto Web>/CondoPackages.Web.csproj`, `<pasta do projeto Web>/Program.cs` e a saída de `ls` na raiz do repositório.
2. Pedir que leia o estado documentado, identifique a próxima tarefa, **não repita as Etapas 1 e 2.1–2.5** e destaque qualquer contradição entre os documentos e o código enviado.
3. Mensagem sugerida: "Leia o PROMPT.md e o HANDOFF.md. A Etapa 1 está concluída e a Etapa 2 está em andamento: faltam o Passo 2.6 e conferir o modelo de Package com o prompt. Comece por aí, em passos pequenos, e pare ao final para minha confirmação."
4. Nunca enviar senhas, tokens ou strings de conexão reais.
