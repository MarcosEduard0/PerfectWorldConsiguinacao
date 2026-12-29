# Abertura de consignação e diagnóstico da Lâmina — 27/12/2026

O usuário autorizou um teste de abertura e, em seguida, uma consulta de Lâmina nas abas Comprando e Vendendo. Depois pediu pausa para usar o processo. **Nenhuma interação foi feita após a pausa**; o restante foi implementado/testado offline.

## Confirmado no jogo

- Personagem Coitadinho, PID 20888/criação 134428133293212005, cliente normal AMD64, SHA-256 `1d94b83f312f6c32386e0006d183534d3a687bdc80734d1513c15fef639cd795`, base real `0x140000000`. Dados identificam apenas esta sessão; redescobrir antes de novo teste.
- `inspecao-inicial.json`: Win_ShopList e Win_ShopItemList ocultas. Menu Win_Main4 visível, Btn_OfflineShop habilitado. Lookup por nome/pai/tipo e geometria lida do objeto. Fonte de recurso: Codigos PW/interfaces/winmain4.xml (Btn_OfflineShop, Hint Loja de Consignação), variante winmain4b.xml.
- **`teste-abertura-unico.json`: um clique normal abriu Win_ShopList**, mantendo a identidade. Não pesquisou nem comprou/vendeu/forjou. Posição observada 1900/958 na área cliente, calculada em runtime; não gravar isso como coordenada fixa.
- Pesquisa de Comprando da Lâmina chegou a concluir. A tentativa seguinte de Vendendo parou em `Rdo_Sell indisponível`, antes de clicar nessa aba (`lamina-duas-abas.json`). O jogo estava normal: o teste tentou usar uma aba desabilitada na tela de resultados.
- Leituras passivas posteriores confirmaram query Lâmina Demoníaca, cinco anúncios em Comprando, página 0 de 1: **2.060.000; 2.030.000; 1.440.000; 1.430.000; 1**. `lamina-comprando-passivo.json` foi capturado duas vezes de forma estável. Rdo_Buy marcado; ambos radios desabilitados. Nenhuma pesquisa de Vendendo foi concluída. O usuário encerrou a disponibilidade do processo antes de novo teste.

## Causa do valor 1 e correção offline

O filtro já era genérico, aplicado a todos os materiais. Com os valores brutos da Lâmina, mediana 1.440.000 e MAD 590.000 davam score -1,646 para o preço 1, dentro do corte 3,5. Por isso era aceito.

Mudança para MAD sobre ln(preço), comparando diferenças proporcionais: score do anúncio de 1 fica aproximadamente -27,853, e ele é descartado. Menor restante da amostra: **1.430.000**. Memória/offsets e receitas não participam dessa fórmula. Comparação em `lamina-comparacao-matematica.json`; números representam aquele instante, não cotação permanente.

Não há corte monetário fixo; preço precisa ser positivo para ln. MAD mínimo 10^-9 é tolerância numérica. Mantém limitações de amostras de 1–2 e maioria artificial. Nenhuma fórmula garante preço justo nessas condições.

## Implementação e evidência

- Padrão da UI: Cotação mais baixa. Testes exercitam as **28 entradas de materiais** (10 UP 2 + 18 UP 3), não apenas Morte/Lâmina.
- Abertura automática somente ao calcular: Focus → Check → EnsureOpen se necessário → pesquisar. Já aberta não recebe clique. Timeout não repete.
- Menu observado: vtable RVA 0x14DFCD8, botão 0x1656320, nomes/tipos/pais/visibilidade/geometria conferidos. Vtables em BetaBuildProfile com validação runtime. Evidência real da abertura via Python; porte C# novo ainda não executado no jogo.
- Retorno de resultados pela ação normal Btn_Back (texto Vendedores), definida em offlineshopitemlist.xml; foi implementado para desbloquear seleção de lado na Lista de Lojas. **Ainda não validado ao vivo**, pois o usuário pediu pausa.
- Ghidra ConduitStatic foi aberto readOnly/noanalysis no hash correspondente; `ghidra-descoberta` registrou SHA mas não encontrou xrefs nas strings definidas buscadas. Não declarar handler decompilado; nomes provêm do XML e dos objetos AUI observados, efeito da abertura provém do teste real.
- **55 testes Core + 55 verificações WPF offline passaram** (`testes-core.txt`, `testes-wpf.txt`). Interface em configuração Verificacao para preservar o Debug que estava em uso; nenhum processo foi finalizado. Capturas interface-atualizada.* são fixtures.

Próximo teste somente quando o usuário disponibilizar o jogo novamente: concluir a única consulta de Vendendo que não foi enviada e validar retorno Btn_Back/troca de aba. Conferir abertura automática no C# separadamente, sem transações. Não reiniciar teste nem clicar no processo por consequência de ler este documento.
