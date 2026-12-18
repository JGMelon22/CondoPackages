# Otimização de imagens com Magick.NET — proposta futura

> **Estado em 16/12/2026: proposta do responsável, não aprovada e não implementada.** Ordem combinada: (1) fechar a Etapa 14 (feito em 16/12/2026); (2) relatório `.xlsx` (feito em 17/12/2026); (3) módulo de chaves (Etapa 15, que também terá relatório); (4) **esta otimização, por último**. Sugestão de caminho no repositório: `docs/proposals/ImageMagick.md`. Antes de implementar: aprovação explícita e registro no `HANDOFF.md` (Decisões vigentes).

Este arquivo tem duas partes: as **notas de adaptação ao CondoPackages** (escritas em 16/12/2026) e, depois da linha horizontal, a **especificação original** do responsável, sem alterações.

## 1. O que a especificação supõe e o projeto já faz de outro modo

| Especificação | No CondoPackages |
| --- | --- |
| "API ASP.NET Core", controller, serviço e repositório | MVC com Controllers e Views, sem API separada e sem repositórios (D-001, D-034). A compressão entra no serviço de encomendas (ou num serviço próprio ao lado dele), nunca no controller. |
| Receber `IFormFile` | O controller recebe o `IFormFile` e passa o `Stream` ao serviço (D-035, 14.B.4). |
| Validar o tipo pelo conteúdo e limitar o tamanho | Já existe na 14.B.2: `SignatureImageValidator` (JPEG e PNG pelos primeiros bytes, 5 MB). Continua sendo o **portão de entrada**; a compressão vem depois dele. |
| Gravar o resultado na coluna `bytea` | `delivery_signatures.content` (`bytea`) e `content_type` (`varchar(20)`, cabe `image/webp`). O `content_type` gravado passa a ser o do **resultado**, não o do arquivo enviado. |
| Exibir por `/Images/GetImage/123` | A imagem é servida por ação autorizada (só `Admin`), com `Cache-Control` que impeça cache e `Content-Type` vindo do banco (D-035). Nunca em pasta pública. |
| Testes automatizados do processamento | São testes com a biblioteca em memória, sem banco; compatíveis com a decisão de manter a integração com banco declinada (D-028). As imagens de teste devem ser geradas no próprio teste, sem arquivos binários no repositório. |
| "Interface só se fizer sentido" | Pelo D-034, serviços ficam atrás de interface, registrados com `AddScoped`. Decidir na hora, junto com o registro no `HANDOFF.md`. |

## 2. Pontos de atenção que a especificação não cobre

1. **Orientação EXIF:** fotos de celular costumam vir "deitadas", com a orientação gravada no EXIF. Aplicar a correção de orientação **antes** de remover os metadados; senão a imagem pode ficar girada na tela.
2. **Segurança:** decodificar imagem enviada por usuário com biblioteca nativa é superfície de ataque. Mitigações a prever: manter o `SignatureImageValidator` antes; aceitar só JPEG e PNG na entrada; ler as dimensões pelo cabeçalho **antes** de decodificar; configurar os limites de recursos do Magick.NET (memória, largura, altura, tempo; confirmar os nomes na documentação); só usuários autenticados enviam.
3. **Manutenção:** o NuGet marca com avisos de segurança de severidade alta várias versões antigas do `Magick.NET-Q8-AnyCPU`, e a 14.13.1 (maio de 2026) também aparece marcada. Usar sempre uma versão atual e acompanhar as atualizações; é custo recorrente.
4. **Hospedagem (Render, Docker):** o pacote traz binários nativos. Conferir, num teste no contêiner, o suporte ao sistema da imagem base do `Dockerfile` (por exemplo Debian ou Alpine) e ao .NET 11; observar o tamanho da imagem Docker, o tempo de build, a memória e a CPU no plano escolhido (hipótese: decodificar uma foto de câmera usa dezenas de MB de memória).
5. **Imagens já gravadas na 14.B:** ficam como estão (JPEG ou PNG originais). A otimização vale só para as novas entregas, a menos que se decida reprocessar as antigas com um procedimento único (fora do escopo inicial).
6. **Formato de saída:** WebP é o sugerido; JPEG seria o mais simples e compatível. Medir com fotos reais antes de decidir. Os valores da especificação (1920 x 1080, qualidade 85) são pontos de partida: para uma foto de assinatura, valores menores podem bastar.

