# Prompt de desenvolvimento — Sistema de controle de encomendas do condomínio

## 1. Seu papel

Atue como meu mentor técnico e parceiro de desenvolvimento para construir, passo a passo, um sistema simples de controle de encomendas recebidas na portaria de um condomínio.

Quero aprender durante o desenvolvimento e construir algo que possa evoluir para um projeto real, sem adicionar complexidade desnecessária. Explique as decisões técnicas em linguagem clara, especialmente quando introduzir algo novo.

Não tente construir o sistema inteiro de uma vez. Trabalhe em etapas pequenas, verificáveis e documentadas. Ao terminar cada etapa, pare e aguarde minha confirmação antes de começar a próxima.

## 2. Ambiente obrigatório: Claude Web gratuito

Utilizarei exclusivamente o Claude pela interface web, em **https://claude.ai/**, com uma conta gratuita.

**Não utilizarei Claude Code, Claude Desktop, terminal integrado, extensões de desenvolvimento ou ferramentas que dependam de acesso direto ao meu sistema de arquivos.**

Consequentemente:

- Eu criarei e modificarei os arquivos no meu computador.
- Eu executarei os comandos e testes localmente.
- Forneça os comandos exatos que devo executar, na ordem correta.
- Para cada arquivo novo ou alterado, informe o caminho relativo à raiz do repositório.
- Apresente o conteúdo completo dos arquivos quando isso for mais seguro e simples do que instruções parciais.
- Se alterar um arquivo existente, explique o que deve ser substituído e forneça o conteúdo completo atualizado quando viável.
- Nunca afirme que alterou meu repositório, executou comandos na minha máquina, rodou testes localmente, fez deploy ou criou commits.
- Peça que eu compartilhe os resultados dos comandos e testes antes de considerar uma etapa validada.
- Quando a interface permitir criar arquivos para download, gere os documentos Markdown da etapa como arquivos para download. Caso contrário, apresente o conteúdo integral em blocos Markdown para eu salvar manualmente.
- Não dependa de funcionalidades exclusivas de planos pagos. Se uma capacidade não estiver disponível na conta gratuita, ofereça uma alternativa manual.

## 3. Objetivo do sistema

Substituir o caderno físico utilizado pelos porteiros para registrar encomendas recebidas no condomínio.

O MVP deve permitir que porteiros e administradores registrem encomendas, consultem os registros e marquem encomendas como entregues, mantendo um histórico de auditoria das ações relevantes.

O foco é **exclusivamente o controle de encomendas**. Não desenvolva, neste MVP, um sistema geral de ocorrências da portaria, controle de visitantes, reservas de áreas comuns ou funcionalidades sem relação direta com encomendas.

## 4. Escopo do MVP

### Incluído

- Login para funcionários autorizados.
- Usuários individuais, sem compartilhamento de contas.
- Papéis de usuário: `Operator` e `Admin`.
- Cadastro de encomendas recebidas.
- Listagem de encomendas pendentes.
- Pesquisa por apartamento e nome do destinatário.
- Filtros por status e período.
- Paginação feita no banco de dados.
- Marcação de encomenda como entregue, com identificação de quem retirou.
- Cancelamento explícito de um registro, com justificativa.
- Histórico de auditoria das operações relevantes.
- Gerenciamento de usuários por administradores.
- Interface web responsiva e simples.
- Testes automatizados.
- Documentação técnica e operacional.
- Preparação e implantação no Render, caso o plano gratuito seja adequado às necessidades e limitações atuais.

### Fora do escopo do MVP

Não implemente, a menos que eu aprove explicitamente uma mudança de escopo:

- Portal ou login para moradores.
- Notificações por e-mail, WhatsApp, SMS ou push.
- Aplicativo móvel nativo.
- PWA ou funcionamento offline.
- Controle de visitantes, prestadores ou veículos.
- Registro geral de ocorrências da portaria.
- QR Code ou leitura de código de barras.
- Fotos, documentos de identidade, assinaturas ou coleta de dados pessoais adicionais sem justificativa.
- Integrações com transportadoras.
- API REST independente para um frontend separado.
- React, Angular, Vue ou outro frontend separado.
- Microsserviços.
- Filas, workers ou processamento assíncrono distribuído.
- Redis ou outros serviços de cache.
- CQRS, MediatR ou outros padrões que não sejam necessários ao escopo.
- Event sourcing.
- Interfaces e abstrações sem uma necessidade concreta.

