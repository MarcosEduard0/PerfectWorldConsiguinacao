# Cotação de Forja v1.0.4

- Cotação mais baixa passa a igualar o maior comprador válido, após filtro estatístico por mediana/MAD dos logaritmos. Sem compradores válidos, usa a menor venda. Exemplo: 20 Mortes a 26.500.000 resultam em 530.000.000 moedas.
- Modalidade Total vendendo preserva preços por ordem crescente, quantidades e sinalização de estoque insuficiente. Conversão de dez fragmentos por Roda preservada.
- Estoque independente por equipamento e UP, com resumo somente de leitura e sem transferência de sobras entre peças.
- Categorias UP 2/UP 3 e ícones originais dos oito equipamentos, alternados automaticamente.
- Cotação mais baixa selecionada inicialmente. Tooltip explica modalidade, filtro e fonte do preço.
- Ao calcular, coloca o jogo selecionado em primeiro plano e abre a consignação se necessário, expandindo Função antes da Loja de Consignação.
- Retorna à Lista de Lojas antes de trocar a aba quando os controles da tela de resultados estão desabilitados. Ações incertas interrompem sem repetir cliques.

Validação: **68 testes Core e 55 verificações WPF offline passaram**, com build/publicação em EXE único autocontido win-x64. Manifesto requireAdministrator conferido; atualizador automático preservado.

Limites: o novo fluxo completo de expansão/retorno ainda precisa de validação operacional no jogo; os testes ao vivo anteriores foram pausados a pedido do usuário. O filtro estatístico tem limitações com poucas ofertas ou maioria de preços artificiais. Os preços são estimativas e não executam compras, vendas ou forja.
