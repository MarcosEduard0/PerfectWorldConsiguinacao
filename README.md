# PerfectWorldConsiguinacao

Protótipo .NET para ler as ofertas reais da consignação e calcular o custo de forja. O preço de mercado vem dos anúncios dos jogadores.

A interface permite navegar pelas peças na lateral e informar **Já Possuo** para cada equipamento. Bota, Luva, Calça e Peitoral têm estoques independentes, também separados entre **UP 2** e **UP 3**. Os ícones originais acompanham o UP selecionado. [Prévia clara](evidencias/interface-clara/release-1.0.4.png) e [escura](evidencias/interface-clara/release-1.0.4.escuro.png).

Os checkboxes incluem as peças no cálculo; clicar no cartão muda a peça exibida. **Resumo do Set** consolida necessário, disponível e falta das peças marcadas, sem permitir edição: edite o estoque na peça correspondente. Sobras de uma peça não cobrem outra. O rodapé mostra total e progresso de cobertura do set. Alterar seleção, estoque ou modalidade limpa a cotação anterior, sem pesquisar automaticamente. O estado fica preservado em memória durante a execução.

Escolha a modalidade abaixo do personagem:

- **Cotação mais baixa (padrão):** simula colocar uma oferta de compra competitiva, **igualando o maior preço válido em Comprando**. Primeiro filtra anúncios por mediana/MAD de `ln(preço)` (`|z modificado| ≤ 3,5`); depois escolhe quem paga mais por cada item de origem. Entre material pronto e conversões, mantém a alternativa de menor custo efetivo. Sem compras válidas, usa a menor venda. Multiplica toda a falta pelo preço fixo, ignorando quantidades anunciadas. Exemplo da imagem fornecida: Morte a 26.500.000, portanto 20 unidades = 530.000.000 moedas. A regra usa o mesmo valor do comprador; não adiciona um centavo automaticamente. Sem piso monetário; zero/negativos são inválidos para logaritmo. Itens e fragmentos são analisados separadamente, sem ponderar pelo estoque. Com apenas 1–2 anúncios ou maioria de preços artificiais, o MAD não identifica valores irreais com segurança. É uma simulação, sem garantia de estoque ou execução de uma oferta.
- **Total vendendo:** somente anúncios de Vendendo, consumindo primeiro os mais baratos e respeitando quantidades. Estoque insuficiente ou desconhecido sinaliza cotação incompleta. Preço Unitário mostra média ponderada do custo das unidades cotadas.

Ambas preservam as conversões cadastradas (10 fragmentos por Roda); tooltip explica a composição. **Calcular cotação** restaura/foca a janela do personagem selecionado e, se a consignação estiver fechada, abre **Função (ícone do baú) → Loja de Consignação**. Expande Função somente quando recolhida, confirma cada etapa e evita clicar para fechar um menu ou loja já abertos. A barra principal precisa estar acessível. Se o Windows impedir o foco, o controle não estiver acessível ou o resultado for incerto, interrompe e informa, sem repetir cliques. Quando a tela de resultados bloquear a troca de aba, volta à Lista de Lojas pelo botão Vendedores antes de escolher Comprando/Vendendo. Temas claro/escuro, receitas, seletor de personagem e atualizador foram preservados. As imagens de validação usam fixtures. [Teste real anterior de abertura e diagnóstico da Lâmina](evidencias/abertura-menu/RESULTADO.md). A expansão automática de Função foi validada offline e ainda aguarda teste operacional.

## Abrir o aplicativo .NET

Versão **1.0.4**: [release e download](https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/tag/v1.0.4), publicada pelo workflow da tag `v1.0.4`. [Notas da versão](RELEASE_NOTES.md). O executável de distribuição é único e autocontido; as cópias com atualizador detectam a release estável mais nova ao abrir.

As receitas de UP 2 e UP 3 estão preenchidas. O EXE local de uso fica em `dotnet/aplicativo/CotacaoForja.exe`; se estiver em uso, sua substituição precisa aguardar o fechamento. Debug x64 em `dotnet/CotacaoForja/bin/x64/Debug/net9.0-windows/` requer .NET Desktop Runtime 9 x64.

