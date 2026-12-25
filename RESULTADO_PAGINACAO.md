# Paginação e conversão da Roda — 24/12/2026

O leitor .NET percorreu as duas páginas da pesquisa **Roda do Destino**, na aba Vendendo, e coletou **33 anúncios**: 25 de fragmentos e 8 de Rodas prontas. Foram 20 entradas na primeira página e 13 na segunda. Nomes diferentes na página não interrompem a navegação; somente os nomes exatos cadastrados entram no cálculo.

| Alternativa para suprir 10 Rodas | Quantidade de origem | Custo de materiais observado |
| --- | ---: | ---: |
| Comprar Rodas prontas | 10 Rodas | 427.000.000 |
| Montar com fragmentos | 100 fragmentos | 298.000.000 |

O cálculo escolheu 20 fragmentos a 2.900.000 e 80 a 3.000.000, formando 10 grupos completos. A conversão de **10 fragmentos para 1 Roda** foi informada pelo usuário. Nenhuma montagem, compra ou venda foi realizada. Taxas adicionais de conversão/forja não informadas não entram nessa comparação.

Este teste isolou a Roda: os demais materiais foram marcados como já disponíveis somente no estado do diagnóstico, sem alterar o aplicativo ou o inventário do jogo. **298 milhões não é o custo completo da Bota.**

O estoque é compartilhado entre equipamentos; grupos podem usar vários anúncios e podem ser combinados com Rodas prontas. Grupos incompletos não viram frações de Roda. Quantidades sem texto no ícone continuam desconhecidas e não são presumidas como 1.

- [Consulta real final, ofertas e cálculo](evidencias/paginacao/cotacao-roda-atualizada.json).
- [Primeiro teste real](evidencias/paginacao/cotacao-roda-dotnet.json).
- [Handoff: perfil, comandos e pendências](HANDOFF.md).

Foram aprovados 20 testes offline e três compilações de interface. O app atualizado foi aberto. A janela de consignação continua sendo requisito; a cotação completa de uma peça e as taxas ainda precisam de validação.
