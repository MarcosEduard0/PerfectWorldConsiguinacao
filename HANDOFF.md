# Handoff — consignação

Atualizado em 29/12/2026. Leia também AGENTS.md e o central.

## Publicação concluída — v1.0.4 (29/12/2026)

Usuário pediu atualização, commit e publicação na release. Aplicadas skills publicar-versao e engenharia-software-pw. Remoto origin MarcosEduard0/PerfectWorldConsiguinacao, branch master; fetch confirmou HEAD e origin/master alinhados, última release/tag v1.0.3. Versão avança patch para 1.0.4, tag v1.0.4, via workflow existente release.yml.

- Escopo: melhorias acumuladas nas etapas abaixo — compra competitiva/MAD logarítmico, duas modalidades, estoque por peça/UP, resumo, ícones, padrão da seleção e abertura/retorno pelo menu. Nenhuma funcionalidade nova nesta preparação de release.
- Fonte da versão: CotacaoForja.csproj; fixture WPF atualizada para 1.0.4; README/RELEASE_NOTES.md alinhados. .vs e evidências brutas/dumps de diagnóstico ficam fora do commit. Arquivos locais anteriores preservados; adicionar somente código, recursos, ferramentas e documentação da entrega.
- Verificações da versão: **68 Core + 55 WPF passaram**, tag v1.0.4 visível na captura `evidencias/interface-clara/release-1.0.4.png` (fixture). Publicação local concluída em `dotnet/validacao-publicacao/release-1.0.4/CotacaoForja.exe`, único EXE win-x64, ProductVersion 1.0.4, requireAdministrator extraído/conferido, 134731819 bytes, SHA **`4b81d7bdb56c4163e938b74dd0e8845e9798d92cedbd247b2e7ff2cf65ce0bf7`**. Não aberto no jogo. Evidências brutas da sessão permanecem locais; a release leva fonte/recursos/notas e capturas de fixture, não dumps.
- Commit da versão **`d00c721f9e00cb647e65adb63aa9b10251e51764`** (`✨ feat: publicar v1.0.4 com cotação competitiva e abertura automática`), enviado a origin/master. Tag anotada **v1.0.4** aponta a esse commit; objeto da tag 9473ca758e918d2f0c18f13070671b11ea90bfd4. Caches .vs/dumps e evidências brutas da sessão ficaram fora; 47 arquivos de fonte/recursos/ferramentas/documentação/capturas de fixture entraram.
- **Release confirmada:** https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/tag/v1.0.4 . Workflow **52604898356** concluiu com sucesso, incluindo validação da tag, publish, conferência de arquivo único, SHA-256 e anexos. `/releases/latest` retornou v1.0.4, estável, não draft.
- Anexos: `CotacaoForja.exe` e `CotacaoForja.exe.sha256`. EXE remoto baixado e conferido contra checksum e digest da API: **`5e72fec23c646b951a2598c9a7cb853f1d606bccd0432cf9e1952ea428cc2a2d`**, 134731819 bytes, ProductVersion **1.0.4**, manifesto extraído requireAdministrator. O hash difere do publish local por ambiente, sem confundir os dois. Verificação completa em `evidencias/release-1.0.4/VALIDACAO.md`; dumps/artefatos auxiliares continuam locais.
- **Cópia local atualizada com o próprio anexo GitHub:** `dotnet/aplicativo/CotacaoForja.exe`, versão 1.0.4 e hash igual ao remoto. Backup validado em `dotnet/validacao-publicacao/release-1.0.4-github/`. Arquivo estava livre nesta etapa; nenhum processo foi encerrado. EXE não aberto (UAC); nenhuma pesquisa/transação no jogo. Instâncias já carregadas precisam reabrir para usar código novo.
- Atualizador: release estável/asset/checksum disponíveis para as cópias com autoatualização (1.0.2+). Não foi acionado teste de atualização no processo do usuário; reabrir/verificar na próxima utilização.
- Pausa dos testes no jogo preservada; nenhum processo deve ser acionado pela publicação. Fluxo completo de abertura/troca ainda tem validação operacional pendente, registrada nas notas.

Próximo passo concreto: usuário reabrir Cotação de Forja v1.0.4; validar uso/atualizador e fluxo Função recolhida/retorno de abas quando disponibilizar o jogo. Não repetir ações ou fazer compras/forja automaticamente. Esta seção supera as pendências históricas de cópia bloqueada e de publicação das etapas abaixo.

## Direcionamento atual — igualar o maior comprador válido (29/12/2026)

Usuário mostrou Morte cotada a 24.100.000 embora houvesse compras de 26.500.000 e esclareceu: queremos pagar o mesmo que quem compra mais caro, ou um centavo a mais. **Implementado igualar o maior comprador válido**, sem incremento. A regra anterior de menor comprador está superada. Não mudar enum interno LowestPrice nem a modalidade padrão; o nome visual Cotação mais baixa foi mantido, com descrição/tooltip corrigidos.

- `LowestPricePolicy.SelectReferenceOffer`: aplica MAD logarítmico existente, seleciona o MAIOR preço válido de Comprando por `(ItemName, UnitsPerMaterial)`. Depois compara fontes prontas/conversões pelo menor custo efetivo, preservando a otimização da forja. Em Vendendo permanece o mínimo, sem MAD. QuoteCalculator usa esse seletor central, quantidade anunciada continua irrelevante na simulação. Total vendendo não mudou.
- Custo agora usa o mesmo valor do maior comprador; moedas do modelo são inteiras (`long`). Não foi adicionada configuração de centavos/overbid nem ação de anunciar/comprar. Tooltip do seletor e das linhas explica maior compra/fallback/conversões. Continuam válidos limites estatísticos de poucas ofertas/maioria artificial.
- Exemplo informado reproduzido com os dez preços da imagem e receita real do Peitoral: 20 Mortes × **26.500.000 = 530.000.000**. Na amostra anterior da Lâmina, o filtro ainda rejeita 1, mas a referência competitiva agora é **2.060.000**, não o mínimo filtrado de 1.430.000. Esse mínimo continua existindo no conjunto, só não é a referência de compra.
- **68 testes Core e 55 verificações WPF passaram**, incluindo imagem da Morte, máximo após exclusão de outlier alto, mínimo de Vendendo, conversões usando maior compra de cada origem e as 28 entradas de materiais das receitas. Logs `evidencias/compra-competitiva/testes-core.txt` e `evidencias/compra-competitiva-wpf.txt`; capturas interface.* na pasta compra-competitiva são fixtures, não novas consultas ao jogo. Alterações anteriores e arquivos .vs preservados.
- Sem interação/leitura de processo nesta etapa; pausa anterior dos testes no jogo respeitada. Exemplo é a imagem fornecida pelo usuário. Não publicar release/commit/push/tag sem pedido.
- **Entrega pronta**: EXE único autocontido win-x64 em **`dotnet/validacao-publicacao/compra-competitiva-20261229/CotacaoForja.exe`**, 134731819 bytes, SHA-256 **`95aa2e6f4952664777b83c4ac1f37583fe28d2f2675e1bae0792517410673df3`**, versão de assembly 1.0.3. `publicacao.txt`/`artefato.json` na pasta de evidência. EXE não aberto nesta sessão (UAC); testes funcionais offline pelo harness.
- **Cópia para `dotnet/aplicativo/CotacaoForja.exe` BLOQUEADA por arquivo em uso**. Não encerrar processos nem apagar arquivo para forçar troca. A cópia habitual ainda tem hash 58e68d... e a regra antiga. Usuário deve fechar a versão antiga e abrir o novo EXE acima; depois, se desejar a pasta usual, copiar esse artefato validado quando o arquivo estiver livre. README e resposta indicam a entrega nova, sem afirmar que a instância aberta foi atualizada. git diff --check passou; sem release remota.

Próximo passo concreto: usuário reabrir pelo novo artefato para conferir a referência competitiva; copiar para a pasta usual quando a versão antiga estiver fechada. Não retomar automaticamente testes no jogo. Comandos reproduzíveis: Core em Release, harness em Verificacao com nome novo de PNG e helper publicar-exe-unico.ps1 da skill com pasta nova, como nas seções abaixo.

## Etapa anterior — expandir Função antes da consignação (27/12/2026)

Usuário mostrou falha quando o baú **Função** ainda estava recolhido. Causa: o código anterior começava a busca no submenu `Win_Main4/Win_Main4b` e tratava a ausência como erro; não expandia a barra principal. Corrigida a sequência. **Pausa do usuário nos testes ao vivo continua vigente**: nenhum processo do jogo foi lido/clicado nesta etapa; apenas arquivos, binário em disco, código e testes offline.

- XML `Codigos PW/interfaces/winmain.xml:86` e `winmainb.xml:77` identifica **Btn_Function**, Hint Função/Clique para expandir, nas variantes horizontal/vertical, sob Win_Main/Win_Mainb. Sem coordenadas fixas.
- `ferramentas/mapear_menu_funcao.py` lê PE/RTTI em disco, valida hash/AMD64 e mapeou CDlgSystem → vtable RVA **0x14DF6A8**, COL 0x16DDCC0; confirmou CDlgSystem4 → **0x14DFCD8**, já observada no submenu. Evidência `evidencias/menu-funcao/rtti.json`, hash normal 1d94b83f...; isso é análise estática, não teste de visibilidade/clique. Dados incorporados ao perfil com validação runtime de tabela/nome/tipo/pai/habilitação/geometria. Não foi criado/reaberto banco Ghidra nesta etapa.
- `ConsignmentOpeningFlow` (Core) agora orquestra: loja aberta → não agir; Função expandida → abrir loja; Função recolhida → expandir uma vez, aguardar confirmação, abrir loja uma vez e confirmar. Se loja abrir externamente durante a expansão, não alternar. Cancelamento/timeout/mudança de estado interrompem, sem reenvio. Só ocorre ao calcular; polling continua passivo.
- `ConsignmentReader.FindFunctionMenuExpanders` usa raiz Win_Main/Win_Mainb e Btn_Function; mesmos campos AUI já validados, vtables específicas. Navigator amplia a lista de controles permitidos apenas com Btn_Function; verifica antes de clicar que submenu/loja não foram abertos nesse intervalo, evitando recolher/fechar. O resto do cálculo e da navegação foi preservado.
- **64 testes Core e 55 verificações WPF passaram**, logs `evidencias/menu-funcao/testes-core.txt`/`testes-wpf.txt`. Nove novos casos para expansão/ordem, já expandido, loja aberta, timeout por etapa, abertura externa, recolhimento durante espera e cancelamento. WPF em configuração Verificacao para preservar o Debug em uso. Sintaxe do mapeador e git diff --check passaram.
- **Entrega local concluída**: EXE único autocontido win-x64 em `dotnet/validacao-publicacao/funcao-expandida/CotacaoForja.exe`, copiado para **`dotnet/aplicativo/CotacaoForja.exe`** com hash igual. 134731819 bytes, SHA-256 **`58e68d221ab6af0444c726750047e782ef6f379ba4c57563cf4d39f8a7a68246`**. Metadados/log: `evidencias/menu-funcao/artefato.json` e `publicacao.txt`. Versão 1.0.3 mantida, sem commit/push/tag/release remota. EXE final não aberto (UAC), nenhum processo finalizado e nenhum teste no jogo nesta etapa. Reabrir pelo exe atualizado para carregar o fluxo novo; instâncias já carregadas não são atualizadas em memória.

Reprodução offline: mesmos comandos Core/VerificarInterface das seções abaixo, usando configuração Verificacao para WPF e nome de PNG novo em `evidencias/menu-funcao/`. Publicação com helper da skill para pasta nova. Mapeador: `python ferramentas/mapear_menu_funcao.py --exe <executavel-com-hash-validado> --output evidencias/menu-funcao/nome-novo.json`; só lê arquivo em disco, sem abrir o processo.

Próximo passo: testar Função recolhida → submenu → loja no jogo apenas quando o usuário liberar nova disponibilidade. Não retomar automaticamente os testes de Lâmina/Vendendo. Esta etapa expande a abertura anterior, não invalida o teste real que começou com o submenu já aberto.

## Estado anterior — Lâmina, opção padrão e abertura pelo menu (27/12/2026)

Pedido: conferir filtro em todas as compras (Lâmina veio a 1), iniciar com Cotação mais baixa e abrir a consignação pelo menu. Usuário autorizou explicitamente um teste de abertura; depois autorizou uma consulta da Lâmina em Comprando/Vendendo. **Em seguida pediu pausa porque precisava usar o processo**. Nenhuma interação/consulta ao jogo após a pausa; não retomar teste sem nova disponibilidade. Não houve compra/venda/forja, injeção ou escrita de memória.

- Resultado completo e limites: [evidencias/abertura-menu/RESULTADO.md](evidencias/abertura-menu/RESULTADO.md). Cliente normal SHA `1d94b83f...`, Coitadinho, PID 20888/criação 134428133293212005, base real 0x140000000. Identidades são históricas; redescobrir ao retomar.
- **Abertura real confirmada com UM clique:** Btn_OfflineShop no Win_Main4 abriu Win_ShopList. Antes, ambas as lojas estavam ocultas; depois, Lista de Lojas visível. `teste-abertura-unico.json` registra antes/depois. Python de diagnóstico só age com --executar e --criacao-esperada; sem flags é passivo. Não executar de novo por consequência da retomada.
- **Causa da Lâmina comprovada:** o filtro já era genérico. Comprando tinha 2.060.000, 2.030.000, 1.440.000, 1.430.000 e 1. Mediana bruta 1.440.000/MAD 590.000 davam score -1,646 para 1, portanto o método anterior o aceitava. A leitura estável em `lamina-comprando-passivo.json` tem cinco anúncios e página 0/1.
- Ajuste para **MAD de ln(preço)**: score do 1 passa a -27,853, é rejeitado, menor restante da amostra é **1.430.000**. Regra central LowestPricePolicy aplicada a todos os materiais, fontes/fragments separadas, preços positivos, tolerância numérica no MAD 10^-9. Sem piso monetário. Continua sem garantir identificação com 1–2 ofertas/maioria artificial. A fórmula bruta e o mínimo de uma moeda descritos nas seções anteriores estão superados.
- **Cotação mais baixa agora é o padrão** na UI. Estoque por peça/UP, temas, receitas, conversões, Total vendendo e atualização preservados.
- **Automação de abertura implementada no C#:** QuoteCoordinator chama EnsureConsignmentOpenAsync somente ao calcular, após foco e status de cliente compatível/fechado. Navigator valida menu Win_Main4/Win_Main4b, vtable 0x14DFCD8, Btn_OfflineShop 0x1656320, nome/pai/visibilidade/habilitação/geometria; um clique e confirmação, sem repetição em timeout. Se já aberto, não alterna. Port C# não executado ao vivo após a pausa; prova real é do auxiliar Python no mesmo mecanismo/cliente normal. Vertical/beta ainda sem teste operacional próprio.
- Consulta real de Comprando da Lâmina concluiu. **Vendendo não chegou a pesquisar:** teste tentou trocar Rdo_Sell no resultado, onde os dois radios estavam desabilitados. Não era falha do jogo nem falta de Enter. Confirmado passivamente: Rdo_Buy=1, Rdo_Sell=0, enabled=0 em ambos; Btn_Search habilitado, query/5 ofertas coerentes. `lamina-duas-abas.json` preserva a falha. Implementado retorno normal por **Btn_Back (Vendedores)** à Lista de Lojas antes de trocar a aba quando necessário; retorno/consulta de venda aguardam teste real, interrompido pela pausa. Não afirmar que a venda foi validada.
- Ghidra ConduitStatic aberto readOnly/noanalysis com SHA correspondente; script de descoberta não encontrou strings/xrefs definidos, só registrou identidade. Não declarar handler decompilado. Recursos XML `winmain4.xml`, `winmain4b.xml`, `offlineshopitemlist.xml` e objetos AUI reais fundamentam nomes/controles. Sem alterações no banco.

