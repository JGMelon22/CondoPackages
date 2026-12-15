# CondoPackages — Controle de encomendas do condomínio

Sistema web simples para substituir o caderno físico de encomendas da portaria de um condomínio. Porteiros e
administradores registram as encomendas recebidas, consultam, marcam como entregues e mantêm um histórico de auditoria.
O foco é **exclusivamente o controle de encomendas**.

> **Estado atual (15/12/2026):** Etapas 1 a 13 concluídas. Publicado no Render como **prova de conceito**: não use com dados
> reais de moradores. Detalhes em [`docs/PROGRESS.md`](docs/PROGRESS.md) e [`docs/ROADMAP.md`](docs/ROADMAP.md).

## O que já funciona

- Login individual por nome de usuário, com papéis `Operator` (porteiro) e `Admin`; sem cadastro público.
- Cadastro de encomendas, listagem com busca (apartamento ou destinatário), filtros por status e período e paginação.
- Entrega (com o nome de quem retirou) e cancelamento (com justificativa), com proteção contra duplo envio e concorrência.
- Auditoria das ações, consultável só pelo `Admin`.
- Gerenciamento de usuários pelo `Admin`: criar (com senha temporária), desativar, reativar, trocar o papel e redefinir a senha.
- Alterar a própria senha e troca obrigatória da senha temporária no primeiro acesso.
- Interface pensada para o celular: a tela inicial é o balcão (pendentes e atalho para entregar) e a listagem vira cartões em telas pequenas.

Ainda não existe: relatórios. O escopo do MVP, e o que está fora dele, está no [`docs/ROADMAP.md`](docs/ROADMAP.md).
A implantação está descrita em [`docs/checkpoints/STEP-10.md`](docs/checkpoints/STEP-10.md).

## Tecnologias

| Item | Escolha |
| --- | --- |
| Plataforma | C# / .NET 11 |
| Aplicação web | ASP.NET Core MVC (Controllers + Views) |
| Interface | Bootstrap (template padrão, tema `flatly`) |
| Banco de dados | PostgreSQL 18 + Entity Framework Core 11 (provedor Npgsql) |
| Autenticação | ASP.NET Core Identity com cookies |
| Testes | NUnit |
| Hospedagem (PoC) | Render, com Docker |

## Pré-requisitos

- [.NET SDK 11](https://dotnet.microsoft.com/download) (`dotnet --version` deve começar com `11.0`).
- [Git](https://git-scm.com/downloads).
- [Docker](https://docs.docker.com/get-docker/), para o PostgreSQL local.
- A ferramenta do EF Core: `dotnet tool install --global dotnet-ef --version 11.0.0`.
- Um editor de código (o projeto é desenvolvido no JetBrains Rider).

## Estrutura do repositório

```text
CondoPackages/
├── CondoPackages.slnx
├── CondoPackages.Web/        # aplicação ASP.NET Core MVC
├── CondoPackages.Tests/      # testes NUnit
├── docs/                     # documentação (ver abaixo)
└── README.md
```

Dentro de `CondoPackages.Web`: `Controllers/` (finos: validação do formulário, usuário logado e escolha da view), `Services/` (regras,
transações e auditoria, atrás de interfaces), `Models/`, `Data/` (EF Core e Identity) e `Views/`. O desenho completo está em
[`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md).

## Configuração do ambiente local

**1. Banco de dados.** Suba um PostgreSQL de desenvolvimento (a senha abaixo é um exemplo; use a sua):

```bash
docker run --name condopackages-db -e POSTGRES_PASSWORD=<senha-de-desenvolvimento> -p 5432:5432 -d postgres:18-alpine
```

Para não perder os dados ao recriar o contêiner, monte um volume (veja a documentação da imagem oficial `postgres`). Use o
usuário `postgres` **somente em desenvolvimento**.

**2. Segredos.** A string de conexão e o administrador inicial ficam nos *User Secrets*, nunca em arquivo versionado. Na
raiz do repositório:

```bash
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=condopackages_dev;Username=postgres;Password=<senha-de-desenvolvimento>" --project CondoPackages.Web
dotnet user-secrets set "Bootstrap:AdminUserName" "<nome-do-administrador>" --project CondoPackages.Web
dotnet user-secrets set "Bootstrap:AdminPassword" "<senha-com-10-ou-mais-caracteres>" --project CondoPackages.Web
```

A senha do administrador precisa ter 10 ou mais caracteres, com maiúscula, minúscula, número e símbolo. Os User Secrets só
são carregados no ambiente `Development`. Para conferir só os nomes das chaves:
`dotnet user-secrets list --project CondoPackages.Web | cut -d= -f1`.

**3. Migrações.** Aplique-as **antes** de executar a aplicação (ela consulta os papéis ao subir e não inicia sem o esquema):

```bash
dotnet ef database update --project CondoPackages.Web
```

Quem altera o modelo cria uma migração com `dotnet ef migrations add <Nome> --project CondoPackages.Web` e **revisa o
script** (`dotnet ef migrations script <de> <para> --project CondoPackages.Web`) antes de aplicar.

## Como executar a aplicação

Na raiz do repositório:

```bash
dotnet run --project CondoPackages.Web
```

O terminal mostra as URLs (por exemplo, `https://localhost:<porta>`). Entre com o administrador definido nos segredos e,
em **Usuários**, crie as contas dos porteiros: cada pessoa recebe uma senha temporária, mostrada uma única vez, e é obrigada
a trocá-la no primeiro acesso. Se o navegador reclamar do certificado HTTPS de desenvolvimento, rode uma vez
`dotnet dev-certs https --trust`.

## Como executar os testes

```bash
dotnet test
```

Hoje são testes unitários da lógica pura. Os testes de integração com banco foram declinados por ora (D-028).

## Documentação complementar

- [`docs/ROADMAP.md`](docs/ROADMAP.md): etapas e critérios de conclusão.
- [`docs/PROGRESS.md`](docs/PROGRESS.md): estado real, pendências e próxima ação.
- [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md): arquitetura atual e modelo de dados.
- [`docs/DECISIONS.md`](docs/DECISIONS.md): decisões técnicas vigentes.
- [`docs/HANDOFF.md`](docs/HANDOFF.md): resumo para retomar o trabalho em uma nova conversa.
- [`docs/PROMPT.md`](docs/PROMPT.md): instruções de trabalho do assistente.
- [`docs/checkpoints/`](docs/checkpoints/): um registro por etapa. 

## Licença

Apache 2.0