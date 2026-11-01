# Handoff — retomada em nova conversa

_Última atualização: 01/11/2026 — Etapa 1 concluída; próxima: Etapa 2._

## 1. Objetivo do projeto

Sistema web simples de **controle de encomendas** recebidas na portaria de um condomínio, para substituir o caderno físico. Porteiros (`Operator`) e administradores (`Admin`) registram, consultam e marcam encomendas como entregues, com histórico de auditoria. Foco exclusivo em encomendas.

## 2. Stack e restrições obrigatórias

- C#, ASP.NET Core 10 (LTS), **MVC com Controllers + Views** (não Razor Pages), Bootstrap do template padrão.
- EF Core + PostgreSQL; ASP.NET Core Identity com cookies; NUnit; Git; Render como opção de hospedagem (a avaliar na Etapa 10 com documentação oficial atual).
- **Ambiente:** somente Claude Web gratuito (claude.ai). O assistente **não** acessa meu computador, não executa comandos, não faz commits nem deploy. Eu crio os arquivos e rodo tudo localmente. IDE: JetBrains Rider.
- Sem frontend separado, API independente, microsserviços, filas, cache, CQRS/MediatR, abstrações sem necessidade.
- Responder em português brasileiro, em etapas pequenas, parando ao fim de cada etapa.
- Nunca pedir senhas, tokens, strings de conexão reais ou dados reais de moradores.

## 3. Estado real da implementação

- **Etapa 1 concluída** (confirmada por mim em 01/11/2026, por relato).
- Existe: solução `CondoPackages.slnx`, projeto MVC `src/CondoPackages.Web` (template padrão, **autenticação = None**), projeto NUnit `tests/CondoPackages.Tests` (com o teste de exemplo `UnitTest1.cs`), `.gitignore` e documentação em `docs/`.
- **Não existe:** banco, EF Core, Identity, entidades, regras de negócio. O código do projeto é o template, ainda sem alterações minhas.
- O assistente **não viu** o conteúdo dos `.csproj` nem o `Program.cs`. Ao iniciar a Etapa 2, peça esses arquivos.

## 4. Etapa atual e critérios pendentes

Nenhuma etapa em andamento. **Próxima: Etapa 2 — PostgreSQL e EF Core** (critério: a aplicação acessa o banco local e as migrações funcionam).

Pendências da Etapa 1 que **não bloqueiam** (ver `PROGRESS.md`): versão do NUnit não registrada; arquivos soltos de NUnit no projeto de testes atribuídos ao Rider (não investigados); push ao GitHub não confirmado.

## 5. Estrutura de diretórios

```text
condo-packages/
├── CondoPackages.slnx
├── .gitignore
├── README.md
├── docs/
│   ├── ROADMAP.md  PROGRESS.md  ARCHITECTURE.md  DECISIONS.md  HANDOFF.md
│   └── checkpoints/STEP-01.md
├── src/CondoPackages.Web/        # MVC: Controllers/, Models/, Views/, wwwroot/, Program.cs
└── tests/CondoPackages.Tests/    # NUnit; referencia o projeto Web
```

`.idea/` e as pastas `config` aparecem por causa do Rider e não fazem parte da arquitetura.

## 6. Arquivos importantes

| Arquivo | Propósito |
| --- | --- |
| `docs/HANDOFF.md` | Este arquivo. |
| `docs/ROADMAP.md` | Etapas, estados, critérios. |
| `docs/PROGRESS.md` | Progresso real e pendências. |
| `docs/DECISIONS.md` | Decisões D-001 a D-007 e pendências de negócio. |
| `docs/checkpoints/STEP-01.md` | Registro da Etapa 1. |
| `src/CondoPackages.Web/Program.cs` | Configuração da aplicação (será alterado nas Etapas 2 e 3). |

## 7. Decisões já tomadas (não rediscutir sem motivo)

D-001 MVC monolítico · D-002 .NET 10 LTS (suporte até 14/11/2028, fonte oficial) · D-003 nome `CondoPackages`, pastas `src/` e `tests/` · D-004 código em inglês, UI/docs em pt-BR · D-005 solução `.slnx` · D-006 testes referenciam o Web · D-007 Rider como IDE. Detalhes em `DECISIONS.md`.

## 8. Comandos relevantes (na raiz do repositório)

```bash
dotnet build
dotnet test
dotnet run --project src/CondoPackages.Web
```

## 9. Resultados de testes confirmados por mim

- `dotnet build`: OK (relato).
- `dotnet test`: o teste de exemplo passou (relato; contagem exata não informada).
- Aplicação abre no navegador com Bootstrap (relato).

## 10. Erros conhecidos e questões em aberto

- Nenhum erro conhecido.
- Em aberto (Etapa 2): instalação do PostgreSQL local (nenhuma instalação foi confirmada até agora).
- Em aberto (futuro): retenção de dados/LGPD, fuso horário do condomínio, backup e plano de hospedagem.
- Recomendação ainda não aplicada: salvar o `PROMPT.md` em `docs/PROMPT.md`, para versioná-lo junto com o projeto.

## 11. Próxima tarefa concreta

**Etapa 2 — PostgreSQL e EF Core:** orientar a instalação do PostgreSQL local, configurar User Secrets, escolher e justificar o provedor Npgsql, criar `DbContext` e as primeiras entidades, criar e aplicar a primeira migração, validar a conexão. Parar ao final e aguardar confirmação.

## 12. Como continuar em uma conversa nova

1. Enviar ao assistente: o `PROMPT.md` completo, este `HANDOFF.md`, `docs/checkpoints/STEP-01.md`, `docs/PROGRESS.md`, `docs/ROADMAP.md`, `src/CondoPackages.Web/CondoPackages.Web.csproj`, `tests/CondoPackages.Tests/CondoPackages.Tests.csproj` e `src/CondoPackages.Web/Program.cs`.
2. Pedir que leia o estado documentado, identifique a próxima tarefa, **não repita a Etapa 1** e destaque qualquer contradição entre os documentos e o código enviado.
3. Mensagem sugerida: "Leia o PROMPT.md e o HANDOFF.md. A Etapa 1 está concluída. Comece pela Etapa 2, em passos pequenos, e pare ao final para minha confirmação."
4. Nunca enviar senhas, tokens ou strings de conexão reais.
