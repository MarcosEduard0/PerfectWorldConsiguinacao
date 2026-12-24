# Handoff — consignação

Atualizado em 24/12/2026. Leia também AGENTS.md e o central.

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