### Validação/entrega final

- **55 testes Core e 55 verificações WPF passaram**. Regressão da distribuição real da Lâmina e teste de TODAS as **28 entradas** de materiais (10 UP 2 + 18 UP 3), sem ofertas de 1 aceitas nessa amostra. Testes de abrir uma vez, já aberto sem clicar, timeout sem reenvio/pesquisa. Logs `evidencias/abertura-menu/testes-core.txt`, `testes-wpf.txt`; captures interface-atualizada.* usam fixtures e a inicial mostra a modalidade padrão correta.
- Harness compilado em **Verificacao** para evitar substituir DLLs do Debug que estava em uso; não matar processos. Leitor de diagnóstico compilado em Diagnostico, 0 avisos/erros; nenhuma execução no alvo após a pausa. Ferramenta ganhou --comparar --executar para duas abas com preservação de compra parcial em falha; não rodar sem autorização atual.
- EXE único autocontido final: `dotnet/validacao-publicacao/mad-log-abertura/CotacaoForja.exe`, copiado para **`dotnet/aplicativo/CotacaoForja.exe`**, hashes iguais. 134724651 bytes, SHA **`75f9d0d16a90ffaca281065c1f99a1cbf87a2cdede113c706a8d45c044a7d659`**. Evidências `publicacao.txt`/`artefato.json` na pasta abertura-menu. EXE publicado não foi aberto; exige UAC. Versão 1.0.3 mantida; sem release/commit/push/tag.
- App que estava em uso era `dotnet/CotacaoForja/bin/x64/Debug/net9.0-windows/CotacaoForja.exe` (PID histórico 10176), não o exe único. **Reabrir pelo EXE local atualizado** para testar estas mudanças; o Debug em uso não foi substituído nem encerrado. Novo EXE não atualiza instâncias já carregadas.
- git diff --check passou. Alterações prévias/.vs/capturas preservadas. Não alterar outros projetos nem SDK nesta tarefa.

Próximo passo concreto, apenas quando usuário disponibilizar novamente o jogo: validar o retorno Btn_Back e concluir uma pesquisa de Vendendo da Lâmina, que não chegou a ser enviada; depois validar a abertura pelo C# se fechada. Reavaliar estado/identidade/foco antes de agir, sem repetir ações incertas ou transações.

Comandos offline na raiz do projeto:

```powershell
dotnet run --project dotnet/CotacaoForja.Tests/CotacaoForja.Tests.csproj -c Release -p:Platform=x64
dotnet run --project ferramentas/VerificarInterface/VerificarInterface.csproj -c Verificacao -p:Platform=x64 -- dotnet/CotacaoForja/Data/receitas.json evidencias/abertura-menu/nome-novo.png
dotnet build ferramentas/DiagnosticoLeitura/DiagnosticoLeitura.csproj -c Diagnostico -p:Platform=x64
```

## Histórico — mediana/MAD brutos substituem piso de preço (27/12/2026, superado pelo logaritmo)

Usuário rejeitou o piso de mil e forneceu a fórmula do z-score modificado com MAD. Removido totalmente o corte de 1.000 do código. Mantida a skill engenharia-software-pw e o escopo de mudança de regra pura/UI, sem tocar integração do jogo.

- `LowestPricePolicy.FilterOffers` filtra Comprando por grupo `(ItemName, UnitsPerMaterial)`; não mistura Roda pronta com fragmentos. Cada anúncio é uma observação, sem ponderar quantidade e sem deduplicar lotes legítimos.
- Fórmula: mediana dos preços, MAD = mediana dos desvios absolutos; score = `0,6745 × (preço − mediana) / max(MAD, 1)`. Descartar se `abs(score) > 3,5`; exatamente 3,5 é aceito. Usa decimal para mediana par, desvios e score. O mínimo de uma moeda é resolução do denominador, não um preço mínimo. Conjunto vazio não calcula mediana; preços idênticos permanecem.
- Aplica o mesmo método no coordenador e no calculador. Depois do filtro, usa o menor preço efetivo, com conversões explícitas preservadas. Vendendo não recebe filtro estatístico. Alternativa Vendendo quando não houver compras válidas; falta de preço nos dois lados continua Incomplete. O filtro sempre preserva os valores centrais de um grupo não vazio, portanto não afirmar que todo grupo de preços simbólicos será descartado.
- Limitação explícita no tooltip: com um ou dois anúncios, ou maioria artificial, o método não distingue preço irreal com segurança. Por exemplo `[1]` e `[1,1000000]` permanecem; não foi acrescentado um piso arbitrário ou uma regra extra de amostra mínima. Em `[1,100,110,120,10000]`, aceita 100/110/120 e escolhe 100.
- Testes antigos do piso foram substituídos por casos da nova especificação, sem abandonar regressões de estoque/UP/temas/atualizador. **50 testes Core e 54 verificações WPF passaram**, incluindo MAD zero, mediana par, score 3,5 exato, extremos baixos/altos, amostra de 1–2, agrupamento por fonte, alternativa e ausência de preços. Logs `evidencias/interface-clara/filtro-mad-core.txt` e `filtro-mad-wpf.txt`; PNGs `filtro-mad.*` são fixtures offline. Tooltip do seletor e das linhas e README/AGENTS atualizados.
- Publicação local concluída em `dotnet/validacao-publicacao/filtro-mad/CotacaoForja.exe` (único EXE autocontido win-x64). Copiado para **`dotnet/aplicativo/CotacaoForja.exe`**, hashes iguais: **`ed376f8c4ffde719e7732646b3342df38bec3fe687ecb32d6208fd565f65b6e7`**, 134717995 bytes. Logs/metadados: `filtro-mad-publicacao.txt`, `filtro-mad-artefato.json`. Versão de assembly 1.0.3, sem release remota. Debug x64 atualizado pelo harness. EXE único não aberto (UAC); teste funcional foi offline pelo harness. Integração/foco não foram alterados nem testados ao vivo. Nenhuma pesquisa ou transação no jogo. Verificação git diff --check passou; não restam referências ao piso antigo no código ativo.

Próximo passo concreto: abrir o EXE local atualizado, escolher Cotação mais baixa e conferir uma consulta delimitada comparando os preços aceitos com o grupo de anúncios do mesmo item. Não afirmar que um preço isolado de 1 será removido pela fórmula. Para reproduzir, usar comandos das seções abaixo com nome novo de PNG e nova saída de publish. A seção abaixo é histórica e sua regra de mil está superada.

## Histórico — filtro fixo de compras simbólicas (27/12/2026, substituído por MAD)

Usuário pediu evitar cotação com preços sem sentido como 1 moeda e sugeriu mediana ou excluir abaixo de mil. Adotado o piso determinístico **1.000 moedas por unidade anunciada, inclusive**, somente em Comprando na modalidade Cotação mais baixa. Mantém a regra de menor preço válido. Sem usar mediana, sem mudar Total vendendo nem descartar vendas baratas. Não comprova que um anúncio acima do piso represente preço justo de mercado.

- Regra central em `Core/Services/LowestPricePolicy.cs`, `MinimumBuyPriceCoins = 1_000`. Aplicada no coordenador (decidir alternativa Vendendo) e no calculador puro (escolher menor oferta). Se todas as compras estiverem abaixo do piso, consulta Vendendo; se também não houver vendas, resultado Incomplete. Quantidade anunciada continua ignorada na simulação.
- Piso incide no anúncio original: fragmento de 100 moedas não vira compra válida ao multiplicar por dez. Conversões continuam sendo consideradas depois do filtro. Tooltip do seletor e da linha informa o piso, reutilizando a constante.
- Fixtures de compra ajustadas para preços válidos (3.000/9.000 nos testes de precedência, 2.000 mais oferta simbólica de 1 na UI). Novos casos: 1/999 rejeitados, 1.000 aceito; alternativa quando só há compras simbólicas; sem venda fica incompleto; filtro antes da conversão. Testes de vendas baratas e das funcionalidades anteriores continuam passando.
- **46 testes Core e 54 verificações WPF passaram**, logs `evidencias/interface-clara/filtro-comprando-1000-core.txt` e `filtro-comprando-1000-wpf.txt`. PNGs prefixo `filtro-comprando-1000` são renders de fixtures, não cotações reais. Não houve pesquisa/transação no jogo.
- Entrega local concluída: publish autocontido win-x64 com um único arquivo em `dotnet/validacao-publicacao/filtro-comprando-1000/CotacaoForja.exe`; copiado para **`dotnet/aplicativo/CotacaoForja.exe`**, hashes iguais. 134717995 bytes, SHA-256 **`25027a699c484d1ee3247b0fe6b9b2d5f3370d2b507ce45d1cf1e49e2f92311f`**. Logs/metadados: `filtro-comprando-1000-publicacao.txt` e `filtro-comprando-1000-artefato.json`. O hash anterior das melhorias abaixo está superado por este. Debug x64 foi atualizado ao executar o harness. EXE único não aberto (UAC), validação executada offline pelo harness. Release remota e versão do assembly 1.0.3 permanecem como antes; sem commit/push/tag.

Próximo passo concreto: abrir o EXE local atualizado e conferir Cotação mais baixa num material com anúncios simbólicos em Comprando. Teste real segue pendente; as seções anteriores preservam histórico das demais melhorias. Para reproduzir offline, usar os comandos da etapa abaixo com nome novo de PNG e saída nova de publish; não sobrescrever evidências existentes.

## Etapa atual — estoque por equipamento/UP e duas modalidades (27/12/2026)

Pedido autorizado: focar o jogo vinculado ao calcular; corrigir inventário independente por equipamento e categoria; Resumo do Set consolidado; ícones pelos oito IDs fornecidos; Milenar → UP 2, Sagrado → UP 3; modalidades Cotação mais baixa e Total vendendo no seletor lateral; preservar temas/consulta/paginação/conversões/atualizador. Sem compras, vendas, forja, SDK nova ou publicação remota. Skills aplicadas: engenharia-software-pw e automacao-windows-ghidra (navegação normal, sem offsets novos).

### Análise e reaproveitamento

- A base já tinha CategoryState.SetOwned/GetOwned por equipamento, mas MainViewModel gravava SharedOwned e redistribuía via SharedInventory. Causa da quantidade aparecer indevidamente ao navegar. A UI agora usa o estado por peça/categoria existente; o calculador original já aceitava esse estado. SharedOwned/SharedInventory são helpers legados sem uso na UI atual, mantidos para não ampliar a refatoração.
- Leitor já reconhecia Comprando/Vendendo e validava seus textos Comprar/Vender. Navegador e coletor de páginas eram restritos a Vendendo; foram generalizados para as duas abas, preservando APIs anteriores para ferramentas. Perfis/SHA-256/RVAs não mudaram.
- Catálogo **atual** tem ambas as receitas confirmadas (UP 2 com 10 materiais, UP 3 com 18). Trechos antigos do handoff/AGENTS sobre Sagrado pendente são históricos; não zerar nem reconstruir essas receitas. IDs internos milenar/sagrado preservados; só rótulos mudam.
- Consultado utilitário `../Obter Icones Pw/Icones Itens/extrair_icone.py`, seu AGENTS/HANDOFF e README. Seu leitor v604 e mapeamento foram reaproveitados somente para preparar recursos. App não depende de outro checkout em execução. Originais e projeto do utilitário preservados.

### Implementado

- `EquipmentInventory.Summarize`: necessário soma receitas das peças marcadas, disponível soma seus estoques, falta soma Max(0, necessário − próprio estoque) por peça. Excesso numa peça NÃO cobre falta de outra. Progresso usa cobertura efetiva por peça. Resumo somente de leitura, estoque editado na peça. Seleção/categoria/aba ativa permanecem independentes em memória, sem persistência entre execuções.
- `MainViewModel` cria snapshot do inventário por peça para a cotação. Mudar inventário/seleção invalida cotação; mudar modalidade invalida cotações de ambas as categorias. Não consulta ao navegar/editar. Padrão inicial **Total vendendo** preserva cálculo anterior.
- `QuoteMode.LowestPrice`: consulta todas as páginas de Comprando, escolhe o MENOR preço efetivo (não maior). Sem ofertas válidas, pesquisa Vendendo. Quantidades dos anúncios não limitam simulação e podem ser desconhecidas. Conversão explícita entra no preço efetivo (preço do fragmento ×10 por Roda). Ausência de preço em ambos os lados gera Incomplete.
- `QuoteMode.TotalSelling`: somente Vendendo, pool de anúncios ordenado pelo custo, estoque consumido uma única vez entre peças, conversões por grupos inteiros, quantidade desconhecida não presumida. Falta de estoque gera Incomplete, mantendo avisos/asterisco. Ambas modalidades alimentam estimativas individuais, tabela da peça e Resumo do Set.
- `IMarketClient.FocusSelectedClientAsync` é chamado antes de consultar. PwMarketClient verifica seleção PID+criação, perfil e identidade; restaura janela minimizada e tenta SetForegroundWindow uma vez, aguardando confirmação por até 500 ms. Falha interrompe sem pesquisa. Navegação da UI exige manter foco e interrompe se perdido; não retoma foco automaticamente. Helpers legados de diagnóstico preservam comportamento anterior, sem exigir foco por padrão. Nenhuma velocidade foi medida no cliente real nesta etapa.
- `MainWindow.xaml`: seletor de modalidade + ⓘ abaixo do personagem e acima de Equipamentos, estilos existentes nos dois temas. Ícones reais por categoria em ImageSource. Resumo mostra valores de estoque como texto, sem spinner editável. Janela 1340×820, mínimo 1240×800 para acomodar controles; cartões levemente compactados.
- `ferramentas/extrair_icones_equipamentos.py`: extraiu 8 PNGs RGBA 32×32, conferiu igualdade de pixels, gerou `evidencias/icones/equipamentos-20261227.json` com hash e mapeamento. `Themes/MaterialIcons.xaml` incorpora chaves; catálogo mapeia EquipmentItemIds. Peitoral 59933/59934, Calça 59944/59945, Bota 59953/59954, Luva 59962/59963. Não executar novamente na mesma saída: recusa sobrescrita.

### Validação e entrega concluídas

