# PerfectWorldConsiguinacao

Leia o [AGENTS.md central](../../AGENTS.md) e o [HANDOFF.md](HANDOFF.md) antes de continuar. Se o central estiver indisponível, procure `PW_WORKSPACE_ROOT/AGENTS.md` ou o ancestral `Programas PW/AGENTS.md`.

## Objetivo e escopo

Investigar a leitura das ofertas reais de compra/venda da consignação do Perfect World e, depois, avaliar um aplicativo .NET para calcular materiais e custo de forja. O preço cadastrado no elements.data não representa a cotação de mercado.

Teste autorizado em 24/12/2026: acessar o cliente beta e tentar ler **Morte do Demônio Ancião Bruto** e seus valores. Inclui pesquisa e leitura; não comprar, vender, forjar, confirmar gastos ou alterar o executável. Consultar o estado antes de qualquer interação. Sem fabricação de pacotes, injeção ou contorno de proteção.

Direcionamento posterior do usuário: o programa deve consultar pelo jogo aberto, quando ele quiser ver as cotações. Não desenvolver conexão independente. Testar também uma pesquisa nova de **Cinzas do Reino da Ilusão**, preservando os mesmos limites de pesquisa/leitura e sem transações.

Use a skill `automacao-windows-ghidra` para investigar o cliente. Diferencie fonte de referência, Ghidra, hipótese e leitura real. Hash/arquitetura/versão e base real devem preceder reutilização de offsets.

## Continuidade obrigatória

Por pedido expresso do usuário, manter **HANDOFF.md atualizado** durante o trabalho e antes de encerrar ou trocar de contexto/IA. Registrar objetivo, autorização, arquivos, comandos reproduzíveis, resultados, limitações e próximo passo. Não colocar segredos nem dumps amplos de memória no handoff.

Scripts de investigação em `ferramentas/`; capturas e resultados delimitados em `evidencias/`. Não modificar projetos de referência por consequência da investigação. Aplicação .NET ainda não criada.
