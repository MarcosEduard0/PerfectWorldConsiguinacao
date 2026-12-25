using System.Diagnostics;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;

namespace CotacaoForja.GameClient;

public sealed class PwMarketClient : IMarketClient
{
    private readonly ConsignmentReader _reader = new();
    private readonly ConsignmentNavigator _navigator;

    public PwMarketClient()
    {
        _navigator = new ConsignmentNavigator(_reader);
    }

    public Task<SearchWindowStatus> CheckSearchWindowStatusAsync(CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var processes = Process.GetProcessesByName(BetaBuildProfile.ProcessName);
            if (processes.Length == 0)
            {
                return SearchWindowStatus.Closed("Pesquisa de itens fechada");
            }

            try
            {
                string? lastError = null;
                foreach (var proc in processes)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    try
                    {
                        using var reader = new ProcessMemoryReader(proc.Id);
                        var identity = reader.ReadIdentity();
                        var dialog = _reader.TryFindOpenShopDialog(reader, identity);
                        if (dialog != 0)
                        {
                            return new SearchWindowStatus(
                                true,
                                true,
                                true,
                                proc.Id,
                                identity.CharacterName,
                                "Pesquisa de itens aberta");
                        }

                        lastError = "Pesquisa de itens fechada";
                    }
                    catch (Exception ex)
                    {
                        lastError = ex.Message;
                    }
                }

                return new SearchWindowStatus(true, false, false, null, null, lastError ?? "Pesquisa de itens fechada");
            }
            finally
            {
                foreach (var proc in processes)
                    proc.Dispose();
            }
        }, cancellationToken);
    }

    public Task<MarketSnapshot> QuerySellOffersAsync(
        MaterialDefinition material,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(material);

        return Task.Run(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var processes = Process.GetProcessesByName(BetaBuildProfile.ProcessName);
            if (processes.Length == 0)
                throw new InvalidOperationException("Cliente do jogo não encontrado em execução.");

            try
            {
                foreach (var proc in processes)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    try
                    {
                        if (proc.MainWindowHandle == IntPtr.Zero)
                            continue;

                        using var reader = new ProcessMemoryReader(proc.Id);
                        var identity = reader.ReadIdentity();
                        var dialog = _reader.TryFindOpenShopDialog(reader, identity);
                        if (dialog == 0)
                            continue;

                        var snapshot = await _navigator.SearchSellOffersAsync(
                            reader,
                            proc.MainWindowHandle,
                            material,
                            cancellationToken).ConfigureAwait(false);

                        return snapshot;
                    }
                    catch (InvalidOperationException) when (processes.Length > 1)
                    {
                        // Tenta próximo cliente aberto se houver mais de um.
                    }
                }

                throw new InvalidOperationException("A janela de pesquisa de itens (consignação) não está aberta no cliente compatível.");
            }
            finally
            {
                foreach (var proc in processes)
                    proc.Dispose();
            }
        }, cancellationToken);
    }
}