Na raiz do projeto, para atualizar a compilação usada acima:

```powershell
dotnet build dotnet/CotacaoForja/CotacaoForja.csproj -c Debug -p:Platform=x64
```

Para gerar o executável único de distribuição, autocontido e sem instalar o runtime:

```powershell
dotnet publish dotnet/CotacaoForja/CotacaoForja.csproj -c Release -p:Platform=x64 -o dotnet/aplicativo
```

Envie só `dotnet/aplicativo/CotacaoForja.exe` (cerca de 128 MB). Não precisa de DLLs nem de `receitas.json` ao lado. O Windows x64 continua necessário. Ao abrir, o Windows pede para executar como administrador, no mesmo padrão do Conduíte, para ler o cliente do jogo.

No Debug, o app lê `Data/receitas.json` ao lado do executável ao iniciar. No exe publicado, a receita vai embutida. Ao alterar a receita fonte em `dotnet/CotacaoForja/Data/receitas.json`, compile ou publique de novo e reabra o aplicativo. Para usar o programa, abra `dotnet/aplicativo/CotacaoForja.exe`. O Debug de desenvolvimento fica em `dotnet/CotacaoForja/bin/x64/Debug/net9.0-windows/`. As pastas `bin/Debug` sem `x64` e `bin/x64/Release/.../win-x64` são restos de compilação e podem ser apagadas. A imagem com quatro materiais zerados correspondia à cópia antiga de Debug x64; essa saída foi atualizada e conferida visualmente em 24/12/2026.

A versão atual aparece na barra de título, ao lado do estado da pesquisa. Ao abrir o executável único, o programa consulta a última release em `https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/latest`. Se houver uma tag estável mais nova, baixa `CotacaoForja.exe`, confere o SHA-256, substitui o arquivo e reabre sozinho. A pill e o modal mostram o andamento; **Fechar** cancela o download. O Debug com DLLs ao lado não se substitui. Sem rede, sem release publicada ou com limite da API, a interface permanece só com a versão atual. Cópias anteriores a esta atualização automática ainda precisam baixar o exe uma vez. Para publicar uma versão nova: atualize `<Version>` em `dotnet/CotacaoForja/CotacaoForja.csproj`, envie o commit e a tag `vX.Y.Z`; o workflow publica o exe único e cria a GitHub Release.

O aplicativo agora percorre as páginas da pesquisa, incluindo resultados mistos. Para Roda do Destino, compara a compra pronta com a conversão de **10 fragmentos por Roda**, podendo combinar fontes conforme preços e estoque. A linha da receita continua em Rodas; a composição usada aparece no tooltip da estimativa. No teste real, leu 2 páginas e 33 anúncios. Os materiais para 10 Rodas saíram por 298 milhões em fragmentos, contra 427 milhões nas prontas, nos preços daquele instante. Detalhes no [resultado da paginação](RESULTADO_PAGINACAO.md).

A tabela e os cartões usam ícones originais incorporados. Em `dotnet/CotacaoForja/Assets/Items/` há 20 PNGs de materiais (normais e variantes negociáveis) e 8 de equipamentos. O manifesto dos materiais está nessa pasta; o mapeamento dos equipamentos em `evidencias/icones/equipamentos-20261227.json`. Não é necessário abrir sELedit nem disponibilizar o atlas para executar o app.

Fluxo definido pelo usuário: manter o jogo aberto e abrir o programa quando quiser consultar as cotações dos itens configurados. A consulta será feita pelo cliente do jogo. O leitor aceita `elementclient_64` e `elementclient_64_beta` quando o SHA-256 coincide com um dos dois hashes documentados no handoff. O acesso já valida pesquisar um novo item e ler os dois lados, com a janela de consignação aberta.

