# Teste de nova pesquisa — Cinzas

Teste real em 24/12/2026, por volta de 16:13 (São Paulo), no mesmo cliente beta.

Foi apagada a pesquisa **Morte**, digitado **Cinzas do Reino da Ilusão** e acionado **Pesquisar Item** uma única vez, pela interface normal. A busca retornou **Cinzas do Reino da Ilusão Bruta**. Preservamos o sufixo: este teste não comprova a cotação de um item distinto que tenha o nome sem Bruta.

A pesquisa nova e os valores foram conferidos por leitura dos controles AUI na memória e por capturas da janela. Não foi usado OCR. A janela da consignação já estava aberta.

| Melhor oferta observada | Moedas | Quantidade exibida |
| --- | ---: | ---: |
| Menor venda na página | 1.000.000 | 9 |
| Maior compra na página | 950.000 | 114 |

## Jogadores vendendo

| Posição | Preço anunciado | Quantidade exibida |
| --- | ---: | ---: |
| 1 | 1.000.000 | 9 |
| 2 | 1.180.000 | 8 |
| 3 | 1.190.000 | 5 |
| 4 | 1.200.000 | sem número no ícone |
| 5 | 1.340.000 | sem número no ícone |
| 6 | 1.350.000 | 9 |
| 7 | 1.380.000 | 5 |
| 8 | 1.440.000 | 10 |
| 9 | 1.450.000 | sem número no ícone |
| 10 | 1.450.000 | sem número no ícone |
| 11 | 1.490.000 | 2 |
| 12 | 1.500.000 | 16 |
| 13 | 1.820.000 | 9 |
| 14 | 1.840.000 | sem número no ícone |
| 15 | 1.840.000 | 11 |
| 16 | 1.850.000 | 105 |
| 17 | 1.910.000 | 30 |
| 18 | 1.920.000 | 4 |
| 19 | 1.940.000 | 28 |
| 20 | 1.970.000 | 3 |

## Jogadores comprando

| Posição | Preço anunciado | Quantidade exibida |
| --- | ---: | ---: |
| 1 | 950.000 | 114 |
| 2 | 700.000 | 100 |
| 3 | 1 | 9999 |

## Evidências e limites

- Consulta nova: [registro de pesquisa](evidencias/cinzas-pesquisa-vendendo.pesquisa.json), que preserva o texto anterior, o texto digitado e os dois cliques de campo/pesquisa.
- Capturas: [venda após pesquisa](evidencias/cinzas-apos-pesquisa.png) e [compra](evidencias/cinzas-estado-comprando.png).
- Dados: [venda CSV](evidencias/cinzas-bruta-retorno-vendendo.csv), [venda JSON](evidencias/cinzas-bruta-retorno-vendendo.json), [compra CSV](evidencias/cinzas-bruta-comprando.csv), [compra JSON](evidencias/cinzas-bruta-comprando.json).
- Foram lidos 20 anúncios da página de venda e 3 da página de compra; não foram percorridas todas as páginas.
- O leitor inicialmente esperava o nome sem Bruta e recusou publicar o resultado diferente. Após conferir a tela, foi informado o nome completo ao leitor, sem reenviar a pesquisa.
- Texto ausente na quantidade permanece null; não foi assumido que representa 1.
- Houve uma troca para Comprando e uma volta para Vendendo. Estado final: pesquisa Cinzas do Reino da Ilusão, item Bruta, aba Vendendo.
- Não houve compra, venda, forja ou comandos de negociação. A oferta de compra de 1 moeda para 9.999 unidades existe na tela e foi preservada.
- O aplicativo .NET ainda não foi criado; esta etapa usou auxiliares de diagnóstico. O fluxo desejado é consultar usando o jogo aberto. Ainda falta validar como abrir a consignação quando a janela não estiver aberta.

[Handoff atualizado](HANDOFF.md)