## 3. Fatos verificados em 16/12/2026 (NuGet) e o que falta confirmar

- A versão mais recente do `Magick.NET-Q8-AnyCPU` que apareceu nas buscas foi a **14.15.0** (12/07/2026). Conferir a atual no NuGet na hora de implementar.
- **Licença: não confirmada** nas páginas consultadas (lembrança: Apache-2.0). Conferir no NuGet e no repositório antes de adotar.
- Não confirmado: o suporte declarado ao .NET 11 e ao sistema da imagem Docker do projeto.

## 4. Alternativa já discutida

Reduzir a foto **no navegador** (`<canvas>`, lado maior de ~1280 px, JPEG de qualidade média) antes do envio, sem dependência nova. O servidor continuaria validando tipo e tamanho. Fica de reserva se o Magick.NET se mostrar pesado para o plano do Render.

## 5. Decisões a registrar antes de implementar

1. Formato de saída (WebP ou JPEG), dimensões máximas e qualidade.
2. Pacote e versão (`Magick.NET-Q8-AnyCPU`), depois de confirmar licença, Docker e .NET 11.
3. Serviço próprio com interface ou dentro do `DeliveryService`.
4. Reprocessar ou não as imagens antigas.
5. Limites de recursos do Magick.NET e a mensagem mostrada na tela de entrega quando a imagem for recusada.

---

## Especificação original (16/12/2026, sem alterações)

# Implementação de processamento e compressão de imagens com Magick.NET

## 1. Objetivo

Implementar um mecanismo de processamento e compressão de imagens na API ASP.NET Core, utilizando **Magick.NET**, antes de persistir os arquivos no PostgreSQL.

O objetivo é reduzir o espaço ocupado pelas imagens no banco de dados, mantendo uma qualidade visual adequada para exibição em telas por meio de uma aplicação ASP.NET MVC.

## 2. Tecnologia

- **Biblioteca:** Magick.NET.
- **Pacote NuGet:** `Magick.NET-Q8-AnyCPU`.
- **Formato de saída preferencial:** WebP.
- **Banco de dados:** PostgreSQL (`bytea`).
- **Backend:** ASP.NET Core.
- **Frontend:** ASP.NET MVC (Razor).

## 3. Requisitos funcionais

### 3.1. Recebimento da imagem

A API deverá continuar recebendo imagens por meio de `IFormFile`.

Antes do processamento, deverá:

- Validar se o arquivo recebido é realmente uma imagem.
- Validar os formatos de entrada permitidos.
- Aplicar um limite de tamanho para uploads.
- Validar dimensões máximas para evitar consumo excessivo de memória.
- Rejeitar arquivos inválidos ou que não atendam aos limites estabelecidos.

Não confiar exclusivamente no `Content-Type` enviado pelo cliente. A validação deverá considerar o conteúdo real do arquivo.

### 3.2. Processamento e compressão

Utilizar Magick.NET para processar as imagens antes de salvá-las.

Configuração inicial sugerida:

| Configuração | Valor |
|---|---|
| Formato de saída | WebP |
| Qualidade | 85 |
| Largura máxima | 1920 px |
| Altura máxima | 1080 px |
| Preservar proporção | Sim |
| Redimensionar imagens menores | Não |
| Remover metadados | Sim |

Regras:

1. Carregar a imagem utilizando Magick.NET.
2. Identificar suas dimensões.
3. Redimensionar somente quando ultrapassar os limites definidos.
4. Preservar a proporção original.
5. Não ampliar imagens que já sejam menores que a resolução máxima.
6. Remover metadados desnecessários.
7. Converter para WebP.
8. Aplicar qualidade 85 inicialmente.
9. Retornar a imagem processada como `byte[]`.

A qualidade deverá ser configurável, evitando valores fixos espalhados pelo código.

**Importante:** preservar transparência quando presente na imagem original. WebP suporta transparência.

## 4. Arquitetura e responsabilidades

