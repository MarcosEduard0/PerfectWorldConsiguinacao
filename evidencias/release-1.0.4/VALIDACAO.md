# Release v1.0.4 — 29/12/2026

- Commit da versão/tag: `d00c721f9e00cb647e65adb63aa9b10251e51764`.
- Tag anotada: `v1.0.4`.
- [Release publicada](https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/tag/v1.0.4).
- [Workflow 52604898356](https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/actions/runs/52604898356): success.
- 68 testes Core e 55 verificações WPF offline passaram. Captura release-1.0.4.png inspecionada, com versão correta. Sem interação no jogo.
- Publish local: único EXE autocontido win-x64, 134731819 bytes, ProductVersion 1.0.4, requireAdministrator. SHA-256 `4b81d7bdb56c4163e938b74dd0e8845e9798d92cedbd247b2e7ff2cf65ce0bf7`.
- Anexo GitHub baixado: `CotacaoForja.exe`, 134731819 bytes, ProductVersion 1.0.4, requireAdministrator. SHA-256 **`5e72fec23c646b951a2598c9a7cb853f1d606bccd0432cf9e1952ea428cc2a2d`**, igual ao arquivo `.sha256` e ao digest da API. Builds local/CI têm ambientes distintos e hashes distintos; ambos identificados separadamente.
- `/releases/latest` confirmou v1.0.4 estável, com os dois anexos, sem draft/prerelease.
- `dotnet/aplicativo/CotacaoForja.exe` atualizado com o anexo GitHub e hash idêntico. EXE não executado nesta validação; o harness fez a verificação funcional offline sem UAC.
- Limite: sequência nativa completa de Função/retorno de abas ainda aguarda validação operacional; pausa anterior do usuário foi respeitada. Atualizador em execução no PC do usuário não foi acionado.

Comandos reproduzíveis na raiz do projeto:

```powershell
dotnet run --project dotnet/CotacaoForja.Tests/CotacaoForja.Tests.csproj -c Release -p:Platform=x64
dotnet run --project ferramentas/VerificarInterface/VerificarInterface.csproj -c Verificacao -p:Platform=x64 -- dotnet/CotacaoForja/Data/receitas.json evidencias/interface-clara/nome-novo.png
dotnet publish dotnet/CotacaoForja/CotacaoForja.csproj -c Release -p:Platform=x64 -o dotnet/validacao-publicacao/pasta-nova
```

Evidências brutas/manifestos e logs locais da sessão não foram incluídos no commit. O documento resume a conferência sem publicar dumps do processo.