- **42/42 testes Core** e **54/54 verificações WPF offline** passaram. Logs preservados: `evidencias/interface-clara/melhorias-20261227-core.txt` e `melhorias-20261227-wpf.txt`. Casos novos: estoque por peça/UP, excesso não transferido, resumo sem duplicações, menor compra (não maior), alternativa Vendendo, preço fixo sem limite de quantidade, conversões, ausência de ofertas, estoque insuficiente, foco antes de consultar, falha de foco/cancelamento e rejeição de aba incorreta. Regressões de receitas, seleção, temas, atualização e paginação permanecem passando.
- Capturas finais `evidencias/interface-clara/melhorias-20261227-final.png`, `.up3.png`, `.resumo.png`, `.escuro.png` e `.atualizacao.png`. Claro/escuro/UP 3 inspecionados, controles e ícones legíveis. FakeMarket/FakeUpdates: nick e preços 50/100 são fixtures, não cotação real. Capturas sem sufixo final são intermediárias preservadas.
- Conferida sintaxe do extrator e os 8 hashes de pixels PNG contra o manifesto. Comparação JSON com HEAD confirmou que somente os rótulos das categorias e `equipmentItemIds` mudaram; materiais/receitas/quantidades preservados.
- Depois dos testes, validação de foco foi movida para Task.Run para não bloquear a UI durante leitura/hash do cliente. Build final Debug x64 dos quatro projetos: **0 avisos, 0 erros**, log `melhorias-20261227-build-final.txt`. Nenhum teste simulado confirma o foco Win32 no jogo real.
- Publicação final em pasta nova: `dotnet/validacao-publicacao/melhorias-20261227-final/CotacaoForja.exe`, único arquivo, autocontido win-x64; log `melhorias-20261227-publicacao-final.txt`. Copiado para **`dotnet/aplicativo/CotacaoForja.exe`**, hashes iguais. 134713899 bytes, SHA-256 **`7bc6046d84c21d524bee5ae267233369225cfc20fee3f1154680472983747ba5`**. Manifesto extraído confirma requireAdministrator; metadados em `melhorias-20261227-final-artefato.json`. Artefato anterior sem sufixo final tem outro hash e permanece só como evidência intermediária.
- Versão de assembly permanece **1.0.3**, sem commit/push/tag/release nesta etapa. A release GitHub v1.0.3 não contém estas melhorias; somente código e EXE locais foram atualizados. Não prometer atualização remota automática desta entrega.
- EXE final **não foi aberto** nesta sessão não elevada (requireAdministrator/UAC). A UI foi executada/renderizada pelo harness sem UAC e sem cliente real. Nenhuma pesquisa real, compra, venda, forja, escrita de memória ou chamada remota nesta etapa. Foco, sua velocidade e navegação nova em Comprando ainda não testados operacionalmente.
- `.vs` já tinha alterações/arquivo excluído e capturas não rastreadas de sessões anteriores ao início; preservados, sem revertê-los nem incluí-los em commit.

Comandos na raiz do projeto:

```powershell
dotnet run --project dotnet/CotacaoForja.Tests/CotacaoForja.Tests.csproj -c Release -p:Platform=x64
dotnet run --project ferramentas/VerificarInterface/VerificarInterface.csproj -p:Platform=x64 -- dotnet/CotacaoForja/Data/receitas.json evidencias/interface-clara/nome-novo.png
dotnet build dotnet/CotacaoForja.sln -c Debug -p:Platform=x64
$skillRoot = Join-Path $env:USERPROFILE '.codex/skills/engenharia-software-pw'
& (Join-Path $skillRoot 'scripts/publicar-exe-unico.ps1') -Project dotnet/CotacaoForja/CotacaoForja.csproj -OutputDirectory dotnet/validacao-publicacao/pasta-nova
```

Próximo passo concreto: abrir o EXE local atualizado, aceitar o UAC, selecionar o nick/PID, manter consignação aberta e conferir uma consulta delimitada nas duas modalidades. Validar foco inicial/perda de foco e alternativa quando Comprando estiver vazio. Não comprar/vender/forjar. Publicar release nova apenas se solicitado.

## Estado atual — publicação v1.0.3 com os dois clientes (25/12/2026)

Pedido: confirmar se o app olha o beta e o normal, commit, push e publicar a nova versão para baixar/atualizar.

O leitor aceita **os dois** hashes já conferidos. Outro SHA-256 continua bloqueado. A lista enumera `elementclient*`; o nick só aparece quando o hash é um destes:

- `elementclient_64_beta.exe`: `64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558`
- `elementclient_64.exe`: `1d94b83f312f6c32386e0006d183534d3a687bdc80734d1513c15fef639cd795`

As RVAs são as mesmas nas duas amostras. Isso não autoriza outro executável.

### Publicação pedida

- Versão: `<Version>` `1.0.3`, tag `v1.0.3`.
- Entra nesta release: leitura do cliente normal `elementclient_64` além do beta.
- Cópias `v1.0.2` com atualizador devem baixar e se substituir sozinhas depois que a release estiver no ar. Cópias `v1.0.0`/`v1.0.1` ainda precisam baixar o exe uma vez.
- Sem commit de dumps de memória. Sem pesquisa, compra, venda ou forja nesta publicação.

### Validação antes da tag

- **Core:** 28/28 testes passaram.
- **Interface WPF offline:** 38/38. Captura inspecionada: `evidencias/interface-clara/release-1.0.3.png` (tag `v1.0.3`; fixture offline).
- **Debug x64:** compilou. `ProductVersion` `1.0.3`.
- **Publish local:** `dotnet/aplicativo/CotacaoForja.exe` único, 134683691 bytes, SHA-256 `a48108cff6c039144ade887b8653d8f930ae31636cda708801fa4e8bde7f4f5f`, `ProductVersion` `1.0.3`. Manifesto extraído: `requireAdministrator`.
- **Leitor ao vivo:** `elementclient_64` PID `61292` ainda aberto; nick `Coitadinho`, `supported=True`, `player=10880`. A janela de consignação estava fechada neste instante (`shop=False`). Sem pesquisa, compra, venda ou forja.
- Cotação de anúncios no cliente normal continua pendente.

- Commit: `044a2cf`. Tag anotada `v1.0.3` nesse commit.
- Release: `https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/tag/v1.0.3`. Workflow `51883286154` concluiu com sucesso. `/releases/latest` responde `tag_name=v1.0.3`.
- Anexos: `CotacaoForja.exe` (134683691 bytes, SHA-256 `05069eb18cabd9adb03f455a283d6e314ba9114ba7ebf4b17f192fc5e25b16be`) e `CotacaoForja.exe.sha256`. O exe baixado tem `ProductVersion` `1.0.3`, hash conferido, manifesto `requireAdministrator` e os dois hashes de cliente no binário.

### Próximo passo

Abrir a cópia `v1.0.2` (ou baixar o exe da `v1.0.3`), aceitar o UAC e conferir o nick com `elementclient_64` ou `elementclient_64_beta`. Cotação de anúncios no cliente normal ainda não foi feita; a janela de resultados precisa estar aberta. Não acionar compras/forja.

## Estado anterior — cliente `elementclient_64` aberto (25/12/2026)

Pedido: o projeto olhava `elementclient_64_beta`. Localizar onde isso estava fixado e passar a ler o `elementclient_64` que está aberto. Sem compras, vendas, forja, cliques ou alteração do executável.

### Onde o beta estava fixado