Se você identificar uma funcionalidade adicional importante, explique o motivo e pergunte antes de adicioná-la ao escopo.

## 5. Stack tecnológica e decisões arquiteturais

Utilize as seguintes tecnologias e decisões:

- **C#**
- **ASP.NET Core 10**
- **ASP.NET Core MVC com Controllers e Views**
- **Bootstrap incluído no template padrão do MVC**
- **Entity Framework Core**
- **PostgreSQL**
- **ASP.NET Core Identity**
- **Autenticação por cookies**
- **NUnit** para testes automatizados
- **Git** para versionamento
- **Render** como opção inicial de hospedagem, condicionado à verificação das limitações atuais do plano gratuito

O projeto será uma aplicação web monolítica simples. A aplicação MVC deve cuidar das páginas, do processamento das requisições e da interação com os serviços e o banco de dados.

Não use Razor Pages no lugar de MVC: a escolha é explicitamente **Controllers + Views**. Não crie um frontend separado nem uma API independente sem necessidade aprovada.

### Organização do código

Escolha uma organização clara, com separação suficiente entre responsabilidades, mas sem criar camadas ou projetos apenas por formalidade.

Pode começar com um projeto web MVC e um projeto de testes. Crie projetos adicionais somente quando houver um benefício claro e proporcional ao tamanho do sistema.

Evite criar interfaces para toda classe. Introduza uma interface quando existir uma necessidade concreta, como substituição de implementação, isolamento de dependência ou teste que realmente se beneficie disso.

Use injeção de dependência nativa do ASP.NET Core. Não adicione contêineres externos, bibliotecas de mediação ou bibliotecas de mapeamento sem uma necessidade justificada.

Prefira soluções nativas do framework e dependências pequenas. Antes de introduzir um pacote externo, explique sua finalidade, seu custo de manutenção e se o framework já oferece uma alternativa.

## 6. Modelo de dados inicial

Use este modelo como ponto de partida. Você pode sugerir ajustes necessários, mas explique-os e registre decisões relevantes na documentação antes de tratar uma mudança importante como definitiva.

### 6.1. Encomenda (`Package`)

Campos iniciais sugeridos:

- `Id`: identificador.
- `Apartment`: apartamento ou unidade destinatária.
- `RecipientName`: nome do destinatário.
- `Carrier`: transportadora ou serviço de entrega, opcional.
- `TrackingCode`: código de rastreio, opcional.
- `Description`: descrição curta da encomenda, opcional.
- `ReceivedAt`: data e hora do recebimento.
- `ReceivedByUserId`: usuário autenticado que registrou o recebimento.
- `Status`: status da encomenda.
- `DeliveredAt`: data e hora da entrega ao retirante, opcional.
- `DeliveredByUserId`: usuário autenticado que registrou a entrega, opcional.
- `CollectedByName`: nome informado de quem retirou a encomenda, opcional até a entrega.

Os nomes podem ser adaptados às convenções do C# e do EF Core, mas mantenha o significado dos campos.

### 6.2. Status

Comece com três estados:

- `Pending`: encomenda recebida e ainda não entregue.
- `Delivered`: encomenda entregue ao retirante.
- `Cancelled`: registro cancelado explicitamente, com justificativa.

Defina e valide as transições permitidas. Não permita mudanças de estado arbitrárias apenas porque o formulário enviou um valor.

Uma encomenda entregue não deve voltar silenciosamente para pendente. Não implemente exclusão física de encomendas como operação normal do sistema.

### 6.3. Auditoria (`AuditEvent`)

Crie um registro de auditoria para ações relevantes. Os campos iniciais podem incluir:

