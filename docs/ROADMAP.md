# Roadmap

Legenda de estado: `Pendente` · `Em andamento` · `Aguardando validação` · `Concluída`

> Uma etapa só passa a `Concluída` depois que o responsável pelo projeto confirmar que os critérios foram atendidos.

_Última atualização: 02/11/2026._

## Visão geral

| # | Etapa | Estado | Depende de |
| --- | --- | --- | --- |
| 1 | Fundação do projeto | **Concluída** (confirmada em 01/11/2026) | — |
| 2 | PostgreSQL e EF Core | **Concluída** (confirmada em 02/11/2026) | 1 |
| 3 | Identity e autorização | Pendente (próxima) | 2 |
| 4 | Cadastro de encomendas | Pendente | 3 |
| 5 | Listagem, pesquisa e filtros | Pendente | 4 |
| 6 | Entrega e cancelamento | Pendente | 5 |
| 7 | Auditoria | Pendente | 6 |
| 8 | Gerenciamento de usuários | Pendente | 3, 7 |
| 9 | Revisão de segurança e testes | Pendente | 1–8 |
| 10 | Preparação e implantação (Render) | Pendente | 9 |

## Detalhamento

### Etapa 1 — Fundação do projeto
- Confirmar pré-requisitos e versão do SDK .NET.
- Criar aplicação MVC (Controllers + Views), confirmar Bootstrap, criar projeto NUnit.
- Executar a aplicação localmente; criar a documentação inicial.
- **Critério de conclusão:** a aplicação executa localmente e a estrutura criada é compreendida.
- **Estado:** Concluída — confirmada pelo responsável em 01/11/2026 (ver `checkpoints/STEP-01.md`).

### Etapa 2 — PostgreSQL e EF Core
- Acesso ao PostgreSQL, segredos de desenvolvimento, `DbContext`, primeiras entidades, migrações.
- **Critério:** a aplicação acessa o banco local e as migrações funcionam.
- **Passos:**
  - 2.1 PostgreSQL local em Docker e banco de desenvolvimento — feito (relato).
  - 2.2 Provedor Npgsql e ferramentas do EF Core — feito (build sem erros nem avisos).
  - 2.3 String de conexão no User Secrets — feito (relato).
  - 2.4 Entidade `Package` e `AppDbContext` — feito (relato; commit feito).
  - 2.5 Migração `InitialCreate` criada, revisada e aplicada — feito (tabela vista no DBeaver).
  - 2.6 Validar o acesso ao banco **pela aplicação em execução** — feito (relato do responsável em 02/11/2026; saída não colada).
- **Verificação adicional:** `dotnet ef migrations has-pending-model-changes --project CondoPackages.Web` informou que não há mudanças no modelo desde a última migração (saída colada em 02/11/2026).
- **Estado:** Concluída — confirmada pelo responsável em 02/11/2026 (ver `checkpoints/STEP-02.md`).

### Etapa 3 — Identity e autorização
- ASP.NET Core Identity, login/logout, papéis `Operator` e `Admin`, sem cadastro público, criação segura do primeiro administrador.
- **Critério:** usuários autorizados entram; páginas protegidas ficam inacessíveis sem a permissão adequada.
- **Estado:** Pendente (não iniciada).

### Etapa 4 — Cadastro de encomendas
- Modelo, validações, formulário MVC, associação ao usuário autenticado, testes.
- **Critério:** um usuário autorizado registra uma encomenda válida.

### Etapa 5 — Listagem, pesquisa e filtros
- Pendentes, pesquisa por apartamento/destinatário, filtros por status e período, paginação no banco.
- **Critério:** consulta sem carregar todos os registros; filtros verificáveis.

### Etapa 6 — Entrega e cancelamento
- Entrega com nome de quem retirou; cancelamento com justificativa; transições validadas; concorrência.
- **Critério:** transições proibidas são impedidas e conflitos tratados de forma compreensível.

### Etapa 7 — Auditoria
- `AuditEvent`, registro de criação/entrega/cancelamento/ações administrativas, mesma transação, página restrita a administradores.
- **Critério:** ações rastreáveis; falha de auditoria não deixa operação parcialmente persistida.

### Etapa 8 — Gerenciamento de usuários
- Criar/gerenciar usuários, ativar/desativar, restringir papéis, impedir ausência de administrador funcional, auditar.
- **Critério:** administração funciona e é protegida por autorização no servidor.

### Etapa 9 — Revisão de segurança e testes
- Revisar autenticação, autorização, CSRF, cookies, validação, logs, configuração e migrações; documentar limitações.
- **Critério:** riscos e limitações identificados; testes relevantes executados pelo responsável.

### Etapa 10 — Preparação e implantação
- Consultar documentação oficial atual do Render, avaliar plano gratuito, configurar produção, documentar migrações e bootstrap, definir backup/recuperação.
- Implantar somente após confirmação da estratégia.
- **Critério:** procedimento documentado; custos, limites, riscos e recuperação compreendidos.

## Fora do escopo do MVP

Portal de moradores, notificações, app móvel, PWA/offline, visitantes/veículos, ocorrências gerais, QR Code/código de barras, fotos/documentos/assinaturas, integrações com transportadoras, API REST separada, frontend SPA, microsserviços, filas/workers, cache (Redis), CQRS/MediatR, event sourcing e abstrações sem necessidade concreta.

Qualquer mudança de escopo exige aprovação explícita e registro em [`DECISIONS.md`](DECISIONS.md).
