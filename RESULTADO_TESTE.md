# Resultado do teste real — 24/12/2026

Item: **Morte do Demônio Ancião Bruto**. Cliente: elementclient_64_beta, personagem Coitadinho. Leitura externa dos controles AUI por OpenProcess(0x1010) + ReadProcessMemory, sem OCR.

Venda capturada às 15:51:07 e compra às 15:50:34 de 24/12/2026 (São Paulo). Os JSONs guardam o instante completo em UTC.

**Cobertura:** somente a página observada em cada aba. Venda: 20 anúncios; compra: 6 anúncios. Não houve varredura completa das páginas nem conexão independente ao servidor. Os preços são os valores anunciados exibidos; não são preços de negócios efetivamente concluídos.

## Jogadores vendendo

| Posição | Preço anunciado (moedas) | Quantidade exibida |
| --- | ---: | ---: |
| 1 | 25.900.000 | 4 |
| 2 | 26.000.000 | 2 |
| 3 | 26.000.000 | sem número no ícone |
| 4 | 26.900.000 | 5 |
| 5 | 27.000.000 | 2 |
| 6 | 27.800.000 | sem número no ícone |
| 7 | 28.000.000 | sem número no ícone |
| 8 | 28.300.000 | sem número no ícone |
| 9 | 28.400.000 | sem número no ícone |
| 10 | 28.600.000 | 5 |
| 11 | 28.800.000 | sem número no ícone |
| 12 | 28.900.000 | sem número no ícone |
| 13 | 29.000.000 | 3 |
| 14 | 29.000.000 | 15 |
| 15 | 29.800.000 | sem número no ícone |
| 16 | 29.900.000 | sem número no ícone |
| 17 | 30.000.000 | 5 |
| 18 | 33.000.000 | 4 |
| 19 | 33.000.000 | sem número no ícone |
| 20 | 34.000.000 | sem número no ícone |

## Jogadores comprando

| Posição | Preço anunciado (moedas) | Quantidade exibida |
| --- | ---: | ---: |
| 1 | 24.900.000 | 3 |
| 2 | 24.800.000 | 4 |
| 3 | 24.600.000 | 10 |
| 4 | 24.000.000 | 10 |
| 5 | 23.900.000 | 10 |
| 6 | 1 | 9999 |

A oferta de compra de 1 moeda para 9.999 unidades foi preservada: ela também aparece na tela e não é um zero/erro de leitura.

## Validação e limites

- Duas leituras coerentes por captura; hash AMD64 e identidade do personagem conferidos. Nomes, preços e quantidades exibidas comparados com capturas reais da janela.
- A ordem das posições alterna esquerda/direita da tela: 1 e 2 estão na primeira linha, 3 e 4 na segunda, e assim por diante.
- Texto vazio da quantidade foi preservado como null. Ainda falta comprovar no objeto do item que esses casos representam quantidade 1.
- Confirmadas a troca para Comprando e a volta para Vendendo por cliques normais restritos às abas. Não houve compra, venda, forja, escrita de memória ou chamada remota. A janela terminou na aba Vendendo.
- A pesquisa Morte já estava aberta inicialmente. O teste não validou digitar uma busca nova nem percorrer páginas.
- Os scripts Python são diagnósticos deste item/build. Aplicativo .NET ainda não implementado.
- Não foi validado preço unitário em campos numéricos nem realizada transação; para uma futura conta de forja, conferir moeda/unidade do preço e quantidades reais.

[Handoff](HANDOFF.md) · [Venda CSV](evidencias/vendendo-retorno.csv) · [Compra CSV](evidencias/comprando-pagina-atual-03.csv)
