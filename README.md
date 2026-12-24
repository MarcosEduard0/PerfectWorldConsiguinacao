# PerfectWorldConsiguinacao

Experimento para ler as ofertas reais da consignação e preparar um futuro calculador .NET do custo de forja. O preço de mercado vem dos anúncios dos jogadores.

Fluxo definido pelo usuário: manter o jogo aberto e abrir o programa quando quiser consultar as cotações dos itens configurados. A consulta será feita pelo cliente do jogo. O acesso atual já valida pesquisar um novo item e ler os dois lados, com a janela de consignação aberta.

**Segundo teste real:** digitada a busca Cinzas do Reino da Ilusão, cujo resultado foi **Cinzas do Reino da Ilusão Bruta**. Menor venda observada: 1.000.000 moedas para 9 unidades; maior compra: 950.000 para 114. Detalhes e distinção do nome em [RESULTADO_CINZAS.md](RESULTADO_CINZAS.md).

**Teste real de 24/12/2026 concluído:** Morte do Demônio Ancião Bruto foi lido diretamente dos controles da interface do cliente beta por ReadProcessMemory, sem OCR. Foram capturados 20 anúncios da página de venda e 6 da página de compra. Menor venda observada: 25.900.000 moedas (4 unidades); maior compra observada: 24.900.000 moedas (3 unidades). As outras páginas não foram percorridas.

- [Resultado e limites](RESULTADO_TESTE.md).
- [Handoff para continuar em outro contexto/IA](HANDOFF.md).
- [Venda — CSV](evidencias/vendendo-retorno.csv) e [JSON](evidencias/vendendo-retorno.json).
- [Compra — CSV](evidencias/comprando-pagina-atual-03.csv) e [JSON](evidencias/comprando-pagina-atual-03.json).

O teste usa auxiliares Python de diagnóstico, não um aplicativo .NET pronto. As leituras não dependem do Ghidra em execução. Não há conexão independente ao servidor: o jogo recebe as informações e os auxiliares leem a página carregada.

## Reproduzir somente a leitura

Requisitos: Windows x64, Python 3, cliente beta do hash documentado no handoff. Pillow é necessário apenas para capturas de imagem. `pefile`, Java e Ghidra foram usados na investigação estática, não no leitor de página.

Na raiz desta pasta, redescubra o PID/HWND com PowerShell:

```powershell
Get-Process -Name elementclient_64_beta | Select-Object Id, MainWindowHandle, MainWindowTitle
```

Com a pesquisa do item exato aberta e a aba escolhida manualmente, substitua o PID pelo valor atual e escolha uma saída nova:

```powershell
python ferramentas/ler_pagina.py --pid 27032 --output evidencias/nova-leitura.json
```

O comando lê a página duas vezes, exige coerência, valida hash/identidade/diálogo e publica JSON e CSV. Não envia comandos ao jogo. Saídas existentes são preservadas. `--item` permite informar o nome exato esperado nas ofertas; o padrão continua Morte do Demônio Ancião Bruto. Na pesquisa atual, use `--item "Cinzas do Reino da Ilusão Bruta"`.

`capturar_estado.py --pid <PID> --hwnd <HWND> --output <arquivo.json>` registra identidade e captura a janela se não estiver minimizada. A imagem é uma captura da área da janela na tela; se houver sobreposição, pode conter o que estiver sobre ela. Não garante renderização de uma janela encoberta.

`consultar_aba.py` tem uma ação separada e delimitada: com `--executar`, envia um único clique normal ao HWND exclusivamente em `Rdo_Buy` ou `Rdo_Sell`, valida a mudança e lê. Não negocia itens. Sem `--executar`, não troca a aba. Consulte os registros do teste antes de repetir ações; timeout não autoriza reenvio.

`pesquisar_item.py` preenche o campo normal e clica Pesquisar Item uma única vez, somente com `--executar`. `--item` é o texto pesquisado; `--expected-item` é o nome exato esperado, se diferente. Não negocia itens. Esse fluxo foi testado passando de Morte para Cinzas; a janela da consignação já estava aberta.

Ainda falta validar paginação, ID numérico do item, quantidade real quando o ícone omite o número 1, abertura da consignação a partir de outros estados e uma futura implementação .NET. Não tratar o menor valor de uma página como mínimo global nem a quantidade em branco como zero.

Para orientações de manutenção, leia [AGENTS.md](AGENTS.md) e o [catálogo central](../../AGENTS.md).
