# Melhorias de Cotação de Forja — validação local

Entrega local, 27/12/2026. Continuidade completa em ../../HANDOFF.md.

| Verificação | Resultado |
| --- | --- |
| Core | 42 testes passaram; melhorias-20261227-core.txt |
| WPF offline | 54 verificações passaram; melhorias-20261227-wpf.txt |
| Build Debug x64, solução | 0 avisos/erros; melhorias-20261227-build-final.txt |
| Publicação final | Um EXE autocontido win-x64; melhorias-20261227-publicacao-final.txt |
| Manifesto do EXE | requireAdministrator; melhorias-20261227-final-exe.manifest |
| Ícones dos equipamentos | 8 PNGs 32×32, pixels iguais aos recortes; ../icones/equipamentos-20261227.json |
| Receitas | Comparadas com HEAD: mudaram somente nome das categorias e mapa de ícones |

Capturas finais com prefixo `melhorias-20261227-final`: inicial clara, UP 3, resumo, escuro e modal do atualizador. Inspeção visual confirmou layout e ícones. São fixtures: personagem Coitadinho e preços 50/100 não são leituras reais desta etapa.

EXE final: `dotnet/aplicativo/CotacaoForja.exe`, 134713899 bytes, versão de assembly 1.0.3. SHA-256 `7bc6046d84c21d524bee5ae267233369225cfc20fee3f1154680472983747ba5`. Cópia de validação em `dotnet/validacao-publicacao/melhorias-20261227-final/`; hashes conferidos iguais. Metadados: melhorias-20261227-final-artefato.json.

O EXE publicado não foi aberto nesta sessão não elevada; exige UAC. Executada UI pelo harness, sem cliente real. Foco real, velocidade e navegação nova em Comprando aguardam teste no jogo. Não houve pesquisa real, compra, venda, forja ou publicação remota.