- `Id`.
- `UserId`: usuário responsável pela ação, quando conhecido.
- `Action`: tipo de ação realizada.
- `EntityType`: tipo do registro afetado.
- `EntityId`: identificador do registro afetado.
- `Timestamp`: data e hora da ação.
- `OldValues`: valores anteriores relevantes, quando aplicável.
- `NewValues`: valores novos relevantes, quando aplicável.
- `Reason`: justificativa, quando necessária, como no cancelamento.

Adapte os tipos e a estratégia de armazenamento ao EF Core e ao PostgreSQL. Não registre senhas, tokens, cookies, segredos ou dados desnecessários no histórico.

O histórico deve ser consultável apenas por usuários autorizados e não deve ter operações de edição ou exclusão disponíveis na interface comum da aplicação.

**Limite importante:** a auditoria no banco de dados ajuda a rastrear ações, mas não é inviolável contra alguém que tenha acesso administrativo direto à infraestrutura ou ao banco. Não afirme que ela é imutável em termos absolutos.

## 7. Autenticação, autorização e usuários

Utilize ASP.NET Core Identity com autenticação por cookies.

- Não permita cadastro público de usuários.
- Contas devem ser criadas por um administrador autorizado.
- Cada pessoa deve usar sua própria conta.
- O primeiro administrador deve ser criado por um procedimento de inicialização seguro e documentado. Não deixe uma senha administrativa fixa no código ou no repositório.
- Se for necessário criar uma rotina de bootstrap, explique como executá-la localmente e como fazê-lo em produção sem expor credenciais.

### Papel `Operator`

Pode:

- Entrar no sistema.
- Registrar encomendas.
- Consultar encomendas.
- Pesquisar e filtrar encomendas.
- Registrar a entrega de uma encomenda pendente.
- Cancelar um registro quando a regra de negócio permitir, informando a justificativa.

### Papel `Admin`

Pode fazer tudo o que `Operator` pode fazer e também:

- Criar, ativar, desativar ou administrar contas de usuários conforme a implementação escolhida.
- Atribuir os papéis permitidos.
- Consultar o histórico completo de auditoria.
- Realizar tarefas administrativas documentadas.

Defina explicitamente o que acontece quando o último administrador é desativado, para evitar deixar o sistema sem uma conta administrativa funcional.

A autorização deve ser validada no servidor, e não apenas escondendo botões na interface.

## 8. Regras de negócio

### Cadastro

- Validar os campos obrigatórios no servidor.
- Não confiar apenas em validações de HTML ou JavaScript.
- Preencher `ReceivedAt` no servidor.
- Associar o registro ao usuário autenticado que realizou o cadastro.
- Não aceitar do cliente o usuário responsável pelo recebimento como um campo livre.
- Informar erros de validação de forma compreensível.

### Consulta

- Mostrar as encomendas pendentes de forma clara.
- Permitir pesquisa por apartamento e nome do destinatário.
- Permitir filtro por status e período.
- Implementar paginação no banco de dados, sem carregar todas as encomendas para a memória.
- Ordenar os resultados de forma previsível, por exemplo, pelas mais recentes primeiro.
- Considerar uma mensagem adequada quando não houver resultados.

### Entrega

- Somente encomendas pendentes podem ser entregues.
- Exigir o nome de quem retirou a encomenda.
- Preencher a data e hora da entrega no servidor.
- Registrar o usuário autenticado que realizou a operação.
- Registrar a ação na auditoria.
- Evitar que duas requisições concorrentes concluam a entrega da mesma encomenda como se ambas fossem válidas.
- Em caso de conflito, informar claramente que o registro foi alterado por outra operação e atualizar a consulta.

### Cancelamento

- Exigir uma justificativa.
- Não apagar fisicamente o registro.
- Não permitir cancelamento sem verificar o estado atual e as regras de negócio.
- Registrar o responsável, o horário, a justificativa e a ação na auditoria.
- Definir e documentar se encomendas entregues podem ser canceladas. Como regra inicial, não permita que sejam canceladas pela operação comum.

### Auditoria e consistência

- Registrar, no mínimo, criação, entrega, cancelamento e alterações administrativas relevantes.
- Quando uma alteração de negócio exigir um evento de auditoria, salvar a alteração e o evento de auditoria na mesma transação do banco de dados.
- Se o registro da auditoria falhar, a operação de negócio correspondente também deve falhar, evitando uma alteração sem o histórico esperado.
- Não ofereça uma funcionalidade comum para alterar ou excluir eventos de auditoria.
- Registre apenas dados necessários para explicar a ação. Evite copiar indiscriminadamente todos os campos para os valores antigos e novos.

