# Checkpoint — Etapa 10: Preparação e implantação (Render)

_12/12/2026 · Estado: **concluída como prova de conceito (PoC)**, confirmada pelo responsável em 12/12/2026._

> Publicação e testes em produção **por relato**, sem saídas, logs ou prints colados.

## 1. O que foi feito

Aplicação publicada no Render, com container Docker (.NET 11) e PostgreSQL do Render; variáveis de ambiente no painel;
funcionalidades testadas em produção. `AllowAnonymous` dos estáticos confirmado (três `curl` com 200).

## 2. Procedimento de publicação

1. **Migrações antes do deploy**, da máquina local, com a URL externa do banco no formato
   `Host=...;Port=5432;Database=...;Username=...;Password=...;SSL Mode=Require`:

```bash
read -rs -p "Conexao Render: " RENDER_DB; echo
dotnet ef database update --project CondoPackages.Web --connection "$RENDER_DB"
unset RENDER_DB
```

   Migração nova: revisar o script (`dotnet ef migrations script <de> <para>`) antes de aplicar.
2. `CondoPackages.Web/Dockerfile` e `.dockerignore` na raiz (o conteúdo final não foi conferido na conversa).
3. Web Service com runtime Docker, na mesma região do banco.
4. Variáveis: `ConnectionStrings__Default` (host interno), `Bootstrap__AdminUserName`, `Bootstrap__AdminPassword`,
   `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`, `ASPNETCORE_HTTP_PORTS=10000`.
5. No primeiro login, trocar a senha e apagar `Bootstrap__AdminPassword`.
6. Auto-deploy desligado é o recomendado, para o código não subir antes do esquema.

## 3. Custos e limites (documentação consultada em 12/12/2026)

- Gratuito: o serviço web desliga após 15 minutos sem tráfego e leva cerca de 1 minuto para voltar; o banco tem 1 GB,
  expira em 30 dias (mais 14 de carência, depois é apagado) e não tem backup. O Render desaconselha o uso em produção.
- Pago: web a partir de US$ 7/mês, banco a partir de US$ 6/mês, armazenamento a US$ 0,30/GB.
- Sem região no Brasil.
- Fontes: <https://render.com/docs/free>, <https://render.com/pricing>, <https://render.com/docs/deploys>,
  <https://render.com/docs/regions>, <https://render.com/docs/postgresql-backups>.

## 4. Recuperação sem `Admin` funcional

SQL direto no banco, **não testado** e fora da auditoria da aplicação.

**Administrador desativado ou bloqueado:**

```sql
UPDATE "AspNetUsers" SET lockout_end = NULL, access_failed_count = 0 WHERE user_name = '<nome>';
```

**Senha esquecida:** retirar o papel dos administradores, definir `Bootstrap__AdminUserName` com um nome **novo** (o antigo
continua existindo) e `Bootstrap__AdminPassword`, e reiniciar com um novo deploy.

```sql
DELETE FROM "AspNetUserRoles" WHERE role_id = (SELECT id FROM "AspNetRoles" WHERE name = 'Admin');
```

## 5. Riscos assumidos e pendências

- **Data Protection sem persistência:** restart ou deploy pode deslogar usuários e invalidar formulários abertos.
- **Sem backup.**
- **Não informado:** troca da senha do administrador, remoção de `Bootstrap__AdminPassword`, auto-deploy, plano do banco,
  região, data de criação e horário de Brasília em produção.
- **Antes de dados reais:** os dois riscos acima, plano do banco, LGPD e retenção, testes de integração (D-028),
  troca forçada no bootstrap, rate limiter e cabeçalhos de segurança.