**Segundo teste real:** digitada a busca Cinzas do Reino da Ilusão, cujo resultado foi **Cinzas do Reino da Ilusão Bruta**. Menor venda observada: 1.000.000 moedas para 9 unidades; maior compra: 950.000 para 114. Detalhes e distinção do nome em [RESULTADO_CINZAS.md](RESULTADO_CINZAS.md).

**Teste real de 24/12/2026 concluído:** Morte do Demônio Ancião Bruto foi lido diretamente dos controles da interface do cliente beta por ReadProcessMemory, sem OCR. Foram capturados 20 anúncios da página de venda e 6 da página de compra. Menor venda observada: 25.900.000 moedas (4 unidades); maior compra observada: 24.900.000 moedas (3 unidades). As outras páginas não foram percorridas.

- [Resultado e limites](RESULTADO_TESTE.md).
- [Handoff para continuar em outro contexto/IA](HANDOFF.md).
- [Venda — CSV](evidencias/vendendo-retorno.csv) e [JSON](evidencias/vendendo-retorno.json).
- [Compra — CSV](evidencias/comprando-pagina-atual-03.csv) e [JSON](evidencias/comprando-pagina-atual-03.json).

Os testes originais abaixo usaram auxiliares Python de diagnóstico. O protótipo .NET existente está em `dotnet/`; leitura e cálculo da Roda com paginação foram testados ao vivo, mas a cotação completa de uma peça ainda está pendente. As leituras não dependem do Ghidra em execução. O jogo recebe as informações e o leitor acessa as páginas da pesquisa.

## Reproduzir somente a leitura

Requisitos: Windows x64, Python 3, cliente `elementclient_64` ou `elementclient_64_beta` com hash documentado no handoff. Pillow é necessário apenas para capturas de imagem. `pefile`, Java e Ghidra foram usados na investigação estática, não no leitor de página.

Na raiz desta pasta, redescubra o PID/HWND com PowerShell:

```powershell
Get-Process | Where-Object { $_.ProcessName -like 'elementclient*' } | Select-Object Id, ProcessName, MainWindowHandle, MainWindowTitle
```

Com a pesquisa do item exato aberta e a aba escolhida manualmente, substitua o PID pelo valor atual e escolha uma saída nova:

```powershell
python ferramentas/ler_pagina.py --pid 27032 --output evidencias/nova-leitura.json
```

O comando lê a página duas vezes, exige coerência, valida hash/identidade/diálogo e publica JSON e CSV. Não envia comandos ao jogo. Saídas existentes são preservadas. `--item` permite informar o nome exato esperado nas ofertas; o padrão continua Morte do Demônio Ancião Bruto. Na pesquisa atual, use `--item "Cinzas do Reino da Ilusão Bruta"`.

`capturar_estado.py --pid <PID> --hwnd <HWND> --output <arquivo.json>` registra identidade e captura a janela se não estiver minimizada. A imagem é uma captura da área da janela na tela; se houver sobreposição, pode conter o que estiver sobre ela. Não garante renderização de uma janela encoberta.

`consultar_aba.py` tem uma ação separada e delimitada: com `--executar`, envia um único clique normal ao HWND exclusivamente em `Rdo_Buy` ou `Rdo_Sell`, valida a mudança e lê. Não negocia itens. Sem `--executar`, não troca a aba. Consulte os registros do teste antes de repetir ações; timeout não autoriza reenvio.

`pesquisar_item.py` preenche o campo normal e clica Pesquisar Item uma única vez, somente com `--executar`. `--item` é o texto pesquisado; `--expected-item` é o nome exato esperado, se diferente. Não negocia itens. Esse fluxo foi testado passando de Morte para Cinzas; a janela da consignação já estava aberta.

Paginação validada no .NET para a pesquisa da Roda. Os auxiliares Python antigos continuam lendo somente a página visível. Ainda falta validar ID numérico do item, quantidade real quando o ícone omite o número 1, abertura da consignação a partir de outros estados e cotação completa de uma peça. Preços variam durante a consulta; quantidade em branco continua desconhecida.

Para orientações de manutenção, leia [AGENTS.md](AGENTS.md) e o [catálogo central](../../AGENTS.md).
