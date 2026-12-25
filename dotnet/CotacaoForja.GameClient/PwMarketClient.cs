using System.Diagnostics;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;

namespace CotacaoForja.GameClient;

public sealed class PwMarketClient : IMarketClient
{
    private readonly ConsignmentReader _reader = new();
    private readonly ConsignmentNavigator _navigator;
    private readonly object _selectionLock = new();
    private int? _selectedProcessId;
    private ulong? _selectedCreationFileTime;

    public PwMarketClient()
    {
        _navigator = new ConsignmentNavigator(_reader);
    }

    public void SelectClient(int? processId, ulong? creationFileTime = null)
    {
        lock (_selectionLock)
        {
            _selectedProcessId = processId;
            _selectedCreationFileTime = creationFileTime is > 0 ? creationFileTime : null;
        }
    }

    public Task<IReadOnlyList<ClientProcessOption>> ListClientsAsync(CancellationToken cancellationToken)
    {
        return Task.Run<IReadOnlyList<ClientProcessOption>>(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            var processes = Process.GetProcessesByName(BetaBuildProfile.ProcessName);
            var options = new List<ClientProcessOption>(processes.Length);

            try
            {
                foreach (var proc in processes.OrderBy(p => p.Id))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    try
                    {
                        using var reader = new ProcessMemoryReader(proc.Id);
                        var created = reader.CreationFileTime;
                        try
                        {
                            var identity = reader.ReadIdentity();
                            var (dialog, _) = _reader.TryFindOpenConsignmentDialog(reader, identity);
                            var nick = string.IsNullOrWhiteSpace(identity.CharacterName)
                                ? null
                                : identity.CharacterName.Trim();

                            options.Add(new ClientProcessOption(
                                proc.Id,
                                created,
                                nick,
                                identity.PlayerId,
                                true,
                                dialog != 0));
                        }
                        catch
                        {
                            options.Add(new ClientProcessOption(
                                proc.Id,
                                created,
                                null,
                                0,
                                true,
                                false));
                        }
                    }
                    catch
                    {
                        options.Add(new ClientProcessOption(
                            proc.Id,
                            TryGetProcessCreationFileTime(proc),
                            null,
                            0,
                            false,
                            false));
                    }
                }
            }
            finally
            {
                foreach (var proc in processes)
                    proc.Dispose();
            }

            return options;
        }, cancellationToken);
    }

    public Task<SearchWindowStatus> CheckSearchWindowStatusAsync(CancellationToken cancellationToken)
    {
        return Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            int? selectedPid;
            ulong? selectedCreated;
            lock (_selectionLock)
            {
                selectedPid = _selectedProcessId;
                selectedCreated = _selectedCreationFileTime;
            }

            if (selectedPid.HasValue)
            {
                return CheckSingleProcess(selectedPid.Value, selectedCreated);
            }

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
                    var status = CheckSingleProcess(proc.Id, null);
                    if (status.IsSearchWindowOpen)
                        return status;
                    lastError = status.Message;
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

            int? selectedPid;
            ulong? selectedCreated;
            lock (_selectionLock)
            {
                selectedPid = _selectedProcessId;
                selectedCreated = _selectedCreationFileTime;
            }

            if (selectedPid.HasValue)
            {
                using var proc = TryGetProcessById(selectedPid.Value);
                if (proc is null || proc.HasExited)
                    throw new InvalidOperationException($"O processo selecionado (PID {selectedPid.Value}) não está mais em execução.");

                if (proc.MainWindowHandle == IntPtr.Zero)
                    throw new InvalidOperationException($"O processo selecionado (PID {selectedPid.Value}) não possui janela principal acessível.");

                using var reader = new ProcessMemoryReader(proc.Id);
                if (selectedCreated.HasValue && reader.CreationFileTime != selectedCreated.Value)
                    throw new InvalidOperationException("O processo selecionado foi reiniciado. Selecione o cliente novamente no menu.");

                var identity = reader.ReadIdentity();
                var (dialog, _) = _reader.TryFindOpenConsignmentDialog(reader, identity);
                if (dialog == 0)
                    throw new InvalidOperationException("A janela de consignação (Lista de Lojas ou pesquisa de itens) não está aberta no cliente selecionado.");

                return await _navigator.SearchSellOffersAsync(
                    reader,
                    proc.MainWindowHandle,
                    material,
                    cancellationToken).ConfigureAwait(false);
            }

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
                        var (dialog, _) = _reader.TryFindOpenConsignmentDialog(reader, identity);
                        if (dialog == 0)
                            continue;

                        return await _navigator.SearchSellOffersAsync(
                            reader,
                            proc.MainWindowHandle,
                            material,
                            cancellationToken).ConfigureAwait(false);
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

    private SearchWindowStatus CheckSingleProcess(int processId, ulong? expectedCreationFileTime)
    {
        try
        {
            using var reader = new ProcessMemoryReader(processId);
            if (expectedCreationFileTime.HasValue && reader.CreationFileTime != expectedCreationFileTime.Value)
                return SearchWindowStatus.Closed("Pesquisa de itens fechada");

            var identity = reader.ReadIdentity();
            var (dialog, _) = _reader.TryFindOpenConsignmentDialog(reader, identity);
            if (dialog != 0)
            {
                return new SearchWindowStatus(
                    true,
                    true,
                    true,
                    processId,
                    identity.CharacterName,
                    "Pesquisa de itens aberta");
            }

            return new SearchWindowStatus(true, true, false, processId, identity.CharacterName, "Pesquisa de itens fechada");
        }
        catch (Exception ex)
        {
            return new SearchWindowStatus(true, false, false, processId, null, ex.Message);
        }
    }

    private static Process? TryGetProcessById(int processId)
    {
        try
        {
            return Process.GetProcessById(processId);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private static ulong TryGetProcessCreationFileTime(Process proc)
    {
        try
        {
            return (ulong)proc.StartTime.ToFileTimeUtc();
        }
        catch
        {
            return 0;
        }
    }
}
