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

            var processes = ClientProcessDiscovery.GetCandidateProcesses();
            var options = new List<ClientProcessOption>(processes.Length);

            try
            {
                foreach (var proc in processes.OrderBy(p => p.Id))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    options.Add(ReadClientOption(proc));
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

            var processes = ClientProcessDiscovery.GetCandidateProcesses();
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
        => QueryOffersAsync(material, "vendendo", cancellationToken);

    public Task<MarketSnapshot> QueryBuyOffersAsync(MaterialDefinition material, CancellationToken cancellationToken)
        => QueryOffersAsync(material, "comprando", cancellationToken);

    public Task FocusSelectedClientAsync(CancellationToken cancellationToken) => Task.Run(async () =>
    {
        int? selectedPid;
        ulong? selectedCreated;
        lock (_selectionLock)
        {
            selectedPid = _selectedProcessId;
            selectedCreated = _selectedCreationFileTime;
        }
        if (!selectedPid.HasValue || !selectedCreated.HasValue)
            throw new InvalidOperationException("Selecione o personagem novamente antes de calcular a cotação.");
        cancellationToken.ThrowIfCancellationRequested();
        using var proc = TryGetProcessById(selectedPid.Value)
            ?? throw new InvalidOperationException("O cliente selecionado foi encerrado.");
        using var reader = new ProcessMemoryReader(proc.Id);
        if (reader.CreationFileTime != selectedCreated.Value)
            throw new InvalidOperationException("O cliente selecionado foi reiniciado. Selecione o personagem novamente.");
        reader.ReadIdentity(); // Perfil validado e personagem conectado antes de atuar na janela.
        var hwnd = proc.MainWindowHandle;
        NativeMethods.GetWindowThreadProcessId(hwnd, out var windowPid);
        if (hwnd == IntPtr.Zero || windowPid != proc.Id)
            throw new InvalidOperationException("Janela do personagem selecionado indisponível.");
        if (NativeMethods.IsIconic(hwnd))
        {
            NativeMethods.ShowWindowAsync(hwnd, 9); // SW_RESTORE
            await Task.Delay(150, cancellationToken).ConfigureAwait(false);
        }
        NativeMethods.SetForegroundWindow(hwnd);
        for (var attempt = 0; attempt < 10; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (NativeMethods.GetForegroundWindow() == hwnd && !NativeMethods.IsIconic(hwnd)) return;
            await Task.Delay(50, cancellationToken).ConfigureAwait(false);
        }
        throw new InvalidOperationException("O Windows não permitiu colocar o jogo em primeiro plano. Ative a janela e tente calcular novamente.");
    }, cancellationToken);

    private Task<MarketSnapshot> QueryOffersAsync(MaterialDefinition material, string side, CancellationToken cancellationToken)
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

                return await _navigator.SearchOffersAsync(
                    reader,
                    proc.MainWindowHandle,
                    material,
                    cancellationToken, side, requireForeground: true).ConfigureAwait(false);
            }

            var processes = ClientProcessDiscovery.GetCandidateProcesses();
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

                        return await _navigator.SearchOffersAsync(
                            reader,
                            proc.MainWindowHandle,
                            material,
                            cancellationToken, side, requireForeground: true).ConfigureAwait(false);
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

    public Task<SearchWindowStatus> EnsureConsignmentOpenAsync(CancellationToken cancellationToken) => Task.Run(async () =>
    {
        int? selectedPid; ulong? selectedCreated;
        lock (_selectionLock)
        {
            selectedPid = _selectedProcessId; selectedCreated = _selectedCreationFileTime;
        }
        cancellationToken.ThrowIfCancellationRequested();
        if (!selectedPid.HasValue || !selectedCreated.HasValue)
            throw new InvalidOperationException("Selecione o personagem antes de abrir a consignação.");
        using var proc = TryGetProcessById(selectedPid.Value)
            ?? throw new InvalidOperationException("O cliente selecionado foi encerrado.");
        using var reader = new ProcessMemoryReader(proc.Id);
        if (reader.CreationFileTime != selectedCreated.Value)
            throw new InvalidOperationException("O processo foi reiniciado. Selecione o personagem novamente.");
        var hwnd = proc.MainWindowHandle;
        NativeMethods.GetWindowThreadProcessId(hwnd, out var owner);
        if (hwnd == IntPtr.Zero || owner != proc.Id)
            throw new InvalidOperationException("Janela do cliente selecionado indisponível.");
        await _navigator.EnsureConsignmentOpenAsync(reader, hwnd, cancellationToken).ConfigureAwait(false);
        var identity = reader.ReadIdentity();
        return new SearchWindowStatus(true, true, true, proc.Id, identity.CharacterName, "Pesquisa de itens aberta");
    }, cancellationToken);

    private ClientProcessOption ReadClientOption(Process proc)
    {
        var created = TryGetProcessCreationFileTime(proc);
        try
        {
            using var reader = new ProcessMemoryReader(proc.Id);
            created = reader.CreationFileTime;
            var nick = reader.TryReadCharacterName();
            uint playerId = 0;
            var shopOpen = false;

            try
            {
                var identity = reader.ReadIdentity();
                playerId = identity.PlayerId;
                if (string.IsNullOrWhiteSpace(nick) && !string.IsNullOrWhiteSpace(identity.CharacterName))
                    nick = identity.CharacterName.Trim();

                var (dialog, _) = _reader.TryFindOpenConsignmentDialog(reader, identity);
                shopOpen = dialog != 0;
            }
            catch
            {
                // Login, troca de personagem ou UI ainda incompleta: manter nick/PID.
            }

            return new ClientProcessOption(
                proc.Id,
                created,
                nick,
                playerId,
                true,
                shopOpen);
        }
        catch
        {
            return new ClientProcessOption(
                proc.Id,
                created,
                null,
                0,
                false,
                false);
        }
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