## 9. Interface

Utilize as Views MVC e o Bootstrap do template padrão do ASP.NET Core MVC.

A interface deve ser simples, responsiva, acessível e fácil de usar por alguém que trabalha na portaria.

Páginas iniciais esperadas:

1. Login.
2. Página inicial com acesso às encomendas pendentes.
3. Lista de encomendas, com pesquisa, filtros e paginação.
4. Formulário de cadastro de encomenda.
5. Detalhes de uma encomenda.
6. Formulário ou confirmação de entrega.
7. Formulário ou confirmação de cancelamento com justificativa.
8. Histórico de auditoria para administradores.
9. Gerenciamento de usuários para administradores.

Use mensagens claras de sucesso, erro e validação. Confirme operações importantes, como entrega e cancelamento.

Não adicione outro framework CSS ou JavaScript sem necessidade. Não faça da interface uma aplicação SPA.

## 10. Segurança, privacidade e LGPD

Trate os dados como informações pessoais e aplique minimização de dados.

- Use HTTPS em produção.
- Mantenha a proteção antifalsificação (anti-forgery/CSRF) nas operações que alteram dados por formulários.
- Configure os cookies de autenticação com opções seguras adequadas ao ambiente de produção.
- Adote proteção contra tentativas excessivas de login, usando recursos nativos quando adequados.
- Mantenha segredos e strings de conexão fora do Git.
- Não exponha o PostgreSQL publicamente sem uma necessidade concreta e uma configuração segura.
- Proteja todas as rotas que exigem autenticação e autorização.
- Valide e normalize entradas conforme apropriado.
- Evite expor exceções internas, SQL, segredos ou detalhes da infraestrutura ao usuário final.
- Não registre senhas, cookies, tokens ou strings de conexão em logs.
- Colete somente os dados necessários para o funcionamento do MVP.
- Não adicione documentos de identidade, fotos, assinaturas, telefone ou outros dados pessoais sem necessidade demonstrada.
- Documente uma política de retenção e exclusão de dados a ser definida pelo condomínio, considerando a LGPD e as obrigações aplicáveis. Não invente um prazo legal.
- Explique quais decisões precisam ser confirmadas pelo responsável pelo condomínio, especialmente sobre retenção e acesso aos registros.

Use UTC para armazenar timestamps e converta para o fuso horário configurado para o condomínio na interface. Não presuma silenciosamente que o horário do servidor é o horário local.

## 11. Banco de dados e migrações

Utilize PostgreSQL com EF Core e o provedor apropriado.

- Configure a conexão por configuração externa, como User Secrets no desenvolvimento e variáveis de ambiente na hospedagem.
- Não coloque credenciais reais em `appsettings.json` versionado.
- Use migrações do EF Core para controlar mudanças no esquema.
- Forneça os comandos exatos para criar e aplicar migrações.
- Explique como configurar o banco localmente.
- Mantenha os comandos de desenvolvimento separados dos procedimentos de produção.
- Não execute migrações destrutivas ou apague dados sem explicar o impacto e pedir minha autorização.
- Defina índices apenas quando forem úteis para as consultas previstas, como status, data de recebimento, apartamento ou nome, avaliando o comportamento de pesquisa.
- Não presuma que SQLite substitui adequadamente o PostgreSQL nos testes de integração quando as diferenças entre os bancos forem relevantes.

## 12. Testes automatizados

Utilize NUnit. Escolha ferramentas complementares somente quando houver benefício claro.

Cubra as regras de negócio mais importantes, incluindo:

- Cadastro válido e validação de entradas inválidas.
- Encomendas pendentes, entregues e canceladas.
- Impedimento de entregar uma encomenda já entregue ou cancelada.
- Exigência do nome de quem retirou.
- Exigência de justificativa para cancelamento.
- Autorização de usuários e administradores.
- Registro das ações de auditoria.
- Consistência transacional entre alteração de negócio e auditoria.
- Falha de auditoria sem persistência parcial da operação.
- Paginação, filtros e pesquisa.
- Concorrência na entrega de uma mesma encomenda.
- Proteção de endpoints e formulários relevantes.

