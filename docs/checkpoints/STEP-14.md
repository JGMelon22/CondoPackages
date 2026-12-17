# STEP-14 — Detalhes da encomenda e assinatura de quem retira (D-035)

_Concluída em 16/12/2026, **por relato** (roteiros manuais; sem saídas de comandos coladas na conversa, exceto o script da migração)._
Ramos `feat/step-14-delivery-details` (14.A) e `feat/step-14-delivery-signature` (14.B).

## 1. Objetivo

Duas melhorias em Encomendas: uma tela de **detalhes** somente leitura (14.A) e a **foto da assinatura** de quem retira a
encomenda, obrigatória nas novas entregas (14.B). Escopo aprovado em 15/12/2026 ("Aprovo todas as decisões", D-035). É uma mudança de
escopo: o `PROMPT.md` (seção 3) excluía assinaturas; a exceção vale só para a foto da assinatura.

## 2. O que foi feito

| Passo | Entrega |
| --- | --- |
| 14.1 | Decisões (`DECISIONS.md`, D-035) |
| 14.A.1 | `DeliveryDetails` e `GetDetailsAsync` (nomes de quem registrou, entregou e cancelou) |
| 14.A.2 | Ação `Details` e `Details.cshtml` (somente leitura) |
| 14.A.3 | Link "Detalhes" na tabela e nos cartões da listagem |
| 14.B.1 | Tabela `delivery_signatures` (migração `AddDeliverySignatures`, script revisado antes de aplicar) |
| 14.B.2 | `SignatureImageValidator` (tamanho e tipo pelos primeiros bytes) e testes unitários |
| 14.B.3 | `DeliverAsync` com `Stream`; `DeliveryInvalidSignature` no `DeliverOutcome`; `ReadWithinLimitAsync` |
| 14.B.4 | `DeliveryViewModel` com `IFormFile`, `Deliver.cshtml` em `multipart/form-data`, limites do pedido; fim do `DeliverAsync` antigo |
| 14.B.5 | `HasSignature`, `GetSignatureAsync`, ação `GET Deliveries/Signature/{id}` e a imagem nos detalhes |
| 14.B.6 | Roteiro final e documentos |

## 3. Decisões e desvios

- **Acesso à imagem (revisão do D-035):** `Operator` **e** `Admin` veem a foto (os porteiros precisam vê-la). O D-035 restringia ao `Admin`. A ação herda o `[Authorize(Roles = Roles.OperatorOrAdmin)]` do controller.
- **Dois `SaveChanges` na mesma transação** (entrega e auditoria; depois a assinatura), no lugar do "mesmo `SaveChanges`" do D-035: o conflito do duplo clique precisa sair do `UPDATE` com o `xmin` (`DeliveryConflict`) e não de uma violação de chave primária no `INSERT` da assinatura.
- **Campo da foto:** `accept="image/jpeg,image/png"` (o D-035 dizia `image/*`) e `capture`. Script curto recusa, no navegador, foto acima de 5 MiB (cortesia; o servidor decide).
- **Limite de 5 MiB mantido** (5 * 1024 * 1024 bytes). Média das fotos da câmera do responsável: ~3,5 MB. Limite do pedido: 5 MiB mais 64 KiB (`RequestSizeLimit` e `RequestFormLimits`). `ReadWithinLimitAsync` lê em blocos e para ao passar do limite.
- **Detalhes:** nomes por subconsultas escalares em `AspNetUsers` (só `UserName`), no lugar do `LEFT JOIN` do plano; `HasSignature` por `EXISTS`; os bytes nunca são carregados nos detalhes.
- **Cabeçalhos:** a ação da imagem define `X-Content-Type-Options: nosniff` e `no-store`, porque o `Program.cs` não configura cabeçalhos de segurança.
- **`DeliverAsync` com ponte:** a sobrecarga com `Stream` conviveu com a antiga entre o 14.B.3 e o 14.B.4; a antiga foi removida no 14.B.4.
- **Fora do plano (decisão do responsável, 16/12/2026):** o `AutoValidateAntiforgeryToken` global **foi retirado de propósito**; cada ação que altera dados leva `[ValidateAntiForgeryToken]`. O D-030 (item 2), o `ARCHITECTURE.md` e o `HANDOFF.md` diziam o contrário e foram corrigidos nesta etapa.
- **Propostas registradas, não aprovadas:** otimização das imagens com Magick.NET (D-036; `ImageMagick.md`; por último) e a revisão do relatório `.xlsx` (D-027; chat novo).

## 4. Verificação (por relato, 16/12/2026)

- **14.A:** build e testes verdes; a tela de detalhes e o link na listagem funcionando ("tela carregando e na moral").
- **14.B.1:** o script da migração foi colado e revisado (só `CREATE TABLE delivery_signatures`, PK e FK `RESTRICT`, sem `DROP`); migração aplicada **no banco local**; `has-pending-model-changes` sem mudanças.
- **14.B.2 e 14.B.3:** testes verdes (52 esperados; a contagem não foi colada). Um erro de compilação (`DbSet` ausente no `AppDbContext` local) foi corrigido.
- **14.B.4 e 14.B.5:** roteiros manuais ("Feito", "Confirmo"), sem o resultado de cada passo: entrega com foto, recusa de foto inválida, foto acima do limite, duplo clique, duas abas, `Admin` e `Operator` vendo a imagem, entrega anterior com "Sem assinatura", login e 404, cabeçalhos.

**Não verificado por teste:** a atomicidade do `DeliverAsync` com duas gravações (só leitura do código), o que o navegador mostra com foto acima do limite e o JavaScript desligado, e a ausência da foto no log (conferido só pela leitura do `Program.cs`: não há `EnableSensitiveDataLogging`).

## 5. Pendências e riscos

1. A migração `AddDeliverySignatures` **só foi aplicada no banco local**: aplicar no Render **antes** de publicar o código da Etapa 14. Merge da `dev` na `main` e deploy (Etapas 11 a 14): não informados.
2. **Retenção** das imagens (e pedido do titular, LGPD): pendente com o responsável pelo condomínio; sem rotina de exclusão.
3. **Espaço do banco:** com ~3,5 MB por foto, poucos GB duram meses (ex.: 5 GB e 20 entregas por dia, ~73 dias; números ilustrativos). Resolver antes de dados reais: otimização (D-036), retenção ou mais espaço.
4. Sem `AutoValidateAntiforgeryToken` global: uma ação de escrita nova sem o atributo fica desprotegida, e nenhum teste falha nesse caso (teste por reflexão opcional).
5. Nenhum cabeçalho de segurança configurado no `Program.cs` (só a ação da imagem define o `nosniff`).
6. Os testes da Etapa 14 são só do validador (lógica pura); a integração segue declinada (D-028).
7. Antes de dados reais: `checkpoints/STEP-10.md`, seção 5.

## 6. Lições

- `FindAsync` com `CancellationToken` exige `new object[] { id }`: um objeto anônimo vira valor de chave.
- A configuração do EF registra a entidade no modelo e gera a migração, mas o acesso por `dbContext.X` exige o `DbSet`.
- Ler o corpo de um upload com limite (`ReadWithinLimitAsync`), em vez de confiar no `Length` do pedido.
- Dois `SaveChanges` na mesma transação quando a ordem dos comandos importa para o tratamento do conflito.
- Documento que afirma proteção global exige conferir o `Program.cs` (de novo): o código é a fonte da verdade.
- O espaço do banco, e não o código, é o limite real de um recurso que guarda imagens.