- `dotnet/CotacaoForja.GameClient/BetaBuildProfile.cs`: `ProcessName = "elementclient_64_beta"` e hash `64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558`.
- `ProcessMemoryReader` recusava qualquer outro SHA-256 com “Build diferente do perfil beta validado”.
- `ferramentas/cliente_leitura.py` usava o mesmo hash único.
- O seletor já enumerava `elementclient*`, por isso o processo normal aparecia, mas só como `PID`.
- Disco deste PC ainda tem os dois executáveis em `C:\Users\Marcos Eduardo\Documents\The Classic PW 1.8.7\x64\`. O processo aberto agora é o normal, não o beta.

### Identidade ao vivo

- Processo: PID `61292`, `elementclient_64.exe`, título `The Classic PW 1.8.7`, início `25/12/2026 23:12:22`.
- SHA-256: `1d94b83f312f6c32386e0006d183534d3a687bdc80734d1513c15fef639cd795`. Coincide com o banco Ghidra `ConduitStatic` do Conduíte.
- AMD64, base real `0x140000000`, tamanho de imagem `31502336`. Sessão de leitura **não elevada**; `OpenProcess(0x1010)` funcionou neste instante.
- Beta em disco permanece `64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558`. As nove seções dos dois arquivos têm os mesmos hashes/RVAs; o hash completo difere pelo overlay final. Isso não substitui a leitura ao vivo.

### Leitura confirmada neste hash

Cadeia igual à já usada: `B+0x1BECD78 → +0x38 → +0x78`, vtable `B+0x156E440`, ID `host+0x948`, nick `host+0xD48`. Ao vivo: personagem `Coitadinho`, ID `10880`, host `0xCB1C2BE0`.

Diálogos: `Win_ShopList` visível, vtable RVA `0x14A3690`; `Win_ShopItemList` presente e oculto, vtable RVA `0x14A2E18`. Controles `Edt_Search`, `Btn_Search`, `Rdo_Sell`/`Rdo_Buy`, `Btn_PageUp`/`Btn_PageDown` lidos com pai/nome conferidos. Paginação: `host+0x32C8`, índice `+0x3D4`, total `+0x3E0`. Com a lista de lojas aberta e sem pesquisa de item, índice/total estavam `0/0`.

Ghidra somente leitura em `ConduitStatic` (`elementclient_64.exe`, hash `1d94b83f...`): `FUN_140d67120` lê `DAT_141becd78`; `FUN_140c038f0` grava índice em `+0x3D4` depois de `FUN_140c023d0` comparar com `+0x3E0`. Os alvos `1405f*` não estão definidos como funções nesse banco; o PseudoDisassembler leu os mesmos RVAs, inclusive `host+0x32C8` e `manager+0x3D4` em `1405f9a30`. Evidências: `evidencias/ghidra-cliente-normal-20261225/`, `evidencias/cliente-normal-20261225/leitura-ao-vivo.json`.

### Código

- O leitor aceita os dois hashes conferidos. Outro SHA-256 continua bloqueado.
- Python `cliente_leitura.py` usa a mesma lista.
- Debug x64 recompilado. Versão continua `1.0.2`. Sem commit e sem publicação nesta etapa. A release `v1.0.2` ainda recusa o hash normal.

### Validação desta etapa

- **Core:** 28/28. **Interface WPF offline:** 38/38. Captura: `evidencias/interface-clara/cliente-normal-hash.png` (fixture; não é cotação real).
- **Leitor .NET ao vivo:** `listed=1`, `nick=Coitadinho`, `supported=True`, `shop=True`, `player=10880`. Sem pesquisa, compra, venda ou forja.
- Cotação de anúncios no `Win_ShopItemList` deste cliente ainda não foi feita: a janela de resultados estava fechada.

### Próximo passo

Abrir o Debug x64, selecionar `Coitadinho` e, com a consignação em pesquisa de itens, cotar uma peça. Publicar versão nova só quando o usuário pedir. A cópia publicada `v1.0.2` ainda não lê este hash.

## Estado anterior — publicação v1.0.2 (25/12/2026)

Pedido: commit e publicar a nova versão para testar no notebook.

- Versão: `<Version>` `1.0.2`, tag `v1.0.2`.
- Entra nesta release: atualização automática do exe único; `requireAdministrator`; seletor `elementclient*` com nick ou PID.
- Cópias `v1.0.0`/`v1.0.1` ainda precisam baixar este exe uma vez. O pedido de UAC deve ser aceito.
- Notebook ainda não retestado nesta publicação.
- Commit: `5407ec1`. Tag anotada `v1.0.2` nesse commit.
- Release: `https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/tag/v1.0.2`. Workflow `51879206427` concluiu com sucesso. `/releases/latest` responde `tag_name=v1.0.2`.
- Anexos: `CotacaoForja.exe` (134683691 bytes, SHA-256 `51cf0bc71001999a54405cda7b7d849683b8ad6940ba48ed195790e46aafdf7b`) e `CotacaoForja.exe.sha256`. O exe baixado tem `ProductVersion` `1.0.2`, hash conferido e manifesto `requireAdministrator`.

### Validação antes da tag

- **Core:** 28/28 testes passaram.
- **Interface WPF offline:** 38/38. Captura inspecionada: `evidencias/interface-clara/release-1.0.2.png` (tag `v1.0.2`; fixture offline).
- **Debug x64:** compilou. `ProductVersion` `1.0.2`.
- **Publish local:** `dotnet/aplicativo/CotacaoForja.exe` único, 134683691 bytes, `ProductVersion` `1.0.2`. Manifesto extraído: `requireAdministrator`.

### Próximo passo

No notebook, baixar o `CotacaoForja.exe` da release `v1.0.2`, aceitar o UAC, abrir o jogo e conferir nick ou PID. A cópia `v1.0.1` ainda não se atualiza sozinha. Cotação completa ao vivo segue pendente; não acionar compras/forja.

## Estado anterior — nick versus PID no seletor (25/12/2026)

Pergunta: o Conduíte, como administrador, reconhece o nick e a consignação só mostra o PID.

### Observado agora neste PC

- Cliente aberto: `elementclient_64_beta.exe`, PID 33984, SHA-256 `64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558`, **não elevado**.
- A sessão de diagnóstico também não estava elevada. `OpenProcess(0x1010)` nesse PID funcionou.
- O `PwMarketClient` atual listou `nick=Coitadinho`, `display=Coitadinho`, `supported=True`, `player=10880`.
- O exe publicado da GitHub `v1.0.1` (`asInvoker`) também mostrou `Coitadinho` no ComboBox. Sem pesquisa, compra, venda ou forja.

### Causa

A cadeia do nick é a mesma do Conduíte: `B+0x1BECD78 → +0x38 → +0x78`, vtable `B+0x156E440`, ID `host+0x948`, nome `host+0xD48`. Quando a leitura falha, `PwMarketClient.ReadClientOption` engole a exceção e devolve nick nulo; a UI mostra `PID <número>`.

O exe da release `v1.0.1` abre como usuário comum (`asInvoker`). O Conduíte pede `requireAdministrator`. Se o jogo estiver elevado, o Windows bloqueia a leitura a partir de um processo comum: `OpenProcess` falha e o seletor cai no PID. O Conduíte elevado consegue ler o mesmo nick.

Neste instante o jogo não estava elevado, então a consignação leu o nick mesmo sem admin. Isso não contradiz a falha quando o cliente está em nível alto.

A cópia local `dotnet/aplicativo/CotacaoForja.exe` já pede administrador, mas a release publicada ainda é `asInvoker`. Notebook não retestado nesta pergunta.

### Próximo passo

Publicar a versão com `requireAdministrator` quando o usuário pedir. Abrir essa cópia, aceitar o UAC e conferir o nick com o mesmo cliente que o Conduíte já reconhece.

## Estado anterior — abrir como administrador (25/12/2026)

Pedido: o programa deve solicitar, por padrão, que seja aberto como administrador.

- `dotnet/CotacaoForja/app.manifest` pede `requireAdministrator`, no mesmo padrão de `../Perfect World Conduite/dotnet/src/app.manifest` e do Astrolábio. O `.csproj` aponta `ApplicationManifest` para esse arquivo.
- Debug x64 e o exe único publicado passam a disparar o UAC ao abrir. Sem aceitar a elevação, o programa não inicia.
- Motivo prático: a leitura do cliente usa `OpenProcess`/`ReadProcessMemory`; o jogo costuma exigir o mesmo nível de integridade.
- O harness `ferramentas/VerificarInterface` continua sem esse manifesto, para as verificações offline.
- A atualização automática reabre o exe pelo script PowerShell; o novo arquivo também pede administrador.
- Versão no `.csproj` continua `1.0.1`. Esta etapa não publicou tag nova e não fez commit.

### Validação desta etapa

- Manifesto extraído com `mt.exe` do Debug x64 e de `dotnet/aplicativo/CotacaoForja.exe`: ambos `requestedExecutionLevel level="requireAdministrator"`. O exe do Conduíte publicado tem o mesmo nível.
- **Debug x64** e **publish** do exe único concluíram. Publish gerou só `CotacaoForja.exe` (134683691 bytes).
- **Core:** 28/28. **Interface WPF offline:** 38/38. Captura inspecionada: `evidencias/interface-clara/administrador.png` (layout igual; harness sem UAC).
- O executável não foi aberto nesta sessão: `requireAdministrator` dispara UAC, e a confirmação não foi solicitada daqui. Sem pesquisa, compra, venda ou forja.

### Próximo passo

Abrir `dotnet/aplicativo/CotacaoForja.exe`, aceitar o UAC e conferir a leitura do cliente. Publicar versão nova só quando o usuário pedir, para as cópias em uso receberem o manifesto e o atualizador.

## Estado anterior — atualização automática do exe (25/12/2026)

Pedido: o programa deve atualizar sozinho, sem a pessoa ir ao site baixar o exe.

- O executável único, ao abrir, consulta `/releases/latest`. Se a tag estável for mais nova, baixa `CotacaoForja.exe`, confere SHA-256 (digest da API ou `CotacaoForja.exe.sha256`), grava `CotacaoForja.exe.new`, fecha, troca o arquivo e reabre.
- Referência: `../Perfect World Conduite/dotnet/src/Updater.cs` e o fluxo de `MainForm.CheckForUpdatesAsync`, adaptados para o WPF. URLs fora de `github.com`/`githubusercontent.com` não são baixadas.
- Debug com `CotacaoForja.dll` ao lado não se substitui. Nesse caso a pill continua e o botão abre a página da release.
- **Limite importante:** as cópias já distribuídas `v1.0.0` e `v1.0.1` não têm este código. Elas ainda só mostram a pill e abrem o site. A pessoa precisa instalar uma vez o exe que contém o atualizador; as versões seguintes passam a se trocar sozinhas.
- Versão no `.csproj` ainda é `1.0.1`. Esta etapa não publicou tag nova e não fez commit.
- Troca real de uma cópia em uso ainda não ocorreu: a release atual `v1.0.1` não contém o atualizador, e uma versão mais nova ainda não foi publicada.

### Validação desta etapa

- **Core:** 28/28 testes passaram, incluindo parser do exe/checksum e o bloqueio do Debug com DLL ao lado.
- **Interface WPF offline:** 38/38. Capturas inspecionadas: `evidencias/interface-clara/autoatualizacao.png` (layout igual, `v1.0.1`) e `autoatualizacao.atualizacao.png` (pill + modal; o harness não é o exe publicado, então o botão permanece **Abrir página da release**).
- **Debug x64:** compilou. Há `CotacaoForja.dll` ao lado do exe, então essa saída não se autoatualiza.
- **Publish local:** `dotnet/aplicativo/CotacaoForja.exe` único, 134683691 bytes, `ProductVersion` `1.0.1`, sem DLL ao lado. A troca automática só pode ser observada depois de publicar uma versão mais nova e abrir uma cópia que já tenha o atualizador.
- Sem pesquisa, compra, venda ou forja.

### Próximo passo

Publicar `v1.0.2` quando o usuário pedir. Quem estiver em `v1.0.0`/`v1.0.1` ainda precisa baixar esse exe uma vez. A partir daí, versões seguintes se substituem sozinhas. Cotação completa ao vivo segue pendente; não acionar compras/forja.

## Estado anterior — publicação v1.0.1 (25/12/2026)

Pedido: commit, push e publicar a nova versão para o programa atualizar.

- Versão: `<Version>` `1.0.1`, tag `v1.0.1`.
- Entra nesta release: exe único autocontido; seletor `elementclient*` com nick ou `PID <número>`; pastas de saída limpas.
- Atualização no app: ao abrir uma cópia `1.0.0`, a pill deve aparecer se `/releases/latest` for `v1.0.1`. O clique abre a página da release para baixar o exe. Não há substituição automática do executável.
- Notebook ainda não retestado.
- Commits desta entrega: `ef53105` (código) e `b5746ed` (handoff antes da tag). Tag anotada `v1.0.1` no commit `b5746ed`.
- Release: `https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/tag/v1.0.1`. Workflow `51877716974` concluiu com sucesso. `/releases/latest` responde `tag_name=v1.0.1`.
- Anexos: `CotacaoForja.exe` (134663211 bytes, SHA-256 `2a5c34d0370b44d92fd2c13d87a4d01bebbef931d1968ddb9b037144956e6983`) e `CotacaoForja.exe.sha256`. O exe baixado tem `ProductVersion` `1.0.1` e o hash confere com o arquivo SHA-256.
- Uma cópia `1.0.0` vê `v1.0.1` como mais nova. Uma cópia `1.0.1` não vê atualização. O clique continua abrindo a página da release; a troca do exe é manual.

### Validação antes da tag

- **Core:** 26/26 testes passaram.
- **Interface WPF offline:** 37/37. Captura inspecionada: `evidencias/interface-clara/release-1.0.1.png` (tag `v1.0.1`; fixture offline).
- **Debug x64:** compilou. `ProductVersion` do Debug: `1.0.1`.
- **Publish local:** `dotnet/aplicativo/CotacaoForja.exe` único, 134663211 bytes, `ProductVersion` `1.0.1`. Restos de Release intermediário foram apagados depois do publish. O hash local pode diferir do anexo da GitHub porque o workflow recompila no Actions.

### Próximo passo

Abrir uma cópia `1.0.0`, conferir a pill e baixar o exe da release. No notebook, abrir o `CotacaoForja.exe` v1.0.1 com o jogo aberto e conferir nick ou PID. Cotação completa ao vivo segue pendente; não acionar compras/forja.

## Estado anterior — conhecimento de nick/PID compartilhado (25/12/2026)

Pedido da etapa: registrar o procedimento de seleção do cliente para projetos novos obterem nick/PID da mesma forma. A skill `engenharia-software-pw` agora aponta para `references/selecao-cliente.md`. O catálogo central e o README do workspace também apontam para ela. Offsets continuam locais à build validada.

## Estado anterior — seletor de processo com nick ou PID (25/12/2026)

Pedido atual: revisar o dropdown de processo. No PC o personagem aparecia; no notebook não aparecia nem o nick nem o PID. Sem nick, o seletor deve mostrar `PID <número>`. Referência: lista do Conduíte e leitura delimitada do nick.

- Causa observada no código: a lista procurava só o processo `elementclient_64_beta`. No mesmo diretório do jogo existe também `elementclient_64.exe`, com SHA-256 diferente (`1d94b83f312f6c32386e0006d183534d3a687bdc80734d1513c15fef639cd795`). Se o notebook abrir esse executável, o dropdown antigo ficava vazio. O Conduíte lista qualquer processo cujo nome contenha `elementclient`.
- A lista agora enumera processos `elementclient*`. Todo processo encontrado entra no seletor. Nick só é lido quando o hash coincide com o perfil beta `64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558`. Sem nick, falha de leitura ou build diferente, o texto é `PID <número>`.
- Leitura do nick no perfil beta: `B+0x1BECD78 → +0x38 → +0x78`, vtable `B+0x156E440`, ID `host+0x948`, ponteiro `host+0xD48`, UTF-16LE delimitado em 128 bytes, com releitura de host/ID/ponteiro. Adaptado de RemontarPT/Conduite; não aplicado ao executável normal de hash diferente.
- ComboBox passou a usar template com `DisplayText` e `ToString()` devolve o mesmo texto, para o item não ficar em branco.
- Consulta de consignação continua exigindo o perfil beta. Cliente de outro hash aparece no seletor como PID, mas a leitura de mercado permanece bloqueada.
- Notebook não foi retestado nesta máquina. Próximo passo: abrir o `dotnet/aplicativo/CotacaoForja.exe` atualizado no notebook com o jogo aberto e conferir nick ou PID.

### Validação desta etapa

- Neste PC, com `elementclient_64_beta` PID 33984, a lista leu o nick `Coitadinho`. Captura real: `evidencias/interface-clara/seletor-ao-vivo.png`. UI Automation do item: `Coitadinho`. Sem pesquisa, compra, venda ou forja.
- **Core:** 26/26. **Interface offline:** 37/37. Debug x64 e publish do exe único atualizados. `dotnet/aplicativo/CotacaoForja.exe` também listou `Coitadinho` ao vivo.

## Estado anterior — pastas de saída limpas (25/12/2026)

Pedido atual: esclarecer as pastas e limpar saídas que não precisam ser usadas.

- Para usar o programa publicado: `dotnet/aplicativo/CotacaoForja.exe` (~128 MB).
- Para desenvolvimento: `dotnet/CotacaoForja/bin/x64/Debug/net9.0-windows/CotacaoForja.exe`.
- `dotnet/CotacaoForja/bin/Debug/net9.0-windows/` não é necessária. Surgia quando o build rodava sem `-p:Platform=x64`. Foi apagada. `Directory.Build.props` agora assume Platform x64 se a plataforma vier vazia ou AnyCPU; um `dotnet build -c Debug` seguinte gravou só em `bin/x64/Debug`.
- `dotnet/CotacaoForja/bin/x64/Release/net9.0-windows/win-x64/` não é o arquivo único. É saída intermediária do `dotnet publish`/`build -c Release`, com o runtime solto. Foi apagada. Volta a aparecer se alguém publicar ou compilar Release, e pode ser apagada de novo. O exe para enviar continua só em `dotnet/aplicativo`.
- Também foram removidas cópias antigas em `bin/Debug` de Core, GameClient, Tests e ferramentas, além das pastas temporárias de teste do publish. `dotnet/aplicativo` foi preservado.

### Validação desta limpeza

- Nenhum `CotacaoForja.exe` em execução.
- Depois da limpeza e do rebuild Debug: restaram o exe único em `dotnet/aplicativo` e os Debug x64 do app e do harness. Sem `bin\Debug` e sem Release intermediário.
- Builds Debug do projeto e da solução, 0 avisos/erros.

## Estado anterior — executável único em Release (25/12/2026)

Pedido da etapa: publicar o Release como o Conduíte, em um único `.exe` autocontido, mantendo o Debug com vários arquivos.

- Release habilita `PublishSingleFile`, `SelfContained`, `win-x64`, extração de bibliotecas nativas e símbolos incorporados. O empacotamento real é `dotnet publish ... -c Release -p:Platform=x64`. `dotnet build -c Release` continua gerando intermediários com o runtime ao lado, como no Conduíte.
- `Data/receitas.json` permanece a fonte e continua copiado para as saídas de build. No publish, o JSON **não** vai ao lado do exe: fica embutido como `CotacaoForja.Data.receitas.json`. Na inicialização, `RecipeCatalogLoader` usa o arquivo se existir; senão, o recurso embutido.
- Debug x64 permanece com `CotacaoForja.exe`, DLLs do app e `Data/receitas.json`, e continua exigindo .NET Desktop Runtime 9 x64.
- Layout, seletor de conta, tema, tabela, paginação e consulta ao jogo não foram alterados. A atualização continua só abrindo a página da release; não baixa nem substitui o executável.
- Workflow `.github/workflows/release.yml` passou a Windows, publica o exe único, gera `CotacaoForja.exe.sha256` e anexa os dois na GitHub Release. A release `v1.0.0` ainda está sem binário até uma tag nova ser enviada. Versão atual permanece `1.0.0`; esta etapa não publicou versão nova.
- Referência: `../Perfect World Conduite/dotnet/src/ConduiteDoCosmo.csproj` e o workflow de release do Conduíte. Não foi copiado o auto-update que substitui o exe.

### Validação desta etapa

- **Core:** 26/26 testes passaram.
- **Interface WPF offline:** 37/37 verificações passaram, incluindo carga da receita embutida. Captura inspecionada: `evidencias/interface-clara/arquivo-unico.png` (layout igual; fixture offline, sem jogo).
- **Builds:** Debug x64, Debug padrão e Release x64, 0 avisos/erros. Debug x64 ainda copia `Data/receitas.json`.
- **Publish:** `dotnet publish dotnet/CotacaoForja/CotacaoForja.csproj -c Release -p:Platform=x64` gerou somente `CotacaoForja.exe` (~128,4 MB). Copiado sozinho para pasta isolada, abriu a janela `Cotação de Forja` e fechou normalmente. Sem pesquisa, compra, venda ou forja.

```powershell
dotnet run --project dotnet/CotacaoForja.Tests/CotacaoForja.Tests.csproj -c Release -p:Platform=x64
dotnet run --project ferramentas/VerificarInterface/VerificarInterface.csproj -p:Platform=x64 -- dotnet/CotacaoForja/Data/receitas.json evidencias/interface-clara/nova-arquivo-unico.png
dotnet build dotnet/CotacaoForja/CotacaoForja.csproj -c Debug -p:Platform=x64
dotnet publish dotnet/CotacaoForja/CotacaoForja.csproj -c Release -p:Platform=x64 -o dotnet/aplicativo
```

### Publicar uma versão nova

1. Concluir as alterações do app.
2. Aumentar `<Version>` em `dotnet/CotacaoForja/CotacaoForja.csproj` (hoje `1.0.3`; próxima, por exemplo, `1.0.4`). A tag precisa ser maior que a versão que as pessoas já usam.
3. Testar: testes Core, harness WPF se a interface mudou, build Debug x64 e `dotnet publish` conferindo um único exe.
4. Commit e `git push origin master`.
5. Criar a tag alinhada: `git tag -a v1.0.4 -m "Cotação de Forja v1.0.4"` e `git push origin v1.0.4`.
6. O workflow publica o exe e cria a GitHub Release. Conferir `https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/latest` e o anexo `CotacaoForja.exe`.
7. A partir da versão com atualizador, o exe único baixa e se substitui sozinho. Cópias anteriores a esse código ainda mostram a pill e abrem a página da release.

Para publicar a próxima versão, use a skill global `$publicar-versao`. Depois desta etapa, o exe único baixa e se substitui sozinho; cópias anteriores ao atualizador ainda precisam baixar o arquivo uma vez. Cotação completa ao vivo segue pendente; não acionar compras/forja.

## Estado anterior — versão e atualização via GitHub Releases (25/12/2026)

Pedido atual: manter o layout (incluindo seletor de conta e botão de tema no topo da lateral) e acrescentar só um sistema discreto de versão/atualização.

- Barra de título: ao lado de `Pesquisa de itens aberta` aparece a tag discreta da versão atual (`v1.0.0`, lida de `<Version>` em `CotacaoForja.csproj`).
- Ao abrir, o app consulta `https://api.github.com/repos/MarcosEduard0/PerfectWorldConsiguinacao/releases/latest` e compara `tag_name` com a versão local. Se houver release estável mais nova, mostra a pill `↻ Nova versão vX.X.X disponível`.
- Clique na pill abre modal com notas da release e o botão **Abrir página da release**. Não baixa nem substitui o executável nesta etapa.
- Falhas de rede, 404, limite da API e JSON inválido são silenciosos: a pill permanece oculta e a interface não mostra erro.
- Layout da lateral, seletor de conta, tema, tabela, receitas e consulta ao jogo não foram alterados.
- Repositório público: `https://github.com/MarcosEduard0/PerfectWorldConsiguinacao`. Código de versão enviado em `master` (`256c9fd`). Tag e release `v1.0.0` publicadas em 25/12/2026; `/releases/latest` responde 200 com `tag_name=v1.0.0`.
- Workflow `.github/workflows/release.yml`: ao enviar uma tag `v*`, o GitHub Actions cria a Release com notas geradas. Próximas versões: atualizar `<Version>`, commitar, criar tag `vX.Y.Z` e `git push origin vX.Y.Z`.
- Referência reutilizada: parser/versão e tratamento de `tag_name` do Conduíte (`../Perfect World Conduite/dotnet/src/Updater.cs`), sem copiar o auto-update de executável único.

### Validação desta etapa

- **Core:** 26/26 testes passaram, incluindo parser de versão e de release GitHub.
- **Interface WPF offline:** 35/35 verificações passaram (FakeMarket + FakeUpdates; sem jogo e sem GitHub real no harness).
- **Builds:** Debug x64, Release x64 e Debug padrão, 0 avisos/erros. `ProductVersion` do Debug x64: `1.0.0`.
- Capturas inspecionadas: `evidencias/interface-clara/versao-atualizacao.png` (só `v1.0.0`), `.atualizacao.png` (pill + modal com fixture) e `.escuro.png` (tema escuro com a tag). Nenhuma pesquisa real, compra, venda ou forja foi acionada.
- Consulta real a `/releases/latest` em 25/12/2026: HTTP 200, `tag_name=v1.0.0`, `draft=false`, `prerelease=false`. Parser: versão local `1.0.0` → sem atualização; versão local `0.9.0` → atualização `v1.0.0` com URL da release. Com o app em `v1.0.0`, a pill permanece oculta, como esperado.

