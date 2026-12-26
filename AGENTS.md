# PerfectWorldConsiguinacao

Leia o [AGENTS.md central](../../AGENTS.md) e o [HANDOFF.md](HANDOFF.md) antes de continuar. Se o central estiver indisponível, procure `PW_WORKSPACE_ROOT/AGENTS.md` ou o ancestral `Programas PW/AGENTS.md`.

## Objetivo e escopo

Manter o protótipo .NET de cotação de forja e a investigação da leitura das ofertas reais de compra/venda da consignação do Perfect World. O preço cadastrado no elements.data não representa a cotação de mercado.

Teste autorizado em 24/12/2026: acessar o cliente beta e tentar ler **Morte do Demônio Ancião Bruto** e seus valores. Inclui pesquisa e leitura; não comprar, vender, forjar, confirmar gastos ou alterar o executável. Consultar o estado antes de qualquer interação. Sem fabricação de pacotes, injeção ou contorno de proteção.

Direcionamento posterior do usuário: o programa deve consultar pelo jogo aberto, quando ele quiser ver as cotações. Não desenvolver conexão independente. Testar também uma pesquisa nova de **Cinzas do Reino da Ilusão**, preservando os mesmos limites de pesquisa/leitura e sem transações.

Use a skill `automacao-windows-ghidra` para investigar o cliente. Diferencie fonte de referência, Ghidra, hipótese e leitura real. Hash/arquitetura/versão e base real devem preceder reutilização de offsets.

## Continuidade obrigatória

Por pedido expresso do usuário, manter **HANDOFF.md atualizado** durante o trabalho e antes de encerrar ou trocar de contexto/IA. Registrar objetivo, autorização, arquivos, comandos reproduzíveis, resultados, limitações e próximo passo. Não colocar segredos nem dumps amplos de memória no handoff.

Scripts de investigação em `ferramentas/`; capturas e resultados delimitados em `evidencias/`. Não modificar projetos de referência por consequência da investigação.

## Aplicação .NET e receitas

- Interface atual: tema claro `Themes/LightTheme.xaml`, painel lateral e tabela consolidada. `CategoryState.SharedOwned` guarda inventário por material/categoria; `SharedInventory.Allocate` distribui uma única vez entre peças. Editar seleção/estoque invalida cotação e não dispara consulta. Preço unitário é média ponderada do custo efetivamente cotado, incluindo conversões. Detalhes atuais no início do [HANDOFF.md](HANDOFF.md).
- Validação: 28 testes Core e 38 verificações WPF offline em `ferramentas/VerificarInterface` (FakeMarket/FakeUpdates, sem jogo). Não confundir screenshots/valores de fixture com cotação real.
- Versão atual: `<Version>` em `CotacaoForja.csproj`. A barra de título mostra `vX.X.X`. No executável único, uma release estável mais nova em `MarcosEduard0/PerfectWorldConsiguinacao` é baixada, conferida por SHA-256, substitui o exe e o programa reabre. O Debug não se autoatualiza. Falhas da API na consulta inicial ficam silenciosas.
- Seletor de processo: liste `elementclient*`, mostre o nick quando o hash coincidir com um perfil validado (`elementclient_64_beta` `64aa6083...` ou `elementclient_64` `1d94b83f...`) e use `PID <número>` se o nick falhar. Procedimento compartilhado em `engenharia-software-pw/references/selecao-cliente.md`. Não aplicar a cadeia de nick a outra build sem revalidar o hash.
- Elevação: `dotnet/CotacaoForja/app.manifest` usa `requireAdministrator`, como o Conduíte. Debug e o exe publicado pedem UAC ao abrir. O harness WPF não usa esse manifesto.

- Solução `dotnet/CotacaoForja.sln`, WPF/.NET 9 x64, com Core, GameClient, UI e testes offline.
- Receita fonte: `dotnet/CotacaoForja/Data/receitas.json`. No Debug e no build comum, o app carrega `Data/receitas.json` ao lado do executável uma única vez na inicialização. No exe publicado, a mesma receita vai embutida. Atualizar a fonte exige compilar/publicar e reabrir a aplicação.
- Pastas de uso: Debug x64 em `dotnet/CotacaoForja/bin/x64/Debug/net9.0-windows/`; exe único em `dotnet/aplicativo/CotacaoForja.exe`. `Directory.Build.props` força Platform x64 quando o build não informa plataforma, para não recriar `bin/Debug`. A pasta `bin/x64/Release/net9.0-windows/win-x64/` é intermediária do publish e não é o arquivo de distribuição. Conferir o caminho do executável e o hash da receita na saída usada antes de dizer que o app está atualizado.
- Compilar Debug x64: `dotnet build dotnet/CotacaoForja/CotacaoForja.csproj -c Debug -p:Platform=x64`. Publicar o exe único: `dotnet publish dotnet/CotacaoForja/CotacaoForja.csproj -c Release -p:Platform=x64 -o dotnet/aplicativo`. Testes offline: `dotnet run --project dotnet/CotacaoForja.Tests/CotacaoForja.Tests.csproj -c Release -p:Platform=x64`.
- Milenar preenchida; Sagrado continua pendente. Detalhes e limitações no handoff. Não inventar materiais, quantidades ou taxa de forja.
- Paginação .NET implementada: consultar o perfil/estado confirmado no handoff. Avançar pelos botões normais, validar índice/total e não reenviar cliques incertos. Filtrar nomes exatos depois de ler páginas mistas, sem contabilizar página duas vezes.
- Roda do Destino admite fonte alternativa explícita de **10 Frag. da Roda do Destino Bruto para 1 Roda**. Comparar grupos inteiros com Rodas prontas, respeitando estoque compartilhado e quantidades desconhecidas. Já possuo da linha Roda representa Rodas prontas.
- Ícones originais: PNGs incorporados em `Assets/Items`, manifest com ID/origem e dicionário `Themes/MaterialIcons.xaml`. A tabela usa os materiais normais da receita; versões Bruto/Bruta têm recursos separados. Não depender do atlas externo em execução.
- Decisão do usuário: manter a estrutura atual. Na futura mudança de versão, planejar pasta SDK/DLLs compartilhadas para memória, leitura, envio e cliente; não antecipar essa refatoração.