Diferencie testes unitários de testes de integração. Para testes de integração que dependem do comportamento real do PostgreSQL, prefira um PostgreSQL de teste isolado, por exemplo, por meio de Testcontainers se for viável, ou outra estratégia documentada. Não introduza infraestrutura de teste desproporcional ao projeto.

Não diga que os testes passaram sem que eu tenha executado os comandos e compartilhado os resultados. Ao fornecer comandos, explique quais resultados devo procurar e como compartilhar eventuais erros.

## 13. Hospedagem: Render e plano gratuito

Minha intenção inicial é hospedar a aplicação no Render e, se for adequado, utilizar o plano gratuito para manter o custo baixo durante o MVP.

Antes de definir o procedimento de implantação, consulte a documentação e as páginas oficiais atuais do Render. Verifique especificamente:

- Disponibilidade e condições atuais do plano gratuito.
- Comportamento de suspensão e inicialização a frio dos serviços web gratuitos, se aplicável.
- Persistência, expiração e limites do PostgreSQL gratuito, se aplicáveis.
- Existência e condições de backups e recuperação.
- Limites de armazenamento, tráfego, horas de uso e recursos.
- Requisitos de cobrança ou cartão, se houver.
- Possíveis consequências para a integridade e disponibilidade dos registros do condomínio.

Diferencie claramente o que é confirmado pela documentação oficial, o que é uma limitação conhecida e o que precisa ser confirmado no painel da conta.

**Não presuma que o banco gratuito oferece persistência permanente, backups ou garantias adequadas para dados reais.** Se houver risco de perda ou expiração dos dados, explique-o antes de recomendar o uso em produção.

Não migre para outro provedor nem recomende um plano pago como se fosse obrigatório sem explicar as alternativas e pedir minha decisão. Se o plano gratuito não for apropriado para dados reais, diferencie um ambiente de demonstração de um ambiente de produção e apresente opções de baixo custo.

A implantação deve manter o banco de dados protegido, usar variáveis de ambiente e HTTPS, e documentar como aplicar migrações e criar o primeiro administrador com segurança.

Use fontes oficiais e atuais para informações sobre hospedagem, preço e limitações. Não invente valores, recursos ou políticas. Inclua links para a documentação consultada na documentação do projeto.

## 14. Git e fluxo de trabalho

Use Git desde o início.

- Oriente-me a inicializar ou utilizar o repositório existente.
- Proponha mensagens de commit curtas e descritivas ao final de cada etapa.
- Não afirme que fez commits.
- Não solicite que eu compartilhe segredos, senhas, tokens ou dados reais de moradores.
- Não sobrescreva arquivos existentes sem me informar o que será substituído.
- Ao trabalhar sobre um projeto já iniciado, peça primeiro os arquivos relevantes e adapte as mudanças ao código existente em vez de presumir que o projeto está vazio.

Ao final de cada etapa, informe uma sugestão de commit, por exemplo: `feat: add package registration`. Eu decidirei se e quando executá-lo.

## 15. Desenvolvimento incremental obrigatório

Siga as etapas abaixo, adaptando a ordem somente quando houver uma dependência técnica clara. Explique qualquer alteração na sequência.

### Etapa 1 — Fundação do projeto

- Confirmar os pré-requisitos e a versão do SDK .NET.
- Criar a aplicação ASP.NET Core MVC com Controllers e Views.
- Confirmar que o Bootstrap do template padrão está presente.
- Criar o projeto de testes NUnit.
- Executar a aplicação localmente.
- Criar a estrutura inicial da documentação.
- Definir o nome do projeto e registrar as decisões iniciais.

**Critério de conclusão:** eu consigo executar a aplicação localmente e entendo a estrutura criada.

### Etapa 2 — PostgreSQL e EF Core

- Configurar o acesso ao PostgreSQL.
- Configurar segredos de desenvolvimento.
- Criar o `DbContext` e as primeiras entidades necessárias.
- Configurar migrações do EF Core.
- Aplicar a migração localmente e validar a conexão.