```powershell
dotnet run --project dotnet/CotacaoForja.Tests/CotacaoForja.Tests.csproj -c Release -p:Platform=x64
dotnet run --project ferramentas/VerificarInterface/VerificarInterface.csproj -p:Platform=x64 -- dotnet/CotacaoForja/Data/receitas.json evidencias/interface-clara/nova-versao.png
dotnet build dotnet/CotacaoForja/CotacaoForja.csproj -c Debug -p:Platform=x64
```

### Publicar uma versão nova

1. Concluir as alterações do app.
2. Aumentar `<Version>` em `dotnet/CotacaoForja/CotacaoForja.csproj` (hoje `1.0.0`; próxima, por exemplo, `1.0.1`). A tag precisa ser maior que a versão que as pessoas já usam.
3. Testar: testes Core, harness WPF se a interface mudou, build Debug x64.
4. Commit e `git push origin master`.
5. Criar a tag alinhada: `git tag -a v1.0.1 -m "Cotação de Forja v1.0.1"` e `git push origin v1.0.1`.
6. O workflow `.github/workflows/release.yml` cria a GitHub Release. Conferir `https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/latest`.
7. Recompilar/reabrir o exe local. Quem estiver numa versão antiga verá a pill ao abrir o app.

Para publicar a próxima versão, use a skill global `$publicar-versao` (`%USERPROFILE%\.codex\skills\publicar-versao\`). Ela vale para qualquer repositório versionado: descobre a versão, revisa, testa, commita, envia a tag e confere a release. A Release atual ainda não anexa o `.exe`; o app só abre a página da versão. Cotação completa ao vivo segue pendente; não acionar compras/forja.

## Estado anterior — interface clara e compras consolidadas (24/12/2026)

Pedido atual do usuário: substituir a grade por equipamento pelo desenho de referência com estética Windows clara, lateral Equipamentos, seleção Milenar/Sagrado, tabela única de compras, estoque compartilhado, progresso e total. Implementação concluída. As seções abaixo sobre interface escura e inventário por célula são históricas e foram substituídas por esta etapa.

- `MainWindow.xaml`: fundo #F3F5F7, cartões brancos #DCE1E7, acento #397F91, barra de título personalizada, painel lateral e tabela Material/Necessário/Já Possuo/Falta Comprar/Preço Unitário/Subtotal. Usa os PNGs originais já incorporados. Filtro de não utilizados ligado inicialmente, resumo da seleção, rodapé com total/progresso. Tamanho inicial 1340×780, mínimo 1240×740 para manter cabeçalhos e quatro linhas legíveis; tabela permite rolagem para o set completo. `Language=pt-BR` para números.
- `Themes/LightTheme.xaml` substitui o tema ativo em `App.xaml`; `DarkTheme.xaml` é legado sem uso. `NumericSpinner` passa a respeitar a largura externa e usa SetCurrentValue para digitação/setas preservarem o binding.
- `ViewModels/ConsolidatedMaterialViewModel.cs`: uma linha por material; necessidade soma somente peças selecionadas. Falta é Max(0, necessário − estoque); zero mostra `0 (Concluído)`. Estoque é informado manualmente em unidades do material da receita (Roda pronta, não fragmentos); não há leitura automática do inventário.
- `CategoryState.SharedOwned` preserva inventário consolidado por categoria em memória. `Core/Services/SharedInventory.cs` distribui esse estoque UMA vez entre as peças selecionadas, na ordem do catálogo, gerando snapshot para o calculador existente. Atribuição por ordem afeta a estimativa individual; total e compras consolidadas permanecem compartilhados. Excesso nunca gera falta negativa. Antigas classes MaterialRowViewModel/MaterialCellViewModel e callback por célula foram removidos da UI; API por peça no Core permanece para cálculo/testes.
- `MainViewModel.cs`: seleção e edição atualizam necessidade, filtro e progresso sem consultar o jogo. Invalidam a cotação/estimativas anteriores, evitando valores vencidos. Troca de categoria preserva seleção/estoque/cotação da respectiva categoria. Estado continua apenas em memória, sem persistência entre execuções. Durante consulta, seleção/estoque ficam desabilitados.
- Preço unitário é **média ponderada do custo efetivo das unidades cotadas**, incluindo conversões. Subtotal soma alocações, asterisco indica material incompleto e total mantém aviso incompleto. Tooltip explica média e compras/conversões; não é mínimo anunciado nem campo de preço manual. Antes de consultar, preço fica `—`; subtotal zero somente se nada falta. Progresso é a proporção de unidades já possuídas, limitada ao necessário, não porcentagem do valor em moedas.
- Paginação, filtro exato, perfil beta, conversão 10 fragmentos/Roda e pool de anúncios não foram alterados. SDK compartilhada continua adiada conforme decisão do usuário. Sagrado e taxas ainda pendentes; não preencher com exemplos da imagem.

### Validação e retomada

- **22/22 testes Core passaram**, incluindo 2 novos casos de estoque consolidado (não duplicar e limitar excesso/negativo).
- **16 verificações WPF offline passaram** em `ferramentas/VerificarInterface`: bindings, digitação e seta no spinner real, soma de duas peças, estoque descontado uma vez, cálculo/preço médio/subtotal, pesquisas deduplicadas, invalidação, preservação entre categorias, filtro, seleção vazia e set completo. O harness usa FakeMarket explicitamente, nunca PwMarketClient; ofertas de 100 moedas são somente fixtures de teste e não ficam no app.
- Capturas `evidencias/interface-clara/interface-entrega.png` e `.minima.png` registram teste anterior de largura mínima 1120 e expõem corte; essa largura foi aumentada para 1240. A captura final atualizada está em `interface-consolidada.png` e `.minima.png` após nova execução do harness. As capturas iniciais/anteriores foram preservadas como histórico, não confundir com entrega final.
- Debug x64 (via build do harness), Release x64 e Debug padrão compilados na revisão final, 0 avisos/erros. Hash SHA-256 da receita fonte e das três cópias de saída igual: `10a292a5d0b69bee47598e849404654a506e7abf454fc20449c3673696776b8a`.
- Aplicativo final Debug x64 aberto, PID 46948 nesta etapa (redescobrir ao retomar). Captura real por PrintWindow inspecionada: `evidencias/interface-clara/aplicativo-aberto.png`, com indicador Pesquisa de itens fechada e preços vazios coerentes. O indicador verde dos PNGs do harness vem da fixture, não comprova janela aberta no jogo. PIDs anteriores são históricos. Nenhuma pesquisa real, compra, venda ou forja foi acionada durante o redesign; consulta completa ao vivo continua pendente.

Comandos reproduzíveis, na raiz do projeto (escolha nome de PNG ainda inexistente):

```powershell
dotnet run --project dotnet/CotacaoForja.Tests/CotacaoForja.Tests.csproj -c Release -p:Platform=x64
dotnet run --project ferramentas/VerificarInterface/VerificarInterface.csproj -p:Platform=x64 -- dotnet/CotacaoForja/Data/receitas.json evidencias/interface-clara/nova-verificacao.png
dotnet build dotnet/CotacaoForja/CotacaoForja.csproj -c Debug -p:Platform=x64
dotnet build dotnet/CotacaoForja/CotacaoForja.csproj -c Release -p:Platform=x64
dotnet build dotnet/CotacaoForja/CotacaoForja.csproj -c Debug
```

Próximo passo concreto: usuário avaliar a interface atual e, em teste delimitado de consulta, conferir a cotação completa com os itens/quantidades selecionados. Não acionar compras/forja. Não ampliar para conexão independente nem SDK nesta etapa.

## Ícones originais aplicados no app — concluído em 24/12/2026

Usuário autorizou recortar e usar os ícones. **Decisão de arquitetura:** manter a estrutura atual. A futura mudança de versão terá uma pasta SDK/DLLs com funções compartilhadas de memória, leitura, envio e cliente; não criar essa SDK agora.

- `ferramentas/extrair_icones.py` extraiu 20 recortes de 32×32 do atlas, sem redimensionar ou alterar transparência. Conferida igualdade dos pixels RGBA depois da gravação de cada PNG. Originais de Codigos PW preservados.
- PNGs incorporados como recursos WPF em `dotnet/CotacaoForja/Assets/Items/<ID>.png`; `manifest.json` registra nome, ID, file_icon, coordenadas e hash de pixels, além de hashes das fontes. O aplicativo não depende do DDS, Python, sELedit ou caminhos externos para mostrar os ícones.
- `Themes/MaterialIcons.xaml` gerado com chaves `ItemIcon<ID>`, incluído em `App.xaml`. `CotacaoForja.csproj` incorpora os PNGs. `Data/receitas.json` atualiza só a escolha de iconKey dos 10 materiais; receitas, pesquisas, quantidades e conversões preservadas.
- Escolha visual: usar o ícone do **material normal da receita**, correspondente ao nome mostrado na tabela (Anel 59999, Roda 59988, Glória 59981, Máscara 59982 etc.). As versões negociáveis Bruto/Bruta foram extraídas separadamente e têm suas próprias chaves; não misturar os IDs. Sagrado pendente mantém seus placeholders.
- Compiladas Debug x64, Release x64 e Debug padrão, sem avisos/erros; 20 testes existentes passaram. Aplicativo Debug x64 aberto (PID 4784 nesta etapa; redescobrir). UI Automation confirmou 10 imagens e captura por PrintWindow foi inspecionada: `evidencias/icones/interface-render.png` mostra os ícones originais na tabela.
- A primeira captura por CopyFromScreen (`interface-com-icones.png`) estava encoberta pelo jogo; não usá-la como prova da renderização do app. `interface-render.png` é a captura válida da janela, sem trazer o app à frente do jogo.
- Nenhuma pesquisa/cotação ou transação foi disparada nesta etapa. Não foi criada SDK ou biblioteca compartilhada.

O extrator se recusa a sobrescrever PNGs existentes; para uma futura troca de versão, preparar entradas/saídas próprias e validar o mapeamento. O script prioriza o nome do material da receita e usa o nome de oferta apenas como alternativa, sem aproximar nomes.

## Investigação anterior de ícones originais — mapeamento

Usuário adicionou `Codigos PW/sufaces` (grafia real no disco) e perguntou se precisava procurar os ícones manualmente ou se o sELedit poderia mapeá-los. Confirmado no fonte do sELedit: `file_icon`/`file_icon1` do elements é associado pelo nome normalizado à lista `iconlist_ivtrm.txt` (CP936/GBK), que indica a célula no atlas `iconlist_ivtrm.dds`. A pasta compartilhada é adequada como material de origem; não mover/renomear como efeito dessa investigação.

- Arquivos efetivamente encontrados: `../../Codigos PW/sufaces/iconlist_ivtrm.dds`, `.txt` e variantes ivtrf. O atlas principal tem células 32×32, 128 colunas e 116 linhas listadas; DDS físico 4096×4096.
- Ferramenta criada: `ferramentas/mapear_icones.py`. Somente leitura dos originais, sem recortar/editar imagens nem alterar o app. Reutiliza o codec comprimido validado do Astrolábio e o perfil/layout do sELedit, com validação da versão, tamanhos, IDs e nomes exatos. É auxiliar investigativo do workspace, não dependência de execução do app.
- Resultado final: `evidencias/icones/mapeamento-materiais.json`, com **20 registros** (versões normais e negociáveis), ID, nome, file_icon e coordenadas. Todos os 10 nomes de mercado da receita e o fragmento foram encontrados, com correspondência única no atlas e limites dos retângulos conferidos. Elements SHA-256 `641a07df6529a57cf31faf2cc9fa312ee8d4c6a53ad3a614f7c358d63f82f010`.
- Os itens estão em **TASKNORMALMATTER_ESSENCE (índice 74)**. A tentativa inicial só com MATERIAL_ESSENCE/TASKMATTER_ESSENCE não encontrou os itens; `evidencias/icones/mapeamento.json` é essa exploração parcial, não o resultado final.
- Exemplos negociáveis: Morte Bruto ID 200332, x=3648/y=3648; Cinzas Bruta 200330, x=3680/y=3648; Anel Bruto 200326, x=3552/y=3648; fragmento da Roda 200335, x=3584/y=3648. Roda pronta ID 59988, x=1632/y=1312. Todos 32×32.
- Versões normais e Bruto/Bruta podem ter IDs **e ícones diferentes**. Preservar a escolha explicitamente; não identificar pelo preço estático nem inferir equivalência visual pelos nomes chineses dos arquivos.
- Referência: `../sELedit/sELedit/AssetManager.cs:405` e `:436` (índice e coordenadas), `../sELedit/docs/ELEMENTS_V604.md:63` (campos de ícone e vínculo).

A extração e integração planejadas nessa investigação foram concluídas na etapa descrita acima. Este trecho documenta a descoberta inicial, que não havia alterado o aplicativo.

## Última implementação — paginação e conversão da Roda, concluída (24/12/2026, 18:34)

Usuário informou que a Roda aparece na segunda página e que **10 fragmentos viram 1 Roda do Destino**. Implementadas paginação da pesquisa normal e comparação do custo de Rodas prontas com fragmentos, sem comprar/forjar. A versão anterior lia só a página visível e rejeitava outros nomes, por isso parava ao ver fragmentos na página 1. Agora lê páginas mistas e filtra apenas nomes exatos cadastrados, incluindo a conversão explícita.

Estado inicial: somente beta PID 27032 encontrado; app não estava em execução. `evidencias/paginacao/antes.json` registrou consulta `Roda` já na página de índice 1 (segunda). Perfil do executável revalidado, sem alterações no jogo.

### Perfil de paginação confirmado

- `shopManager = U64(host + 0x32C8)`; página atual `I32(shopManager+0x3D4)`, iniciando em 0; total de páginas `I32(shopManager+0x3E0)`.
- Fundamentação: Ghidra no banco beta próprio, métodos de provedores selecionados por vtable e limites .pdata. `FUN_1405F9A30` lê/decrementa índice; método-folha `0x1405F99F0` lê/incrementa e encaminha para `FUN_140C038F0`; esta só grava índice se `FUN_140C023D0` aceitar a página. `FUN_140C023D0` compara índice com o contador e copia até 20 entradas por página.
- Evidências estáticas: `evidencias/paginacao/ghidra-provedores/`, `metodos-folha.txt` (PseudoDisassembler, sem criar funções em folhas sem pdata), `ghidra-manager-confirmado/`. As falhas exploratórias por alvo-folha sem .pdata e stderr do Java foram preservadas nos logs; não confundir com as exportações concluídas.
- Navegação pelos controles normais **Btn_PageUp** e **Btn_PageDown**, com nome/pai/geometria/identidade validados. Volta ao início se necessário, lê cada índice uma vez e aguarda a transição esperada antes do próximo clique. Mudança da contagem, timeout ou identidade interrompe sem publicar cotação parcial nem repetir clique incerto.
- Toda cotação aciona Pesquisar uma vez, inclusive se o texto já for o mesmo; aguarda texto de pesquisa, estado de venda, aviso Lbl_Search vazio e duas leituras coerentes. A captura aceita nomes mistos para alcançar itens nas páginas seguintes; `MarketOfferCollector` só mantém nomes exatos configurados. Não usa startswith/prefixos como identificação.

### Modelos e cálculo

- `MaterialDefinition.Conversions` permite fontes explícitas: Roda tem `Frag. da Roda do Destino Bruto`, `UnitsPerMaterial=10`. A receita continua exigindo **10 Rodas** por peça e Já possuo continua em unidades de Roda, não de fragmento.
- `MarketOffer` preserva preço e quantidade originais do anúncio, além de PageIndex e UnitsPerMaterial. `MarketSnapshot` informa PagesRead/AllPagesRead. Anúncios iguais em páginas distintas não são deduplicados como se fossem a mesma loja.
- `QuoteCalculator` monta grupos inteiros usando os fragmentos mais baratos, inclusive entre diferentes anúncios, compara o custo marginal de cada grupo com a próxima Roda pronta e pode combinar ambas as fontes. Estoques são compartilhados entre peças; fragmentos não são reutilizados. Grupo incompleto não vira fração de Roda. Quantidade null permanece desconhecida e não é presumida como 1.
- `MaterialAllocation.Purchases` detalha unidades de origem, unidades produzidas e custo. Tooltip da linha Roda explica a proporção; tooltip da estimativa mostra os itens usados quando há conversão. Nenhuma montagem/forja é executada.

### Resultado real e testes

- Dois testes delimitados concluídos: `evidencias/paginacao/cotacao-roda-dotnet.json` e `cotacao-roda-atualizada.json` (este último já com atualização da pesquisa mesmo quando o texto é igual). Ambos percorreram 2 páginas e leram **33 anúncios: 25 de fragmentos e 8 de Rodas**, com 20 entradas na primeira página e 13 na segunda. Página final: índice 1, Vendendo, consulta Roda do Destino.
- A Roda pronta apareceu na segunda página, a partir de 42.700.000 moedas (15 unidades disponíveis nesse anúncio). Dez prontas custariam 427.000.000. Os 100 fragmentos mais baratos (20 a 2.900.000 + 80 a 3.000.000) custaram **298.000.000**, para produzir 10 Rodas. O cálculo escolheu fragmentos.
- **Esse valor é apenas dos materiais para as 10 Rodas**, sem taxas adicionais não informadas. O diagnóstico isolou a Roda marcando os outros materiais como já disponíveis APENAS no estado de teste em memória. Não é cotação completa da Bota nem leitura do inventário real.
- **20/20 testes offline passaram**: preservação das regras anteriores, conversão 100→10, grupos entre ofertas, grupo incompleto, comparação pronta/fragmentos, estoque compartilhado, inventário de Rodas já possuídas, coleta de páginas mistas e validação da razão.
- Debug x64, Release x64 e Debug padrão compilados sem avisos/erros. App Debug x64 reaberto (PID 33236 nesta etapa; redescobrir). Não foi acionado Calcular cotação na UI após abrir. Nenhuma transação, escrita de memória ou chamada remota.

Ferramenta de diagnóstico: `ferramentas/DiagnosticoLeitura` continua somente leitura com 4 argumentos. **Navegação real exige explicitamente `--percorrer --executar` juntos**. Para repetir um teste de paginação autorizado e com saída nova:

```powershell
dotnet run --project ferramentas/DiagnosticoLeitura/DiagnosticoLeitura.csproj -p:Platform=x64 -- 27032 dotnet/CotacaoForja/Data/receitas.json roda_destino evidencias/nova-consulta-roda.json --percorrer --executar
```

Pendências atuais: confirmar outras receitas/taxas/Sagrado; conferir os demais nomes negociáveis e a cotação completa de uma peça. Quantidades sem número ainda ficam null. A interface da consignação precisa estar aberta. As seções históricas abaixo que dizem paginação pendente estão superadas por esta implementação.

## Última correção — pesquisa do Anel carregava e dava timeout (24/12/2026, 17:47)

Usuário mostrou ofertas de Anel já carregadas junto do erro de tempo esgotado. Causa comprovada por leitura passiva do mesmo cliente beta: o cadastro esperava `Anel Bruto Entalhado do Crepúsculo` (34 caracteres), mas **Lbl_Name1..18 contém exatamente `Anel Bruto Entalhado do Crepúsc` (31)**. Não era demora do servidor. A validação exata rejeitava o texto e `ConsignmentNavigator.SearchSellOffersAsync` ocultava a divergência até gerar timeout genérico.

Correção proporcional:

- Em `dotnet/CotacaoForja/Data/receitas.json`, alterado somente `expectedOfferName` de `anel_crepusculo` para o nome exato observado, terminando em **Crepúsc**. Nome amigável, texto de busca, materiais e quantidades preservados.
- Mantida comparação exata em `ConsignmentReader`. Não aceitar prefixos genéricos nem truncar automaticamente nomes de outros itens.
- `ConsignmentNavigator` preserva a última exceção de leitura e a inclui na mensagem final e como InnerException; divergências futuras mostram observado/esperado em vez de apenas sugerir que a consulta não chegou. Não aumentou timeout nem acrescentou reenvios.

Comprovação .NET, **sem reenviar pesquisa ou clicar no jogo**: ferramenta nova `ferramentas/DiagnosticoLeitura/DiagnosticoLeitura.csproj`, reutilizando o leitor de produção. A configuração antiga reproduziu a divergência; a corrigida leu 18 anúncios na página, de 71.000 a 5.000.000 moedas. Melhor venda observada: 71.000 para 45 unidades. Uma oferta sem texto de quantidade continuou null. Não assumir valores globais nem quantidade 1.

Evidências: `evidencias/diagnostico-anel/nomes-recebidos.json`, `leitura-dotnet-antes.json` (falha reproduzida), `leitura-dotnet-depois.json` (18 ofertas) e `leitura-dotnet-distribuida.json` (validação usando a receita ao lado do executável).

```powershell
dotnet run --project ferramentas/DiagnosticoLeitura/DiagnosticoLeitura.csproj -p:Platform=x64 -- 27032 dotnet/CotacaoForja/Data/receitas.json anel_crepusculo evidencias/nova-leitura-anel.json
```

Essa ferramenta só lê a página atual; não instancia navegador nem envia entrada. Redescobrir PID e usar saída nova. O teste não completou a cotação de todos os materiais da Bota e não valida Roda do Destino ou os outros nomes ainda pendentes.

Compilações Debug x64, Release x64 e Debug padrão atualizadas, todas sem avisos/erros. Hashes das três cópias de receitas conferidos contra a fonte. **11/11 testes offline passaram**. O aplicativo anterior (PID 30676) deixou de estar em execução durante o diagnóstico; nenhum clique de confirmação foi enviado a ele e não houve encerramento forçado. A tentativa de registrar suas quantidades foi marcada `CaptureSucceeded=false` em `quantidades-antes-reabrir.json`; não interpretar a lista vazia como inventário zero confirmado. O executável Debug x64 atualizado foi aberto para o usuário, sem acionar Calcular cotação.

## Última manutenção — receita zerada no aplicativo, resolvida em 24/12/2026 às 17:42

O usuário mostrou Milenar com quatro materiais antigos, todas as necessidades zeradas e aviso de receita pendente, apesar de a receita já ter sido preenchida. Diagnóstico confirmado: a saída **`dotnet/CotacaoForja/bin/x64/Debug/net9.0-windows/Data/receitas.json`** ainda era de 17:22, com `isDataConfirmed=false` e quatro materiais. A fonte de 17:36, a saída Debug sem x64 no caminho e a saída Release x64 já tinham 10 materiais e `isDataConfirmed=true`.

Correção proporcional: compilado o projeto UI em **Debug|x64**, atualizando os assemblies/recursos e a cópia da receita usada nessa saída. Nenhuma regra de receita ou cálculo foi modificada. SHA-256 da fonte e da cópia atualizada: `D82A7AA0B31769522E4BB7BA2CE33C2C3F94B35242EC48862C6451A2E6854990`.

```powershell
dotnet build dotnet/CotacaoForja/CotacaoForja.csproj -c Debug -p:Platform=x64 --nologo -v:minimal
dotnet run --project dotnet/CotacaoForja.Tests/CotacaoForja.Tests.csproj -c Release -p:Platform=x64 --no-restore
```

Validação: build com 0 avisos/erros; **11/11 testes offline passaram**. Aberto o executável atualizado `dotnet/CotacaoForja/bin/x64/Debug/net9.0-windows/CotacaoForja.exe` (PID 30676 nesta sessão; redescobrir se necessário). UI Automation e captura real confirmaram Anel, Roda, Glória, Máscara e quantidades 400/10/200/20; placeholder Material 3 ausente. Janela ficou aberta para o usuário, na categoria Milenar/Bota. Não foi acionado Calcular cotação nem pesquisa no jogo nesta manutenção; a checagem automática de janela é somente leitura.

Evidências: `evidencias/receitas-atualizadas/verificacao-interface.json` e `interface-atualizada.png`. `App.xaml.cs` carrega a receita ao iniciar usando `AppContext.BaseDirectory/Data/receitas.json`; não há recarga automática com o app aberto. Em futuras atualizações, conferir a saída exata e reabrir a aplicação. `AGENTS.md` e `README.md` atualizados para refletir o protótipo .NET existente. As pendências Sagrado, taxa e cotação real .NET abaixo continuam válidas.

Orientação de continuidade generalizada em 24/12/2026: o usuário perguntou se a obrigação de handoff estava no agente global. Antes havia regra local e menção específica no catálogo; agora a regra geral também está em `%USERPROFILE%/.codex/AGENTS.md` e em `../../AGENTS.md`, seção Handoff obrigatório para continuidade. Ler na retomada e atualizar durante etapas relevantes e antes de encerrar ou trocar contexto/IA; reutilizar documentos equivalentes existentes.

## Pedido atual

Usuário definiu o funcionamento desejado: **usar o jogo aberto para consultar cotações ao abrir o programa**, sem conexão independente ao servidor. Após o teste de Morte, pediu verificar nova pesquisa por **Cinzas do Reino da Ilusão**. **Esse segundo teste também foi concluído**, conforme seção abaixo. Os resultados de Morte são do teste anterior.

Nesta retomada, mesmo PID 27032/HWND 3540094 e hash beta revalidados. `evidencias/cinzas-estado-inicial.json/.png`: pesquisa Morte ainda aberta em Vendendo. O mercado já mudou (menor venda visível de Morte 25.800.000), portanto não apresentar a cotação anterior como atual.

## Segundo teste — nova pesquisa de Cinzas, concluído às 16:13

- Acessado o campo normal Edt_Search, apagado Morte com END/Backspace, digitado **Cinzas do Reino da Ilusão** (acentos conferidos na memória) e acionado Btn_Search uma única vez. Nenhuma escrita de memória, função remota ou pacote fabricado.
- A interface retornou **Cinzas do Reino da Ilusão Bruta**. O nome não é idêntico ao texto pedido; preservar o sufixo **Bruta**. Não afirmar que foi lida uma versão sem esse sufixo.
- Leitor inicialmente esperava o texto exato sem Bruta e recusou publicar o item diferente, registrando observation_required. A captura mostrou Bruta; a leitura posterior, sem reenviar a pesquisa, explicitou o nome real. Isso foi diferença de nome, não falha de busca.
- Venda: 20 anúncios na página, preços de 1.000.000 a 1.970.000 moedas. Menor oferta: 1.000.000 para 9 unidades.
- Compra: 3 anúncios na página: 950.000 para 114 unidades; 700.000 para 100; 1 moeda para 9.999. Melhor oferta observada: 950.000.
- Nova pesquisa verificada por `evidencias/cinzas-pesquisa-vendendo.pesquisa.json`; os eventos registram exatamente um clique no campo e um clique em Pesquisar Item. Texto anterior e novo preservados.
- Resultados completos: `evidencias/cinzas-bruta-vendendo.json/.csv`, `cinzas-bruta-comprando.json/.csv` e `cinzas-bruta-retorno-vendendo.json/.csv`. Capturas: `cinzas-apos-pesquisa.png` e `cinzas-estado-comprando.png`. Relatório: `RESULTADO_CINZAS.md`.
- Trocou uma vez para Comprando e uma vez de volta para Vendendo. **Estado final: consulta Cinzas do Reino da Ilusão, item Bruta, aba Vendendo**. Não restaurou a busca Morte. Não houve transação.
- `ler_pagina.py` e `consultar_aba.py` agora recebem `--item` (nome exato) e mantêm Morte como padrão compatível. `pesquisar_item.py` faz a pesquisa normal com `--executar`; `--item` é o texto digitado e `--expected-item` pode distinguir o nome completo esperado nas ofertas.
- O teste real executou a busca uma vez e validou a leitura em ambos os lados. O parâmetro posterior `--expected-item` evita que a diferença de sufixo exija intervenção de observação; não foi feita outra pesquisa só para retestá-lo.

Exemplo de **somente leitura**, com a pesquisa atual aberta:

```powershell
python ferramentas/ler_pagina.py --pid 27032 --item "Cinzas do Reino da Ilusão Bruta" --output evidencias/nova-cotacao-cinzas.json
```

Para futura pesquisa normal (envia entrada; não executar como check), `pesquisar_item.py --pid <PID> --hwnd <HWND> --item "Cinzas do Reino da Ilusão" --expected-item "Cinzas do Reino da Ilusão Bruta" --executar --output <novo.json>`. Pode abrir/alterar a pesquisa e usa a janela de consignação já aberta. Abrir essa janela a partir de qualquer estado do jogo ainda não foi validado.

Autorizado: investigar/ler o processo e pesquisar pela interface normal quando necessário. Não há autorização para transações, gastos ou forja. Não chamar rotinas remotas, injetar código, escrever memória nem fabricar pacotes para este teste.

## Estado inicial confirmado

- Processo encontrado: PID 27032, `elementclient_64_beta`; HWND 3540094. Redescobrir em retomadas.
- Executável: `C:\Users\Marcos Eduardo\Documents\The Classic PW 1.8.7\x64\elementclient_64_beta.exe`.
- SHA-256 atual: `64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558`.
- Esse hash coincide com o perfil beta do projeto vizinho Perfect World Remontar PT. Não é o hash normal do banco ConduitStatic.
- Skill lida: `%USERPROFILE%/.codex/skills/automacao-windows-ghidra/SKILL.md`, referências memoria-windows.md e investigacao-ghidra.md.

## Referências consultadas

- `../Perfect World Remontar PT/docs/HANDOFF_MEMORIA.md`: cadeia de leitura beta `game=U64(B+0x1BECD78)`, `run=U64(game+0x38)`, `host=U64(run+0x78)`, ID `host+0x948`, nome UTF-16 apontado em `host+0xD48`. Revalidar no processo atual.
- `../Perfect World Conduite/dotnet/src/NavigationReader.cs`: UI `state=U64(run+0x30)`, `ui=U64(state+0x10)`. Diálogo nome em +0x80, visibilidade +0xD8; controles em tabela +0x288, nome +0x28, pai +0x18. São candidatos até revalidação nesta build.
- Banco Ghidra beta existente: `../Perfect World Remontar PT/investigacao/ghidra/PTBetaStatic.gpr` e `.rep` (análise direcionada).
- Banco normal completo: `../Perfect World Conduite/investigacao/ghidra/ConduitStatic.gpr` e `.rep` (hash diferente; não prova offsets beta).
- Ghidra: `../../Ferramentas/Ghidra/investigation/tools/ghidra_11.0.3_PUBLIC`; Java `C:/Program Files/Java/jdk-17`.
- Fonte: `../../Codigos PW/codigo_fonte/source/cnet/gdeliveryd/pshoplistitem.hpp` (consulta paginada por ID e tipo), `pshopmarket.cpp:360` (resultados), `../rpcdata/pshopitem` (preço), `../rpcdata/groleinventory` (ID/quantidade).
- XML: `../../Codigos PW/interfaces/offlineshopitemlist.xml`, diálogo `Win_ShopItemList`.

## Estado atual — teste concluído

**Sucesso na leitura real de ambas as abas.** Venda: 20 anúncios da página observada, 25.900.000 a 34.000.000 moedas. Compra: 6 anúncios da página observada, melhor oferta 24.900.000 moedas para 3 unidades. O menor anúncio de venda é de 25.900.000 para 4 unidades. A pesquisa `Morte` já estava aberta; não foi testada uma busca digitada nova.

Compra lida às 15:50:34 e venda atualizada às 15:51:07 de 24/12/2026 (São Paulo). **O jogo terminou na aba Vendendo**, como estava inicialmente. Foram dois cliques normais de aba (Comprando e depois Vendendo), sem negociação, gastos, alteração de memória ou chamadas remotas. A coleta lê apenas páginas já recebidas pelo cliente; não é uma API independente de servidor.

Arquivos finais: `RESULTADO_TESTE.md`, `evidencias/vendendo-retorno.json` e `.csv`, `evidencias/comprando-pagina-atual-03.json` e `.csv`. Capturas reais: `estado-inicial.png`, `estado-comprando.png` e `estado-final.png`. `evidencias/validacao-final-leitor.json` confirma novamente a leitura de venda após endurecer as conferências de aba/ação.

## Progresso real desta sessão

- `ferramentas/cliente_leitura.py`: OpenProcess 0x1010, leitura exata/bounded, hash, módulo/base via Toolhelp, horário de criação e identidade coerente. Sem comandos no jogo.
- `ferramentas/capturar_estado.py`: capturou `evidencias/estado-inicial.json` e `.png` da janela real (não a imagem da conversa). Personagem Coitadinho, ID 10880, base 0x140000000. Pesquisa `Morte` já aberta; aba Vendendo.
- `ferramentas/inspecionar_loja.py`: localizou por leitura `Win_ShopItemList` em 0xB4A55B70, vtable B+0x14A2E18. `evidencias/loja-inspecao-inicial.json` guarda os controles.
- Tabela de diálogos: UI+0x3F0, buckets +0x10, capacidade +0x28; nó next+0, **key AString +0x08, value diálogo +0x10**. NÃO copiar a ordem da tabela de controles, que usa key+0x10 e value+0x08. A primeira tentativa com ordem trocada não encontrou o diálogo; corrigida após inspeção de nós conhecidos. Sem ações.
- Texto UTF-16 do controle é apontado em control+0xE8. `Lbl_Name1..20` contém o item exato; `Lbl_Money1..20` contém os preços; `Img_1..20` contém texto da quantidade (vazio em várias linhas; ainda não converter vazio para 1 sem prova).
- `evidencias/venda-textos-inicial.json`: 20 anúncios efetivamente lidos da memória na página atual, preços 25.900.000 a 34.000.000; primeiro anúncio mostra quantidade 4. São os dados já carregados, sem nova pesquisa nesta etapa.
- Ghidra realmente executado no banco normal, somente leitura/sem análise: `evidencias/ghidra-descoberta-normal/` não encontrou strings definidas relevantes; isso NÃO prova ausência da lógica. `evidencias/ghidra-loja-normal/` resolveu 2 funções de UI, mas métodos específicos de loja foram UNRESOLVED. O banco normal é de outro hash, e não será modificado para completar análise do beta.
- No PowerShell, pipeline do headless retornou exit 1 apesar de scripts completados; logs registram EXPORTED e fechamento do projeto. Não declarar que métodos UNRESOLVED foram decompilados.

## Consolidação final e investigação beta

- `ler_pagina.py`: leitor reproduzível de uma página, item exato, ambos os lados. Duas leituras iguais, dados delimitados, hash e identidade conferidos. Texto em blocos curtos sem atravessar páginas de memória; detecta atualizações transitórias. Exporta JSON e CSV UTF-8 com BOM para Excel. Não envia entrada.
- `consultar_aba.py`: **ação separada**, só troca Rdo_Buy/Rdo_Sell se `--executar` estiver explícito; geometrias obtidas dos controles e conferidas no cliente. Usa SendMessageTimeoutW para WM_MOUSEMOVE/WM_LBUTTONDOWN/WM_LBUTTONUP ao HWND. Não usa CreateRemoteThread, WriteProcessMemory, shellcode nem pacotes. Uma sequência, aguarda resultado sem retry. Não executá-lo como teste de sintaxe.
- Flags da aba confirmadas antes/depois e por screenshot: radio+0x1A9 = 1 se marcado; par complementar Sell/Buy. O texto de Btn_1 é Comprar em Vendendo e Vender em Comprando, usado como conferência adicional. Não clicar nesses botões.
- Duas tentativas iniciais de consultar a aba pararam **antes de enviar qualquer mensagem**, durante atualização transitória de labels: logs `comprando-pagina-atual.interacao.json` e `comprando-pagina-atual-02.interacao.json` contêm apenas stopped. Corrigida a captura, o primeiro clique real está em `comprando-pagina-atual-03.interacao.json`, confirmado com 6 ofertas; a volta está em `vendendo-retorno.interacao.json`. Não interpretar os arquivos de falha como três cliques.
- A compra de 1 moeda para 9.999 unidades existe na tela e foi preservada. Não excluir como erro de leitura.
- Criado projeto **próprio beta** `investigacao/ghidra/ConsignacaoBeta.gpr` e `.rep`, usando o EXE atual e sem análise integral. No banco de trabalho foram criadas somente 4 funções justificadas por limites PE .pdata e vtable observada. `evidencias/justificativa-alvos-beta.json`, `investigacao/ghidra/alvos-loja-beta.tsv` e `.txt` documentam a seleção.
- Ghidra realmente descompilou RVA 0x5F8240, 0x5F9030, 0x5F9630 e 0x5F96B0 em `evidencias/ghidra-loja-beta/`; targets.tsv registra EXACT e program.tsv o hash beta. Não generalizar para todos os métodos da loja.
- FUN_1405F9030 resolve controles em arrays de 20; FUN_1405F96B0 atualiza provedores/estados e referencia FUN_1405F9D50. Os provedores ficam em dialog+0x738/+0x740 e o seletor em +0x748, mas esse seletor **não corresponde diretamente à aba compra/venda** (era 1 em Vendendo). Não usar como flag de lado.
- A exploração complementar `ghidra-atualizacao-beta.log` não foi concluída: geração do alvo FUN_1405F9D50 não encontrou cobertura .pdata, e faltou o arquivo de alvos para o post-script. Não criar função nesse endereço por adivinhação. Uma próxima análise pode usar PseudoDisassembler somente leitura, chamar/follow de funções conhecidas ou outra justificativa correta.
- Original beta e bancos de outros projetos preservados. Cache Ghidra e banco próprio estão ignorados no `.gitignore`; conservar o par .gpr/.rep no disco. Os warnings/erros de explorações permanecem registrados.

## Reproduzir e continuar

Na raiz deste projeto:

```powershell
Get-Process -Name elementclient_64_beta | Select-Object Id, MainWindowHandle, MainWindowTitle
python ferramentas/ler_pagina.py --pid 27032 --output evidencias/nova-leitura.json
```

Substitua pelo PID real, mantenha o item aberto e escolha saída ainda inexistente. Esse comando só lê; `capturar_estado.py` precisa também de `--hwnd` e Pillow. Scripts se recusam a sobrescrever saídas existentes. Python 3 e Windows x64; o leitor não requer Ghidra/pefile. O aplicativo .NET ainda não foi criado e não foi testado nesta sessão.

Para reexportar o Ghidra beta: usar a instalação documentada, Java 17, `-process elementclient_64_beta.exe -readOnly -noanalysis`, script `ExportAutomationEvidence.java` da skill, alvos `investigacao/ghidra/alvos-loja-beta.txt` e uma pasta de evidência nova. Verificar locks antes; não remover locks, não abrir dois analisadores e não confundir exportação com análise integral.

Próximos passos possíveis, ainda não executados:

1. Validar paginação e identificar o índice real. Não chamar os resultados atuais de menor/maior globais.
2. Ler ID numérico do item e quantidades do objeto de dados; ícone sem texto permanece null (não presumir 1).
3. Validar preço unitário e moeda em campos numéricos para futuras contas. O teste leu os valores anunciados exibidos; não validou transações.
4. Nova pesquisa e troca Morte → Cinzas **validadas no segundo teste**. Próximo passo de produto: portar o leitor/consulta para .NET, selecionar o cliente aberto, pesquisar os itens configurados e apresentar cotações e cálculo de forja, com perfil de build, I/O separado e cálculo puro. Ainda falta validar como abrir/acessar a consignação quando ela não estiver aberta. Não criar conexão independente nem automação de compra/forja como efeito colateral.
5. Manter este handoff atualizado em todas as próximas etapas, conforme pedido do usuário.

## Verificação final desta entrega

Confirmados: sintaxe dos cinco auxiliares Python; reconciliação de 3 pares JSON/CSV (venda, compra e leitura final); aba coerente com texto dos botões; 20 ofertas de venda e 6 de compra; exatamente 2 cliques reais de aba pelos logs. Documentação UTF-8 e nome acentuado do item conferidos. Não foram executadas transações nem testes de .NET. Os registros de falhas anteriores permanecem nas evidências; nenhum comando ficou pendente.

Atenção ao PowerShell 5: strings Unicode em scripts Python passados pelo pipeline podem virar `?` pelo OutputEncoding padrão. Preferir arquivo .py UTF-8 ou configurar explicitamente a codificação do pipeline. O relatório final foi corrigido/conferido; JSONs/CSVs originais gerados pelos arquivos .py preservaram os acentos.


## Protótipo .NET — Cotação de Forja (24/12/2026)

Criada a solução `dotnet/CotacaoForja.sln` (.NET 9, `x64`, WPF, sem pacotes NuGet externos), mantendo o fluxo com a janela de consignação já aberta.

### Arquitetura criada

- `dotnet/CotacaoForja.Core/`: modelos (`CatalogModels.cs`, `MarketModels.cs`, `QuoteModels.cs`), catálogo JSON extensível (`IRecipeCatalog`, `JsonRecipeCatalog`), preservação de estado por categoria (`WorkspaceState` / `CategoryState`), serviço puro de cálculo (`QuoteCalculator`) e orquestrador assíncrono (`QuoteCoordinator`).
- `dotnet/CotacaoForja.GameClient/`: porte em C#/.NET dos auxiliares Python validados para o hash beta `64aa608360362ec6db58d03fb35c4ef78ced4d61b4c11c5a046d17ba55373558` (`BetaBuildProfile`, `NativeMethods`, `ProcessMemoryReader`, `ConsignmentReader`, `ConsignmentNavigator`, `PwMarketClient`). OpenProcess `0x1010`, leitura delimitada, mensagens normais ao `HWND` apenas para `Edt_Search`, `Btn_Search` e `Rdo_Sell`; sem escrita de memória, chamadas remotas, pacotes fabricados ou botões de compra/venda.
- `dotnet/CotacaoForja/`: aplicação WPF fiel à referência visual escura (`MainWindow.xaml`, `Themes/DarkTheme.xaml`, `Themes/Icons.xaml`, `Controls/NumericSpinner`, `ViewModels/MainViewModel.cs`). Um único componente reutilizável alimentado por `Data/receitas.json` (`Bota`, `Luva`, `Calça`, `Peitoral`; `Milenar` e `Sagrado`). Alternar categoria ou editar `Já possuo` preserva seleções, quantidades e cotações anteriores sem disparar novas pesquisas.
- `dotnet/CotacaoForja.Tests/`: 11 testes unitários offline (sem acesso ao jogo).

### Regras implementadas e validadas em testes

- `faltante = Max(0, Necessário - Já possuo)` por equipamento/material (inventário informado por célula, sem dupla contagem).
- Pool compartilhado de ofertas de venda por material ordenado pelo menor preço, impedindo reutilização das mesmas unidades entre múltiplos equipamentos.
- Pesquisas deduplicadas por material quando mais de uma peça usa o mesmo item.
- Taxa de fabricação (`craftingFeeCoins`) somada por peça quando configurada.
- Ofertas insuficientes marcam o equipamento e o total como **incompletos**, nunca como custo zero.
- Ofertas com `quantity_shown == null` (ícone sem texto) **não são assumidas como 1** automaticamente.
- Bloqueio explícito quando a janela de pesquisa está fechada ou quando `isDataConfirmed` é `false`.

### Validações executadas

- Build `Release|x64` dos 4 projetos (`Core`, `GameClient`, `CotacaoForja`, `Tests`): **0 avisos, 0 erros**.
- `CotacaoForja.Tests`: **11/11 testes passaram**.
- Renderização off-screen de `MainWindow` validada em PNG e inspecionada visualmente; corrigido bug de binding `ProgressBar.Value` (`Mode=OneWay`) e ajustadas largura da coluna de materiais (`272`), centralização dos ícones de equipamentos e altura (`628`) para exibir as 4 linhas sem scrollbar.

### Limitações e pendência principal

- **Receitas reais não encontradas no repositório:** a busca no projeto e em `Projetos/` não encontrou as listas exatas de materiais, quantidades e taxas de fabricação de **Milenar** e **Sagrado** (apenas os nomes `Morte do Demônio Ancião Bruto` e `Cinzas do Reino da Ilusão Bruta` estavam registrados). Por isso, `dotnet/CotacaoForja/Data/receitas.json` foi criado com `isDataConfirmed: false` e aviso discreto na interface, evitando cálculos fictícios.
- **Teste ao vivo do cliente .NET pendente:** `elementclient_64_beta` não estava em execução durante esta etapa. Assim que o jogo estiver aberto com a consignação visível e `Data/receitas.json` preenchido, validar a integração real ponta a ponta.
- Mantidas as limitações herdadas dos auxiliares Python: paginação ainda não mapeada, quantidade `null` sem confirmação no objeto do item e dependência do hash beta validado.
- No ambiente sandboxed, compilar projetos individuais com `-m:1`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `APPDATA`/`LOCALAPPDATA` isolados e `RestoreConfigFile` vazio local; fora do sandbox, `dotnet build dotnet/CotacaoForja.sln -c Release -p:Platform=x64` funciona normalmente.

### Próximo passo concreto

1. Confirmar os materiais exatos, quantidades (por peça: Bota, Luva, Calça, Peitoral) e eventuais taxas de fabricação de **Milenar** e **Sagrado** (incluindo o texto de busca e o nome exato esperado na consignação).
2. Atualizar `dotnet/CotacaoForja/Data/receitas.json` com `isDataConfirmed: true` e validar a leitura/cotação real no cliente beta aberto.


### Receita Milenar preenchida (24/12/2026)

Usuário informou a receita real da categoria **Milenar** (física, leve e mágica compartilham os mesmos materiais/quantidades por peça):

- **Todas as 4 peças (Bota, Luva, Calça, Peitoral):** `400` Anel Entalhado do Crepúsculo, `10` Roda do Destino.
- **Bota:** `200` Glória de um Soberano, `20` Máscara de Tsu.
- **Luva:** `200` Malícia do Conselheiro, `20` Lamento de uma Dinastia.
- **Calça:** `200` Lâmina Demoníaca, `20` Absurdo da Senhora das Ilusões.
- **Peitoral:** `200` Cinzas do Reino da Ilusão, `20` Morte do Demônio Ancião.

Nomes negociáveis (`Bruto`/`Bruta`) configurados em `dotnet/CotacaoForja/Data/receitas.json` (`Milenar` com `isDataConfirmed: true`, `craftingFeeCoins: 0`):
- **Confirmados em teste real da consignação:** `Cinzas do Reino da Ilusão Bruta`, `Morte do Demônio Ancião Bruto`.
- **Confirmados em `sELedit/.../item_ext_desc.txt` (linhas 28241–28249, drops negociáveis 4-1; ainda aguardam validação ao vivo na consignação):** `Anel Bruto Entalhado do Crepúsculo`, `Glória de um Soberano Bruta`, `Lâmina Demoníaca Bruta`, `Malícia do Conselheiro Bruta`, `Lamento de uma Dinastia Bruta`, `Máscara de Tsu Bruta`, `Absurdo Sra. das Ilusões Bruta`.
- **Atenção para teste ao vivo:** `Roda do Destino` ficou com `expectedOfferName: "Roda do Destino"` (no `item_ext_desc.txt` linha 28250 apareceu `Frag. da Roda do Destino Bruto`, que é o fragmento). Confirmar no jogo se a `Roda do Destino` inteira é negociável e qual o nome exato listado.

Ajustes visuais adicionados:
- `DarkTheme.xaml`: estilo escuro minimalista para `ScrollBar` (a tabela `Milenar` tem 10 linhas).
- `MainWindow.xaml`: células `Necessário` com valor `0` ficam visualmente discretas (`#4B556B`) para destacar os itens realmente exigidos por cada peça.

Pendências:
- Confirmar eventual taxa em moedas (`craftingFeeCoins`) por peça em **Milenar**.
- Fornecer a receita real de **Sagrado** (permanece `isDataConfirmed: false`).
- Validar a cotação ao vivo com `elementclient_64_beta` aberto (conferindo os nomes exatos retornados na consignação para os 8 materiais ainda não testados ao vivo).


## Navegação separada da seleção na sidebar (25/12/2026)

Ajustado o comportamento da lateral **Equipamentos** mantendo o visual claro minimalista atual:

- **Clique no card (Bota, Luva, Calça, Peitoral):** atua apenas como aba de navegação (`CategoryState.ActiveViewId` / `EquipmentCardViewModel.IsActive`), destacando o card com fundo `#EDF5F7`, borda `#397F91` e barra lateral esquerda. A tabela principal mostra somente os materiais daquela peça e o título muda dinamicamente (`Materiais: Bota`, `Materiais: Luva`, etc.).
- **Checkbox dentro do card:** controla exclusivamente a inclusão/exclusão no cálculo final (`Total Estimado` e `Calcular cotação`), sem trocar a aba ativa nem empilhar/misturar materiais na visão individual. Em `MainWindow.xaml.cs`, `OnEquipmentCardMouseLeftButtonDown` ignora cliques originados dentro de um `CheckBox` via `VisualTreeHelper.GetParent`.
- **Item `Resumo do Set`:** adicionado logo abaixo dos quatro cards na lateral, ativando a visão consolidada de todos os equipamentos marcados (com título `Resumo do Set` e soma sem duplicar estoque).
- **Estoque global (`Já Possuo`) sincronizado:** continua ligado a `CategoryState.SharedOwned`, refletindo o mesmo saldo ao navegar entre Bota, Luva, Calça, Peitoral e Resumo do Set. Editar estoque ou alternar aba/categoria não dispara consultas automáticas e preserva estado por categoria (`ActiveViewId`, `SelectedEquipmentIds`, `SharedOwned`, `LastQuote`).
- **Cotação na tabela:** na visão individual exibe as alocações daquela peça (quando incluída na última cotação); em `Resumo do Set` exibe as alocações consolidadas. `InventoryProgress` / `InventoryProgressText` acompanham o set marcado (`Progresso do set marcado: X% dos materiais em estoque`).

### Validação desta etapa

- **Core:** `dotnet run --project dotnet/CotacaoForja.Tests/CotacaoForja.Tests.csproj -c Release -p:Platform=x64` — **22/22 testes passaram**, 0 avisos/erros.
- **Interface WPF offline:** `ferramentas/VerificarInterface` atualizado para cobrir separação clique vs checkbox, sincronização de estoque entre abas, `Resumo do Set`, invalidação de cotação, preservação entre categorias e filtro — **25/25 verificações passaram**.
- **Builds atualizados:** `Debug|x64` (via harness) e `Release|x64` de `CotacaoForja`, 0 avisos/erros.
- **Capturas inspecionadas:** `evidencias/interface-clara/navegacao-lateral.png` (visão individual `Materiais: Bota`) e `navegacao-lateral.resumo.png` (visão consolidada `Resumo do Set` com 4 peças marcadas). Nenhuma consulta real ou transação foi acionada.


## Dropdown de seleção do processo `element` (25/12/2026)

Adicionado dropdown no cabeçalho para vincular explicitamente qual processo `elementclient_64_beta` será consultado, seguindo o padrão do ecossistema (exibe apenas o nick do personagem quando disponível; caso contrário, `PID <número>`).

- `dotnet/CotacaoForja.Core/Models/MarketModels.cs`: adicionado `ClientProcessOption` (`ProcessId`, `CreationFileTime`, `CharacterName`, `PlayerId`, `IsBuildSupported`, `IsSearchWindowOpen`) com propriedade `DisplayText`.
- `dotnet/CotacaoForja.Core/Services/IMarketClient.cs`: adicionados `ListClientsAsync` e `SelectClient`.
- `dotnet/CotacaoForja.GameClient/PwMarketClient.cs`: enumera os processos `elementclient_64_beta`, lê identidade quando possível (sem descartar processos cujo nick ainda não está disponível) e vincula verificações de status e consultas exclusivamente ao processo selecionado, conferindo `CreationFileTime` contra reaproveitamento de PID.
- `dotnet/CotacaoForja/ViewModels/MainViewModel.cs`: adicionados `Clients`, `SelectedClient` e `RefreshClientsAsync` (preserva a seleção atual por PID/horário de criação; inicialmente seleciona o primeiro cliente com janela de pesquisa aberta ou o primeiro disponível).
- `dotnet/CotacaoForja/MainWindow.xaml` e `MainWindow.xaml.cs`: `ComboBox` `ClientComboBox` no cabeçalho, desabilitado durante consultas (`IsBusy`), com atualização automática ao abrir (`DropDownOpened`).

### Validações

- **Core:** **23/23 testes passaram** (incluindo `ClientProcessOption.DisplayText` com nick, vazio e nulo).
- **Interface WPF offline:** **27/27 verificações passaram** (incluindo listagem nick/`PID` e vinculação inicial do cliente).
- **Builds:** `Debug|x64` e `Release|x64` de `CotacaoForja`, 0 avisos/erros.
- **Captura visual inspecionada:** `evidencias/interface-clara/dropdown-cliente.png`.


## Suporte à tela inicial `Lista de Lojas` (`Win_ShopList`) (25/12/2026)

Inspeção real no cliente beta PID `27032` (`elementclient_64_beta`, personagem `Coitadinho`) confirmou que a tela inicial **Lista de Lojas** é o diálogo **`Win_ShopList`** (`vtable_rva: 0x14A3690`), com os mesmos nomes de controle de busca de `Win_ShopItemList` (`Edt_Search`, `Btn_Search`, `Rdo_Sell`, `Rdo_Buy`, `Lbl_Search`).

- `dotnet/CotacaoForja.GameClient/BetaBuildProfile.cs`: adicionados `ShopListDialogName = "Win_ShopList"` e `ShopListDialogVTableRva = 0x14A3690`.
- `dotnet/CotacaoForja.GameClient/ConsignmentReader.cs`: adicionados `TryFindOpenShopListDialog` e `TryFindOpenConsignmentDialog` (verifica `Win_ShopItemList` primeiro e `Win_ShopList` em seguida).
- `dotnet/CotacaoForja.GameClient/ConsignmentNavigator.cs`: `SwitchToSellTabAsync` e `SearchSellOffersAsync` passam a operar também em `Win_ShopList` (sem validar `Btn_1 == "Comprar"` nessa tela, onde `Btn_1` é `"Entrar"`). Após clicar `Btn_Search` em `Win_ShopList`, aguarda `Win_ShopItemList` ficar visível (`WaitForItemListDialogAsync`) e segue normalmente com a paginação e leitura de ofertas.
- `dotnet/CotacaoForja.GameClient/PwMarketClient.cs`: `ListClientsAsync`, `CheckSearchWindowStatusAsync` e `QuerySellOffersAsync` reconhecem ambas as telas via `TryFindOpenConsignmentDialog`.

### Validações

- **Builds:** `Debug|x64` e `Release|x64` de `CotacaoForja` compilados com **0 avisos, 0 erros**.
- **Teste real ao vivo no cliente PID `27032` a partir de `Win_ShopList`:**
  - `STATUS open=True msg='Pesquisa de itens aberta' char='Coitadinho'`.
  - Pesquisa de `Cinzas do Reino da Ilusão` executada a partir da tela inicial `Lista de Lojas`, abrindo `Win_ShopItemList` e retornando `side=vendendo pages=1 all=True offers=20 min=1500000 max=5000000` (sem transações).


## Receita Sagrado preenchida (25/12/2026)

Usuário informou a receita real da categoria **Sagrado** (comum para físico/leve/mágico por peça):

- **Todas as 4 peças:** `800` Anel Entalhado do Crepúsculo, `10` Roda do Destino, `10` Esmeralda Fumegante da Princesa (conversão: `10` fragmentos = `1` Esmeralda, mesma lógica da Roda).
- **Peitoral:** `400` Cinzas do Reino da Ilusão, `40` Morte do Demônio Ancião, `320` Asas do Soberano, `35` Coração Sincero de Chungyun.
- **Calça:** `400` Lâmina Demoníaca, `40` Absurdo da Senhora das Ilusões, `320` Espírito Guerreiro de Chungyun, `35` Arco do Soberano.
- **Bota:** `400` Glória de um Soberano, `40` Máscara de Tsu, `320` Beijo da Senhora Sagrada, `35` Cetro do Soberano.
- **Luva:** `400` Malícia do Conselheiro, `40` Lamento de uma Dinastia, `320` Asas do Soberano, `35` Esplendor da Ilusão de Nemen.

Atualizado `dotnet/CotacaoForja/Data/receitas.json` (`sagrado` com `isDataConfirmed: true`, `18` materiais, `craftingFeeCoins: 0`). Nomes negociáveis (`Bruto`/`Bruta`) extraídos de `sELedit/.../item_ext_desc.txt` (linhas 28327–28334, drops Dusk 4-2):
- `Esplendor da Ilusão de Nemen Bruto` (34 chars — verificar possível truncamento em 31 chars na consignação).
- `Coração Sincero de Chungyun Bruto` (33 chars — idem).
- `Espírito Guerreiro de Chungyun Bruto` (36 chars — idem).
- `Frag. de Esmeralda Fumegante Bruto` (34 chars — idem).
- `Esmeralda Fumegante da Princesa` (31 chars).
- `Beijo da Senhora Sagrada Bruta`, `Cetro do Soberano Bruto`, `Arco do Soberano Bruto`, `Asas do Soberano Bruta`.

### Validações

- **Core:** **23/23 testes passaram** (incluindo verificação completa das quantidades de `Sagrado` e razão `10` fragmentos para `esmeralda_princesa`).
- **Builds:** `Debug|x64` e `Release|x64` de `CotacaoForja` recompilados com **0 avisos, 0 erros** (cópia de `Data/receitas.json` atualizada em ambas as saídas).
- **Pendências:** confirmar os nomes exatos retornados em `Lbl_Name` na consignação para os 8 materiais novos (atenção ao limite de 31 caracteres observado no Anel), extrair os ícones PNG originais desses 8 itens se desejado e confirmar eventuais taxas de fabricação (`craftingFeeCoins`).


## Ícones originais de Sagrado extraídos de `Codigos PW/sufaces` (25/12/2026)

Reutilizando o atlas `Codigos PW/sufaces/iconlist_ivtrm.dds` / `.txt` e `elements.data` (mesmo padrão da etapa anterior de ícones de Milenar):

- Salvo mapeamento adicional em `evidencias/icones/mapeamento-sagrado.json` (sem sobrescrever `mapeamento-materiais.json`).
- Extraídos **11 novos PNGs 32×32** em `dotnet/CotacaoForja/Assets/Items/` com conferência RGBA pixel a pixel (`manifest.json` e `Themes/MaterialIcons.xaml` atualizados):
  - `59990` Esplendor da Ilusão de Nemen (`esplendor_nemen`)
  - `59991` Beijo da Senhora Sagrada (`beijo_senhora`)
  - `59992` Cetro do Soberano (`cetro_soberano`)
  - `59993` Arco do Soberano (`arco_soberano`)
  - `59994` Asas do Soberano (`asas_soberano`)
  - `59995` Coração Sincero de Chungyun (`coracao_chungyun`)
  - `59996` Espírito Guerreiro de Chungyun (`espirito_chungyun`)
  - `59997` Esmeralda Fumegante da Princesa (`esmeralda_princesa`)
  - Mais os 3 negociáveis que deram match exato (`200886`, `200887`, `200888`).
- `dotnet/CotacaoForja/Data/receitas.json`: todos os 8 materiais novos de **Sagrado** agora usam `ItemIcon<ID>`.
- `coracao_chungyun`: atualizado `name`, `searchQuery` e `expectedOfferName` para `Coração Sincero Chungyun` (a pedido do usuário; `Release|x64` e `Debug|x64` recompilados).
- `unmatched_names: []` para os nomes da receita. *(Observação: os outros 5 negociáveis de Dusk 4-2 com >31 caracteres não deram match exato no `elements.data`, reforçando a necessidade de validar seus nomes exatos ao vivo na consignação.)*
- **Builds:** `Release|x64` e `Debug|x64` de `CotacaoForja` recompilados com **0 avisos, 0 erros**.


## Conta e alternância de tema na barra lateral (25/12/2026)

- Removido o dropdown de contas da barra de título superior.
- Adicionados no topo da barra lateral esquerda (acima de **Equipamentos**), lado a lado: seletor compacto de conta online (`ClientComboBox`, nome + seta, atualização automática em `DropDownOpened`) e botão discreto de tema (ícone vetorial de lua no modo claro / sol no modo escuro).
- **Tema claro** mantido como padrão; alternância em tempo real para **tema escuro nativo cinza-ardósia** (`dotnet/CotacaoForja/Themes/SlateDarkTheme.xaml`), sem gradientes, bordas sutis e barra de rolagem adaptada.
- `Themes/LightTheme.xaml`, `Controls/NumericSpinner.xaml`, `MainWindow.xaml` e `MainWindow.xaml.cs` atualizados com `{DynamicResource ...}` e overlay dinâmico em `Resources.MergedDictionaries`.

### Validações

- **Harness WPF offline:** **30/30 verificações passaram** (incluindo tema claro padrão, troca para escuro e retorno para claro).
- **Builds:** `Debug|x64` e `Release|x64` de `CotacaoForja`, 0 avisos/erros.
- **Capturas inspecionadas:** `evidencias/interface-clara/sidebar-tema.png` (claro) e `sidebar-tema-v2.escuro.png` (escuro com `ScrollBar` adaptada).


## Ícone do aplicativo (`consiguinacao.ico`) (25/12/2026)

- Configurado `dotnet/consiguinacao.ico` em `CotacaoForja.csproj` (`<ApplicationIcon>` e `<Resource Include="..\consiguinacao.ico" Link="consiguinacao.ico" />`).
- Aplicado em `MainWindow.xaml` como ícone da janela (`Icon="/CotacaoForja;component/consiguinacao.ico"`) e no cabeçalho superior esquerdo (substituindo o quadradinho `▦`).
- Builds `Release|x64` e `Debug|x64` compilados com **0 avisos, 0 erros**; **30/30 verificações** de interface passaram.
- Captura inspecionada: `evidencias/interface-clara/com-icone-app.png`.
