# Interface consolidada — 24/12/2026

Implementação WPF real, tema claro, ícones originais e tabela única de compras. Sem novos preços/receitas fictícios no aplicativo.

- Core: 22 testes passaram, incluindo estoque consolidado compartilhado e excesso limitado.
- WPF: 16 verificações passaram, inclusive binding real do spinner após digitação e clique na seta, soma das peças, estoque não duplicado, média ponderada/subtotal, filtros, seleção vazia e troca de categoria. O harness injeta FakeMarket e NÃO instancia cliente do jogo. Os preços de 100 moedas existem somente na fixture; as capturas iniciais são feitas antes da cotação simulada.
- Builds finais: Debug x64, Release x64, Debug padrão; 0 avisos/erros. Receita fonte e cópias de saída com hash idêntico, registrado no HANDOFF.
- `aplicativo-aberto.png`: aplicativo final Debug x64 real, capturado com PrintWindow sem precisar mudar o foco para o jogo. Indicador fechado e preços vazios, sem consulta acionada. Captura inspecionada visualmente.
- `interface-consolidada.png`: render offline final 1340×780, Bota selecionada, preços vazios.
- `interface-consolidada.minima.png`: render offline final 1240×740, quatro peças selecionadas, estoque manual de teste, preços vazios. Colunas e quatro primeiras linhas legíveis, rolagem para o restante.
- Outras capturas desta pasta são intermediárias; `interface-entrega.minima.png` em 1120×640 expõe corte de cabeçalhos. Resolvido aumentando o mínimo e corrigindo largura do spinner; não usar essa imagem como entrega atual.

Comandos reproduzíveis estão no HANDOFF. Escolher nome novo de PNG, pois o harness não sobrescreve captura existente. Nenhuma pesquisa real ou transação foi disparada nesta etapa; cotação completa de uma peça ao vivo continua pendente.
