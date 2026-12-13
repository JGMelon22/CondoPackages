# Etapa 12 — Polimento visual

**Concluída em 13/12/2026 (por relato).** Decisões: D-033.

## O que foi feito
- **12.1** Proposta de navbar e tela inicial, aprovada.
- **12.2** Navbar "Portaria" com grupos por papel; `site.css` voltou a ser carregado, com letras e áreas de toque maiores;
  saíram o `bootstrap.min.css` e o rodapé. O `_Layout` anterior divergia do D-030 (item 7).
- **12.3** Início como balcão: busca, registro, total e 10 pendentes recentes; entrega bem-sucedida volta ao início.
- **12.4** Listagem em cartões abaixo de 992px, filtros recolhidos e motivo do cancelamento (visível também ao `Operator`).
- **12.5** Telas de cadastro, entrega e cancelamento ajustadas para o celular.

## Validação e limites
- Confirmada por relato; `dotnet build` e `dotnet test` não foram informados à parte. Nenhum teste novo.
- A listagem repete o HTML (cartões e tabela): campo novo entra nos dois.
- "Voltar" na entrega leva ao início, mesmo para quem veio da listagem.
- Merge e deploy da Etapa 12: **não informados**.
