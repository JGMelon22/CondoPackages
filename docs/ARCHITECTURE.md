# Arquitetura

_Última atualização: Etapa 1 (pendente de validação)._

> Este documento descreve somente o que **existe** (ou será criado pelos comandos da etapa atual). Itens planejados aparecem separados, como proposta.

## Visão geral

Aplicação web **monolítica** em ASP.NET Core MVC (Controllers + Views). Uma única aplicação cuida das páginas, do processamento das requisições e, nas próximas etapas, do acesso ao banco.

```text
Navegador ──HTTP(S)──▶ CondoPackages.Web (ASP.NET Core MVC)
                         ├── Controllers  → recebem requisições
                         ├── Views (Razor) → renderizam HTML (Bootstrap)
                         └── wwwroot       → CSS/JS estáticos
```

## Projetos

| Projeto | Caminho | Responsabilidade |
| --- | --- | --- |
| `CondoPackages.Web` | `src/CondoPackages.Web` | Aplicação MVC: controllers, views, configuração, arquivos estáticos. |
| `CondoPackages.Tests` | `tests/CondoPackages.Tests` | Testes automatizados com NUnit. Referencia o projeto Web. |

A solução (`CondoPackages.slnx`) agrupa os dois projetos.

## Estado atual do código (Etapa 1)

- Estrutura gerada pelo template `dotnet new mvc` (HomeController, views padrão, layout com Bootstrap, `Program.cs`).
- Nenhuma regra de negócio, banco, autenticação ou entidade existe ainda.

## Dependências importantes

- .NET 10 SDK (LTS).
- Bootstrap, jQuery e jQuery Validation: arquivos estáticos incluídos pelo template em `wwwroot/lib` (a confirmar na validação).

## Proposta para as próximas etapas (ainda NÃO implementado)

- **Etapa 2:** `DbContext` e entidades no próprio projeto Web (pastas como `Data/` e `Models/`), PostgreSQL via EF Core.
- **Etapa 3:** ASP.NET Core Identity com cookies.
- Criar projetos adicionais somente com benefício claro; o plano é manter dois projetos.