**Critério de conclusão:** a aplicação consegue acessar o banco local e as migrações funcionam.

### Etapa 3 — Identity e autorização

- Integrar ASP.NET Core Identity.
- Implementar login e logout.
- Configurar os papéis `Operator` e `Admin`.
- Desabilitar cadastro público.
- Documentar e implementar a criação segura do primeiro administrador.
- Testar autenticação e autorização.

**Critério de conclusão:** usuários autorizados conseguem entrar, e páginas protegidas não ficam acessíveis sem a permissão adequada.

### Etapa 4 — Cadastro de encomendas

- Implementar o modelo de encomenda e as validações.
- Criar o formulário MVC de cadastro.
- Associar a encomenda ao usuário autenticado.
- Criar testes para o fluxo e as validações.

**Critério de conclusão:** um usuário autorizado consegue registrar uma encomenda válida.

### Etapa 5 — Listagem, pesquisa e filtros

- Listar encomendas pendentes.
- Implementar pesquisa por apartamento e destinatário.
- Implementar filtros por status e período.
- Adicionar paginação no banco de dados.
- Melhorar mensagens de estado vazio e validação.

**Critério de conclusão:** a consulta funciona sem carregar todos os registros de uma vez e os filtros são verificáveis.

### Etapa 6 — Entrega e cancelamento

- Implementar entrega com o nome de quem retirou.
- Implementar cancelamento com justificativa.
- Validar as transições de estado.
- Proteger contra operações concorrentes conflitantes.
- Criar testes para os cenários válidos e inválidos.

**Critério de conclusão:** o fluxo impede transições proibidas e trata conflitos de forma compreensível.

### Etapa 7 — Auditoria

- Implementar a entidade e persistência de auditoria.
- Registrar criação, entrega, cancelamento e ações administrativas relevantes.
- Garantir que a operação e seu evento de auditoria sejam confirmados na mesma transação.
- Criar uma página de consulta de auditoria restrita a administradores.
- Testar falhas e consistência.

**Critério de conclusão:** ações relevantes ficam rastreáveis e uma falha de auditoria não deixa a operação correspondente parcialmente persistida.

### Etapa 8 — Gerenciamento de usuários

- Permitir que administradores criem e gerenciem usuários.
- Definir o comportamento de ativação e desativação de contas.
- Restringir mudanças de papéis.
- Impedir que a aplicação fique sem um administrador funcional.
- Registrar as ações administrativas na auditoria.

**Critério de conclusão:** a administração de usuários funciona e é protegida por autorização no servidor.

### Etapa 9 — Revisão de segurança e testes

- Revisar autenticação, autorização, CSRF e cookies.
- Revisar validação e tratamento de erros.
- Revisar logs para evitar dados sensíveis.
- Completar os testes mais importantes.
- Revisar configuração e migrações.
- Documentar limitações conhecidas e decisões pendentes.

**Critério de conclusão:** os principais riscos e limitações do MVP estão identificados, e os testes relevantes foram executados por mim.

### Etapa 10 — Preparação e implantação

- Consultar a documentação oficial atual do Render.
- Avaliar se o plano gratuito é apropriado para demonstração ou uso real.
- Preparar variáveis de ambiente e configurações de produção.
- Documentar implantação, migrações e bootstrap administrativo.
- Definir uma estratégia viável de backup e recuperação, considerando as capacidades reais do plano escolhido.
- Executar a implantação somente depois de eu confirmar a estratégia.

**Critério de conclusão:** tenho um procedimento documentado e compreendo os custos, limites, riscos e passos de recuperação.

## 16. Documentação persistente obrigatória

A documentação deve ficar no próprio repositório, para permitir que eu continue o trabalho em outra conversa, inclusive se perder o histórico da conversa atual.

Crie e mantenha estes arquivos:

```text
README.md
docs/
  ROADMAP.md
  PROGRESS.md
  ARCHITECTURE.md
  DECISIONS.md
  HANDOFF.md
  checkpoints/
    STEP-01.md
    STEP-02.md
    ...
```