Criar um serviço específico para processamento de imagens, evitando colocar essa responsabilidade diretamente em controllers ou repositórios.

Nome sugerido:

`ImageCompressionService`

Responsabilidade:

- Receber os bytes da imagem original.
- Processar e comprimir utilizando Magick.NET.
- Retornar os bytes da imagem processada.

A implementação deverá seguir os padrões arquiteturais já existentes no projeto.

Evitar introduzir abstrações desnecessárias. Criar uma interface somente se fizer sentido para os padrões existentes ou para facilitar testes e substituição da implementação.

## 5. Persistência no PostgreSQL

Após o processamento:

- Persistir os bytes resultantes na coluna `bytea` existente.
- Preservar os demais dados e relacionamentos associados à imagem.
- Não armazenar a imagem original e a comprimida simultaneamente, salvo se houver uma necessidade explícita no projeto.
- Garantir que a persistência continue utilizando o mecanismo já existente.

Verificar se existe alguma necessidade de armazenar também o formato MIME da imagem. Como o formato de saída será WebP, a aplicação deverá identificá-lo corretamente.

## 6. Exibição no ASP.NET MVC

A aplicação MVC deverá continuar consumindo as imagens por meio de uma URL HTTP.

A API ou aplicação MVC deverá retornar os bytes utilizando o MIME correto:

`image/webp`

Exemplo conceitual:

```csharp
return File(image.Data, "image/webp");
```

Na View Razor:

```html
<img src="/Images/GetImage/123"
     alt="Imagem"
     style="max-width: 100%; height: auto;" />
```

O navegador deverá renderizar a imagem normalmente, mantendo sua proporção.

## 7. Testes

Implementar testes automatizados para validar:

- Processamento de uma imagem JPEG.
- Processamento de uma imagem PNG.
- Preservação de transparência.
- Conversão para WebP.
- Redimensionamento de imagens acima da resolução máxima.
- Preservação das dimensões relativas (aspect ratio).
- Ausência de ampliação de imagens menores.
- Tratamento de arquivos inválidos.
- Aplicação das configurações de qualidade.

Verificar também se o resultado comprimido é efetivamente menor que o original em casos representativos, sem assumir que isso acontecerá para absolutamente todas as imagens.

## 8. Restrições e orientações

- Não modificar desnecessariamente a arquitetura existente.
- Não alterar contratos públicos da API sem necessidade.
- Não duplicar responsabilidades entre controller, serviço e repositório.
- Não introduzir bibliotecas adicionais sem justificativa.
- Manter o código simples, legível e testável.
- Seguir as convenções de nomenclatura e organização já utilizadas no projeto.
- Não realizar refatorações fora do escopo.

## 9. Resultado esperado

Ao final da implementação:

1. A API deverá receber imagens normalmente.
2. As imagens deverão ser processadas e comprimidas antes da persistência.
3. O PostgreSQL deverá armazenar somente a versão processada.
4. A aplicação ASP.NET MVC deverá exibir as imagens normalmente.
5. A qualidade visual deverá permanecer adequada para exibição em tela.
6. O processamento deverá estar isolado em um serviço reutilizável e coberto por testes.

## 10. Fluxo esperado

```text
Cliente
   |
   v
ASP.NET Core API
   |
   v
Recebimento do IFormFile
   |
   v
Validação da imagem
   |
   v
ImageCompressionService
   |
   v
Magick.NET
   |
   v
Redimensionamento + Compressão WebP
   |
   v
byte[]
   |
   v
PostgreSQL (bytea)
   |
   v
ASP.NET MVC
   |
   v
Exibição da imagem (image/webp)
```

## 11. Instruções para execução

Antes de implementar:

1. Analise a estrutura atual do projeto.
2. Identifique onde as imagens são recebidas, processadas e persistidas.
3. Identifique como a aplicação MVC recupera e exibe essas imagens.
4. Apresente brevemente o plano de implementação considerando a arquitetura existente.

Depois, implemente a solução seguindo os requisitos acima.

Ao finalizar, apresente:
- Arquivos criados e modificados.
- Decisões técnicas tomadas.
- Testes implementados e resultados.
- Eventuais limitações ou pontos que mereçam atenção.
