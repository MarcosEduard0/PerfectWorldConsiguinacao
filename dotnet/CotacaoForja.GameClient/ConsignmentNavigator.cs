using System.ComponentModel;
using System.Runtime.InteropServices;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;

namespace CotacaoForja.GameClient;

/// <summary>
/// Envia apenas mensagens normais de mouse/teclado ao HWND para pesquisar itens e alternar abas.
/// Nunca clica em botões de compra/venda, não escreve memória e não usa chamadas remotas.
/// </summary>
public sealed class ConsignmentNavigator
{
    private static readonly HashSet<string> AllowedClickControls = new(StringComparer.Ordinal)
    {
        BetaBuildProfile.SearchEdit,
        BetaBuildProfile.SearchButton,
        BetaBuildProfile.SellRadio,
        BetaBuildProfile.BuyRadio,
        BetaBuildProfile.PreviousPageButton,
        BetaBuildProfile.NextPageButton,
        BetaBuildProfile.OpenConsignmentButton,
        BetaBuildProfile.ExpandFunctionMenuButton,
        BetaBuildProfile.BackToShopListButton
    };

    private readonly ConsignmentReader _reader;

    public ConsignmentNavigator(ConsignmentReader reader)
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
        NativeMethods.SetProcessDPIAware();
    }

    public async Task EnsureConsignmentOpenAsync(ProcessMemoryReader reader, IntPtr hwnd, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var identity = reader.ReadIdentity();
        if (_reader.TryFindOpenConsignmentDialog(reader, identity).DialogAddress != 0) return;
        EnsureForeground(hwnd, true);
        await ConsignmentOpeningFlow.ExecuteAsync(ReadState,
            () => ClickUnique(_reader.FindFunctionMenuExpanders(reader, identity), BetaBuildProfile.ExpandFunctionMenuButton, "Função"),
            () => ClickUnique(_reader.FindOpenConsignmentMenus(reader, identity), BetaBuildProfile.OpenConsignmentButton, "Loja de Consignação"),
            WaitForStateAsync, cancellationToken).ConfigureAwait(false);

        ConsignmentOpeningState ReadState()
        {
            EnsureForeground(hwnd, true);
            if (reader.ReadIdentity() != identity)
                throw new InvalidOperationException("Personagem mudou durante a abertura da consignação.");
            if (_reader.TryFindOpenConsignmentDialog(reader, identity).DialogAddress != 0)
                return ConsignmentOpeningState.ConsignmentOpen;
            var menus = _reader.FindOpenConsignmentMenus(reader, identity);
            if (menus.Count > 1) throw new InvalidOperationException("Menu Loja de Consignação ambíguo.");
            return menus.Count == 1 ? ConsignmentOpeningState.FunctionMenuExpanded : ConsignmentOpeningState.FunctionMenuCollapsed;
        }
        void ClickUnique(IReadOnlyList<ulong> candidates, string control, string label)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (candidates.Count != 1)
                throw new InvalidOperationException($"O botão {label} não está visível/habilitado ou está ambíguo no cliente selecionado.");
            ClickControl(reader, hwnd, identity, candidates[0], control, true);
        }
        async Task WaitForStateAsync(ConsignmentOpeningState expected, CancellationToken ct)
        {
            var deadline = Environment.TickCount64 + 8000;
            while (Environment.TickCount64 < deadline)
            {
                await Task.Delay(150, ct).ConfigureAwait(false);
                var state = ReadState();
                if (state == expected || state == ConsignmentOpeningState.ConsignmentOpen) return;
            }
            var step = expected == ConsignmentOpeningState.FunctionMenuExpanded ? "Expansão do menu Função" : "Abertura da consignação";
            throw new TimeoutException($"{step} incerta; nenhum clique foi reenviado.");
        }
    }

    private async Task<ulong> ReturnToShopListAsync(ProcessMemoryReader reader, IntPtr hwnd, ClientIdentity identity,
        ulong itemDialog, CancellationToken cancellationToken, bool requireForeground)
    {
        ClickControl(reader, hwnd, identity, itemDialog, BetaBuildProfile.BackToShopListButton, requireForeground);
        var deadline = Environment.TickCount64 + 8000;
        while (Environment.TickCount64 < deadline)
        {
            await Task.Delay(150, cancellationToken).ConfigureAwait(false);
            EnsureForeground(hwnd, requireForeground);
            if (reader.ReadIdentity() != identity)
                throw new InvalidOperationException("Personagem mudou ao voltar à Lista de Lojas.");
            var list = _reader.TryFindOpenShopListDialog(reader, identity);
            if (list != 0 && _reader.TryFindOpenShopDialog(reader, identity) == 0) return list;
        }
        throw new TimeoutException("Retorno à Lista de Lojas incerto; nenhum clique foi reenviado.");
    }

    public async Task SwitchToSellTabAsync(
        ProcessMemoryReader reader,
        IntPtr hwnd,
        ClientIdentity identity,
        ulong dialog,
        bool isShopList,
        CancellationToken cancellationToken)
        => await SwitchToTabAsync(reader, hwnd, identity, dialog, isShopList, cancellationToken, "vendendo").ConfigureAwait(false);

    private async Task SwitchToTabAsync(ProcessMemoryReader reader, IntPtr hwnd, ClientIdentity identity,
        ulong dialog, bool isShopList, CancellationToken cancellationToken, string side, bool requireForeground = false)
    {
        var selling = side == "vendendo";
        var sellCtrl = _reader.GetControl(reader, dialog, BetaBuildProfile.SellRadio);
        var buyCtrl = _reader.GetControl(reader, dialog, BetaBuildProfile.BuyRadio);
        var sellChecked = reader.ReadU8(sellCtrl + BetaBuildProfile.RadioCheckedOffset);
        var buyChecked = reader.ReadU8(buyCtrl + BetaBuildProfile.RadioCheckedOffset);

        if (sellChecked == (selling ? 1 : 0) && buyChecked == (selling ? 0 : 1))
            return;

        ClickControl(reader, hwnd, identity, dialog, selling ? BetaBuildProfile.SellRadio : BetaBuildProfile.BuyRadio, requireForeground);

        var deadline = Environment.TickCount64 + 8000;
        while (Environment.TickCount64 < deadline)
        {
            await Task.Delay(250, cancellationToken).ConfigureAwait(false);
            EnsureForeground(hwnd, requireForeground);
            if (reader.ReadIdentity() != identity)
                throw new InvalidOperationException("Identidade do personagem mudou ao alternar aba.");

            var currentDialog = isShopList
                ? _reader.TryFindOpenShopListDialog(reader, identity)
                : _reader.TryFindOpenShopDialog(reader, identity);
            if (currentDialog != dialog)
                throw new InvalidOperationException("Janela de pesquisa foi fechada durante a operação.");

            var currentSell = reader.ReadU8(_reader.GetControl(reader, dialog, BetaBuildProfile.SellRadio) + BetaBuildProfile.RadioCheckedOffset);
            var currentBuy = reader.ReadU8(_reader.GetControl(reader, dialog, BetaBuildProfile.BuyRadio) + BetaBuildProfile.RadioCheckedOffset);
            var buttonReady = isShopList || _reader.ReadControlText(reader, dialog, BetaBuildProfile.ActionButton) == (selling ? "Comprar" : "Vender");

            if (currentSell == (selling ? 1 : 0) && currentBuy == (selling ? 0 : 1) && buttonReady)
                return;
        }

        throw new TimeoutException($"Resultado da mudança para a aba {side} incerto; sem reenvio automático.");
    }

    public async Task<MarketSnapshot> SearchSellOffersAsync(
        ProcessMemoryReader reader,
        IntPtr hwnd,
        MaterialDefinition material,
        CancellationToken cancellationToken)
        => await SearchOffersAsync(reader, hwnd, material, cancellationToken, "vendendo").ConfigureAwait(false);

    public async Task<MarketSnapshot> SearchOffersAsync(ProcessMemoryReader reader, IntPtr hwnd,
        MaterialDefinition material, CancellationToken cancellationToken, string side, bool requireForeground = false)
    {
        if (side is not ("vendendo" or "comprando")) throw new ArgumentException("Aba inválida.", nameof(side));
        EnsureForeground(hwnd, requireForeground);
        var searchQuery = material.SearchQuery;
        var expectedItemName = material.ExpectedOfferName;
        if (string.IsNullOrWhiteSpace(searchQuery) || searchQuery.Length > 80)
            throw new ArgumentException("Texto de pesquisa inválido.", nameof(searchQuery));

        var identity = reader.ReadIdentity();
        var (searchDialog, isShopList) = _reader.TryFindOpenConsignmentDialog(reader, identity);
        if (searchDialog == 0)
            throw new InvalidOperationException("A janela de consignação (Lista de Lojas ou pesquisa de itens) não está aberta.");

        // A tela de resultados pode bloquear as abas; voltar permite escolher o outro lado normalmente.
        var desiredRadio = _reader.GetControl(reader, searchDialog,
            side == "vendendo" ? BetaBuildProfile.SellRadio : BetaBuildProfile.BuyRadio);
        if (!isShopList && reader.ReadU8(desiredRadio + BetaBuildProfile.RadioCheckedOffset) == 0 &&
            reader.ReadU8(desiredRadio + BetaBuildProfile.ControlEnabledOffset) == 0)
        {
            searchDialog = await ReturnToShopListAsync(reader, hwnd, identity, searchDialog, cancellationToken, requireForeground).ConfigureAwait(false);
            isShopList = true;
        }

        await SwitchToTabAsync(reader, hwnd, identity, searchDialog, isShopList, cancellationToken, side, requireForeground).ConfigureAwait(false);

        var currentQuery = _reader.ReadControlText(reader, searchDialog, BetaBuildProfile.SearchEdit);
        if (!string.Equals(currentQuery, searchQuery, StringComparison.Ordinal))
        {
            if (currentQuery.Length > 128)
                throw new InvalidOperationException("Texto de pesquisa anterior excede o limite de limpeza.");

            ClickControl(reader, hwnd, identity, searchDialog, BetaBuildProfile.SearchEdit, requireForeground);

            SendMessage(reader, hwnd, identity, NativeMethods.WmKeyDown, NativeMethods.VkEnd, 0, requireForeground);
            SendMessage(reader, hwnd, identity, NativeMethods.WmKeyUp, NativeMethods.VkEnd, 0, requireForeground);

            for (var i = 0; i < currentQuery.Length; i++)
                SendMessage(reader, hwnd, identity, NativeMethods.WmChar, NativeMethods.VkBackspace, 0, requireForeground);

            if (_reader.ReadControlText(reader, searchDialog, BetaBuildProfile.SearchEdit).Length != 0)
                throw new InvalidOperationException("Campo de pesquisa não ficou vazio; operação interrompida.");

            foreach (var ch in searchQuery)
                SendMessage(reader, hwnd, identity, NativeMethods.WmChar, ch, 0, requireForeground);

            var actual = _reader.ReadControlText(reader, searchDialog, BetaBuildProfile.SearchEdit);
            if (!string.Equals(actual, searchQuery, StringComparison.Ordinal))
                throw new InvalidOperationException($"Texto recebido diferente do solicitado: '{actual}'.");

        }
        // Cada cotação solicita atualização, mesmo se o texto pesquisado já for o mesmo.
        ClickControl(reader, hwnd, identity, searchDialog, BetaBuildProfile.SearchButton, requireForeground);

        var dialog = isShopList
            ? await WaitForItemListDialogAsync().ConfigureAwait(false)
            : searchDialog;

        var current = await WaitForPageAsync(null).ConfigureAwait(false);

        // A consulta pode já estar numa página intermediária. Voltar evita perder ofertas.
        while (current.Paging.PageIndex > 0)
        {
            var previous = current.Paging.PageIndex - 1;
            ClickControl(reader, hwnd, identity, dialog, BetaBuildProfile.PreviousPageButton, requireForeground);
            current = await WaitForPageAsync(previous).ConfigureAwait(false);
        }

        var totalPages = Math.Max(1, current.Paging.PageCount);
        var pages = new List<MarketSnapshot>();
        for (var index = 0; index < totalPages; index++)
        {
            if (current.Paging.PageIndex != index || Math.Max(1, current.Paging.PageCount) != totalPages)
                throw new InvalidOperationException("A lista de páginas mudou durante a consulta; cotação não publicada.");
            pages.Add(current.Snapshot);
            if (index + 1 == totalPages) break;
            ClickControl(reader, hwnd, identity, dialog, BetaBuildProfile.NextPageButton, requireForeground);
            current = await WaitForPageAsync(index + 1).ConfigureAwait(false);
        }
        return MarketOfferCollector.Combine(material, pages, side);

        async Task<ulong> WaitForItemListDialogAsync()
        {
            var deadline = Environment.TickCount64 + 8000;
            while (Environment.TickCount64 < deadline)
            {
                await Task.Delay(150, cancellationToken).ConfigureAwait(false);
                EnsureForeground(hwnd, requireForeground);
                if (reader.ReadIdentity() != identity)
                    throw new InvalidOperationException("Cliente mudou ao aguardar resultados da pesquisa.");

                var itemList = _reader.TryFindOpenShopDialog(reader, identity);
                if (itemList != 0)
                    return itemList;
            }
            throw new TimeoutException($"A lista de ofertas de '{expectedItemName}' não abriu após pesquisar na Lista de Lojas.");
        }

        async Task<ConsignmentPageData> WaitForPageAsync(int? expectedPage)
        {
            var deadline = Environment.TickCount64 + 8000;
            Exception? lastReadError = null;
            while (Environment.TickCount64 < deadline)
            {
                await Task.Delay(150, cancellationToken).ConfigureAwait(false);
                EnsureForeground(hwnd, requireForeground);
                if (reader.ReadIdentity() != identity || _reader.TryFindOpenShopDialog(reader, identity) != dialog)
                    throw new InvalidOperationException("Cliente ou janela mudou durante a paginação.");
                try
                {
                    // Ler todos os nomes da página; filtrar exatos só depois de percorrer a pesquisa.
                    var page = await _reader.CaptureStablePageAsync(reader, null, cancellationToken).ConfigureAwait(false);
                    var searchNotice = _reader.ReadControlText(reader, dialog, "Lbl_Search");
                    if (page.Side == side && page.SearchText == searchQuery &&
                        string.IsNullOrWhiteSpace(searchNotice) &&
                        (!expectedPage.HasValue || page.Paging.PageIndex == expectedPage.Value))
                        return page;
                    lastReadError = new InvalidOperationException(
                        $"Página {page.Paging.PageIndex + 1}; nomes recebidos: " +
                        string.Join(", ", page.Snapshot.Offers.Select(o => o.ItemName).Distinct()));
                }
                catch (SnapshotPendingException ex) { lastReadError = ex; }
                catch (InvalidDataException ex) { lastReadError = ex; }
            }
            throw new TimeoutException($"Não foi possível confirmar a página de '{expectedItemName}' no prazo. " +
                $"Nenhum clique foi reenviado. Última leitura: {lastReadError?.Message}", lastReadError);
        }
    }

    private void ClickControl(
        ProcessMemoryReader reader,
        IntPtr hwnd,
        ClientIdentity identity,
        ulong dialog,
        string controlName,
        bool requireForeground = false)
    {
        if (!AllowedClickControls.Contains(controlName))
            throw new InvalidOperationException($"Controle fora do escopo permitido: {controlName}");

        var (clientWidth, clientHeight, minimized) = reader.GetWindowClientInfo(hwnd);
        if (minimized)
            throw new InvalidOperationException("A janela do jogo está minimizada.");

        if (controlName == BetaBuildProfile.OpenConsignmentButton || controlName == BetaBuildProfile.ExpandFunctionMenuButton)
        {
            if (_reader.TryFindOpenConsignmentDialog(reader, identity).DialogAddress != 0)
                throw new SnapshotPendingException("Consignação foi aberta antes do clique; operação interrompida sem alternar.");
            if (controlName == BetaBuildProfile.ExpandFunctionMenuButton && _reader.FindOpenConsignmentMenus(reader, identity).Count != 0)
                throw new SnapshotPendingException("Função já foi expandida antes do clique; operação interrompida sem recolher o menu.");
            var candidates = controlName == BetaBuildProfile.ExpandFunctionMenuButton
                ? _reader.FindFunctionMenuExpanders(reader, identity) : _reader.FindOpenConsignmentMenus(reader, identity);
            if (candidates.Count != 1 || !candidates.Contains(dialog))
                throw new InvalidOperationException("Menu mudou antes do clique de abertura.");
        }
        else
        {
            var (activeDialog, _) = _reader.TryFindOpenConsignmentDialog(reader, identity);
            if (activeDialog != dialog &&
                _reader.TryFindOpenShopListDialog(reader, identity) != dialog &&
                _reader.TryFindOpenShopDialog(reader, identity) != dialog)
                throw new InvalidOperationException("A janela de pesquisa de itens mudou ou foi fechada.");
            if (controlName == BetaBuildProfile.BackToShopListButton && _reader.TryFindOpenShopDialog(reader, identity) != dialog)
                throw new InvalidOperationException("Botão Voltar fora da janela de resultados.");
        }

        var ctrl = _reader.GetControl(reader, dialog, controlName);
        if (reader.ReadU8(ctrl + BetaBuildProfile.ControlEnabledOffset) == 0)
            throw new InvalidOperationException($"Controle '{controlName}' indisponível no jogo.");

        var x = reader.ReadI32(dialog + BetaBuildProfile.DialogPosXOffset) + reader.ReadI32(ctrl + BetaBuildProfile.ControlXOffset);
        var y = reader.ReadI32(dialog + BetaBuildProfile.DialogPosYOffset) + reader.ReadI32(ctrl + BetaBuildProfile.ControlYOffset);
        var width = reader.ReadI32(ctrl + BetaBuildProfile.ControlWidthOffset);
        var height = reader.ReadI32(ctrl + BetaBuildProfile.ControlHeightOffset);

        if (width < 1 || width > 512 || height < 1 || height > 128 ||
            x < 0 || x + width > clientWidth || y < 0 || y + height > clientHeight)
        {
            throw new InvalidOperationException($"Geometria inválida para o controle '{controlName}'.");
        }

        var cx = x + width / 2;
        var cy = y + height / 2;
        var lParam = (nint)((cy << 16) | (cx & 0xFFFF));

        var pressed = false;
        try
        {
            SendMessage(reader, hwnd, identity, NativeMethods.WmMouseMove, 0, lParam, requireForeground);
            SendMessage(reader, hwnd, identity, NativeMethods.WmLButtonDown, NativeMethods.MkLButton, lParam, requireForeground);
            pressed = true;
            SendMessage(reader, hwnd, identity, NativeMethods.WmLButtonUp, 0, lParam, requireForeground);
            pressed = false;
        }
        finally
        {
            if (pressed)
                SendMessage(reader, hwnd, identity, NativeMethods.WmLButtonUp, 0, lParam);
        }
    }

    private static void SendMessage(
        ProcessMemoryReader reader,
        IntPtr hwnd,
        ClientIdentity identity,
        uint message,
        nuint wParam,
        nint lParam,
        bool requireForeground = false)
    {
        EnsureForeground(hwnd, requireForeground);
        if (reader.ReadIdentity() != identity)
            throw new InvalidOperationException("Identidade do cliente mudou antes de enviar entrada.");

        var result = NativeMethods.SendMessageTimeoutW(
            hwnd,
            message,
            wParam,
            lParam,
            NativeMethods.SmtoAbortIfHung,
            2000,
            out _);

        if (result == IntPtr.Zero)
            throw new Win32Exception(Marshal.GetLastWin32Error(), $"Falha ao enviar mensagem 0x{message:X} à janela do jogo.");

        Thread.Sleep(25);
    }

    private static void EnsureForeground(IntPtr hwnd, bool required)
    {
        if (required && NativeMethods.GetForegroundWindow() != hwnd)
            throw new InvalidOperationException("O jogo perdeu o foco. Consulta interrompida; calcule novamente quando estiver pronto.");
    }
}