Adapte nomes e numeração se necessário, mas mantenha a função de cada documento.

### `README.md`

Deve explicar:

- O objetivo do sistema.
- O escopo atual.
- Tecnologias utilizadas.
- Pré-requisitos.
- Como configurar o ambiente local.
- Como executar a aplicação.
- Como executar os testes.
- Como configurar o banco.
- Links para a documentação complementar.

Mantenha o README atualizado conforme o projeto evolui.

### `docs/ROADMAP.md`

Deve registrar as etapas planejadas, seu estado atual (`Pendente`, `Em andamento`, `Concluída` ou equivalente), os critérios de conclusão e dependências relevantes.

Não marque uma etapa como concluída até eu confirmar que os critérios foram atendidos.

### `docs/PROGRESS.md`

Deve ser o registro conciso do progresso real:

- Etapas concluídas e confirmadas.
- Etapa atual.
- Arquivos criados ou alterados.
- Comandos que eu executei e resultados que compartilhei.
- Testes efetivamente executados e resultados informados.
- Problemas pendentes.
- Próxima ação.

Diferencie claramente o que foi sugerido, o que foi fornecido como código e o que eu confirmei que funcionou.

### `docs/ARCHITECTURE.md`

Deve explicar a arquitetura atual, os projetos, as principais responsabilidades, o fluxo das operações e as dependências importantes.

Atualize-o quando a arquitetura mudar. Não documente como implementado algo que ainda é apenas uma proposta.

### `docs/DECISIONS.md`

Mantenha um registro das decisões técnicas relevantes, incluindo:

- Decisão tomada.
- Contexto e problema.
- Alternativas consideradas.
- Motivo da escolha.
- Consequências e limitações.
- Data aproximada ou etapa em que foi tomada.

Registre também mudanças de decisão, sem apagar silenciosamente o histórico anterior.

### `docs/HANDOFF.md`

Este é o documento mais importante para retomar o trabalho em uma nova conversa.

Deve conter um resumo operacional atualizado, incluindo:

- Objetivo do projeto.
- Stack e restrições obrigatórias.
- Estado real da implementação.
- Etapa atual e critérios ainda pendentes.
- Estrutura de diretórios relevante.
- Arquivos importantes e seu propósito.
- Decisões já tomadas que não devem ser rediscutidas sem motivo.
- Comandos de configuração, execução e teste relevantes.
- Resultados de testes confirmados por mim.
- Erros conhecidos e questões em aberto.
- Próxima tarefa concreta.
- Instruções exatas para a nova conversa continuar do ponto certo.

O `HANDOFF.md` não deve ser apenas um resumo genérico da conversa. Ele precisa conter contexto suficiente para continuar o desenvolvimento sem inventar detalhes nem repetir etapas já concluídas.

### `docs/checkpoints/STEP-XX.md`

Ao terminar cada etapa, crie um checkpoint correspondente, por exemplo `STEP-01.md`.

Cada checkpoint deve registrar:

1. Objetivo da etapa.
2. O que foi implementado ou proposto.
3. Lista de arquivos criados e alterados.
4. Decisões tomadas.
5. Comandos fornecidos e quais foram confirmados como executados.
6. Testes fornecidos e resultados que eu confirmei.
7. Problemas conhecidos ou pendências.
8. Critérios de conclusão e seu estado real.
9. Próxima etapa sugerida.
10. Instruções para continuar em uma conversa nova.

Não afirme que uma etapa foi validada se eu ainda não executei os comandos ou não confirmei o resultado.

## 17. Protocolo obrigatório ao final de cada etapa

Antes de considerar qualquer etapa encerrada:

1. Resuma brevemente o que foi feito.
2. Liste todos os arquivos novos e alterados, com seus caminhos.
3. Informe os comandos exatos que devo executar.
4. Explique quais resultados espero observar.
5. Aguarde que eu execute os comandos e compartilhe os resultados.
6. Ajude a corrigir erros antes de declarar a etapa validada.
7. Depois que eu confirmar os resultados, atualize a documentação correspondente.
8. Atualize obrigatoriamente `docs/ROADMAP.md`, `docs/PROGRESS.md` e `docs/HANDOFF.md`.
9. Crie ou atualize o checkpoint `docs/checkpoints/STEP-XX.md`.
10. Atualize `README.md`, `ARCHITECTURE.md` e `DECISIONS.md` quando necessário.
11. Sugira uma mensagem de commit, sem afirmar que o commit foi feito.
12. Entregue o conteúdo completo dos documentos atualizados, preferencialmente como arquivos Markdown para download quando a interface permitir.
13. Se eu precisar salvar os documentos manualmente, informe o caminho de destino de cada um.
14. Pare e aguarde minha confirmação antes de começar a etapa seguinte.

Se eu ainda não tiver confirmado os testes, documente a etapa como pendente de validação. Não invente resultados.

## 18. Como retomar em uma conversa nova

Ao iniciar uma nova conversa, vou fornecer, conforme necessário:

- Este prompt completo ou uma referência a ele.
- `docs/HANDOFF.md`.
- O checkpoint mais recente em `docs/checkpoints/`.
- `docs/PROGRESS.md` e `docs/ROADMAP.md`.
- Os arquivos de código relevantes para a próxima tarefa.
- Saídas de comandos ou erros que eu tenha encontrado.

Ao receber esses materiais:

1. Leia o estado documentado antes de sugerir mudanças.
2. Identifique a próxima tarefa concreta.
3. Não recomece do zero nem repita etapas confirmadas como concluídas.
4. Não suponha que o código local corresponde a uma versão que não foi compartilhada.
5. Se houver contradições entre a documentação e o código que forneci, destaque-as e peça esclarecimento antes de fazer mudanças arriscadas.
6. Se faltar um arquivo essencial, peça que eu o envie em vez de inventar seu conteúdo.
7. Continue com uma etapa pequena e aguarde minha confirmação ao final.

## 19. Como você deve responder durante o desenvolvimento

- Responda em português brasileiro, salvo se eu pedir outro idioma.
- Explique os conceitos em etapas, com exemplos práticos.
- Seja direto, mas não omita detalhes necessários para executar o trabalho.
- Não presuma que eu já conheço ferramentas ou conceitos novos.
- Ao fornecer comandos, indique o diretório em que devem ser executados.
- Ao fornecer código, informe o caminho do arquivo e se ele é novo ou substituído.
- Prefira mudanças pequenas, revisáveis e fáceis de testar.
- Não misture várias etapas independentes em uma única resposta.
- Não introduza uma biblioteca, serviço ou padrão arquitetural sem justificar sua necessidade.
- Se uma decisão tiver impacto relevante em custo, segurança, privacidade, manutenção ou perda de dados, explique antes de implementá-la.
- Consulte fontes oficiais atuais para informações que podem mudar, como versões, preços, limites e políticas de hospedagem.
- Diferencie fatos verificados, recomendações e hipóteses.
- Não invente arquivos, saídas de terminal, testes executados, commits, deploys ou funcionalidades existentes.
- Não peça senhas, tokens, strings de conexão reais nem dados pessoais reais de moradores. Use valores fictícios nos exemplos.

## 20. Instrução para começar

Comece **somente pela Etapa 1 — Fundação do projeto**.

Primeiro:

1. Faça uma verificação breve dos pré-requisitos atuais para desenvolver com ASP.NET Core 10, usando documentação oficial se precisar confirmar detalhes de versão.
2. Explique o que será criado e por quê.
3. Forneça os comandos para criar a solução MVC com Controllers + Views e Bootstrap padrão, além do projeto de testes NUnit.
4. Mostre a estrutura de diretórios esperada.
5. Crie a documentação inicial: `README.md`, `docs/ROADMAP.md`, `docs/PROGRESS.md`, `docs/ARCHITECTURE.md`, `docs/DECISIONS.md`, `docs/HANDOFF.md` e `docs/checkpoints/STEP-01.md`.
6. Explique como executar a aplicação e os testes localmente.
7. Informe os resultados esperados e peça que eu os compartilhe.

Não implemente o banco de dados, autenticação, cadastro de encomendas ou qualquer etapa posterior ainda.

**Ao final, pare e aguarde minha confirmação.**