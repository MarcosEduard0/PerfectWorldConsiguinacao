using System.Text.RegularExpressions;
using CotacaoForja.Core.Models;

namespace CotacaoForja.GameClient;

public sealed class SnapshotPendingException : Exception
{
    public SnapshotPendingException(string message) : base(message) { }
}

public sealed record ConsignmentPageData(
    ClientIdentity Identity,
    ulong DialogAddress,
    string Side,
    string SearchText,
    string ActionButtonLabel,
    MarketSnapshot Snapshot,
    PagingState Paging);

public sealed record PagingState(ulong ManagerAddress, int PageIndex, int PageCount);

public sealed partial class ConsignmentReader
{
    [GeneratedRegex(@"^(?:[0-9]{1,3}(?:,[0-9]{3})*|[0-9]+)$")]
    private static partial Regex PriceRegex();

    public ulong LookupTable(
        ProcessMemoryReader reader,
        ulong tableAddress,
        string name,
        int keyOffset,
        int valueOffset)
    {
        var buckets = reader.ReadU64(tableAddress + 0x10);
        var capacity = reader.ReadU64(tableAddress + 0x28);
        if (capacity < 1 || capacity > 100000)
            throw new InvalidDataException($"Tabela AUI inválida: 0x{tableAddress:X}/{capacity}");

        uint hash = 0;
        foreach (var ch in name)
            hash = unchecked(hash * 31u + ch);

        var entry = reader.ReadU64(buckets + (hash % capacity) * 8);
        var seen = new HashSet<ulong>();

        while (entry != 0)
        {
            if (!seen.Add(entry) || seen.Count >= 256)
                throw new InvalidDataException("Ciclo ou limite excedido na tabela AUI.");

            var keyPtr = reader.ReadU64(entry + (ulong)keyOffset);
            if (keyPtr != 0 && reader.ReadString(keyPtr, wide: false, maxChars: 128) == name)
            {
                var value = reader.ReadU64(entry + (ulong)valueOffset);
                if (value != reader.ReadU64(entry + (ulong)valueOffset))
                    throw new SnapshotPendingException($"Tabela AUI mudou durante leitura: {name}");
                return value;
            }

            entry = reader.ReadU64(entry);
        }

        throw new KeyNotFoundException($"Objeto AUI não encontrado: {name}");
    }

    public ulong TryFindOpenShopDialog(ProcessMemoryReader reader, ClientIdentity identity) =>
        TryFindOpenDialog(reader, identity, BetaBuildProfile.ShopDialogName, BetaBuildProfile.ShopDialogVTableRva);

    public ulong TryFindOpenShopListDialog(ProcessMemoryReader reader, ClientIdentity identity) =>
        TryFindOpenDialog(reader, identity, BetaBuildProfile.ShopListDialogName, BetaBuildProfile.ShopListDialogVTableRva);

    public (ulong DialogAddress, bool IsShopList) TryFindOpenConsignmentDialog(ProcessMemoryReader reader, ClientIdentity identity)
    {
        var itemList = TryFindOpenShopDialog(reader, identity);
        if (itemList != 0)
            return (itemList, false);

        var shopList = TryFindOpenShopListDialog(reader, identity);
        if (shopList != 0)
            return (shopList, true);

        return (0, false);
    }

    public IReadOnlyList<ulong> FindOpenConsignmentMenus(ProcessMemoryReader reader, ClientIdentity identity)
        => FindVisibleMenuControls(reader, identity, BetaBuildProfile.MainMenuDialogNames,
            BetaBuildProfile.MainMenuDialogVTableRva, BetaBuildProfile.OpenConsignmentButton);

    public IReadOnlyList<ulong> FindFunctionMenuExpanders(ProcessMemoryReader reader, ClientIdentity identity)
        => FindVisibleMenuControls(reader, identity, BetaBuildProfile.FunctionMenuRootNames,
            BetaBuildProfile.FunctionMenuRootVTableRva, BetaBuildProfile.ExpandFunctionMenuButton);

    private IReadOnlyList<ulong> FindVisibleMenuControls(ProcessMemoryReader reader, ClientIdentity identity,
        IEnumerable<string> names, ulong expectedVTableRva, string controlName)
    {
        var menus = new List<ulong>();
        foreach (var name in names)
        {
            var dialog = TryFindOpenDialog(reader, identity, name, expectedVTableRva);
            if (dialog == 0) continue;
            if (reader.ReadString(reader.ReadU64(dialog + BetaBuildProfile.DialogNamePtrOffset), maxChars: 128) != name)
                throw new SnapshotPendingException("Nome do menu mudou durante a leitura.");
            var button = GetControl(reader, dialog, controlName);
            if (reader.ReadU64(button) != reader.BaseAddress + BetaBuildProfile.StillImageButtonVTableRva)
                throw new InvalidDataException($"Tipo do botão {controlName} não confirmado.");
            if (reader.ReadU8(button + BetaBuildProfile.ControlEnabledOffset) != 0) menus.Add(dialog);
        }
        return menus;
    }

    private ulong TryFindOpenDialog(
        ProcessMemoryReader reader,
        ClientIdentity identity,
        string dialogName,
        ulong expectedVTableRva)
    {
        try
        {
            var dialog = LookupTable(
                reader,
                identity.UiAddress + BetaBuildProfile.UiDialogTableOffset,
                dialogName,
                BetaBuildProfile.DialogTableKeyOffset,
                BetaBuildProfile.DialogTableValueOffset);

            if (reader.ReadU64(dialog) != reader.BaseAddress + expectedVTableRva)
                return 0;

            return reader.ReadU8(dialog + BetaBuildProfile.DialogVisibleOffset) != 0 ? dialog : 0;
        }
        catch (KeyNotFoundException)
        {
            return 0;
        }
    }

    public ulong GetControl(ProcessMemoryReader reader, ulong dialog, string name)
    {
        var address = LookupTable(
            reader,
            dialog + BetaBuildProfile.DialogControlTableOffset,
            name,
            BetaBuildProfile.ControlTableKeyOffset,
            BetaBuildProfile.ControlTableValueOffset);

        var parent = reader.ReadU64(address + BetaBuildProfile.ControlParentOffset);
        var controlName = reader.ReadString(reader.ReadU64(address + BetaBuildProfile.ControlNamePtrOffset));
        if (parent != dialog || controlName != name)
            throw new SnapshotPendingException($"Nome ou pai do controle mudou: {name}");

        return address;
    }

    public string ReadControlText(ProcessMemoryReader reader, ulong dialog, string name)
    {
        var control = GetControl(reader, dialog, name);
        var ptr = reader.ReadU64(control + BetaBuildProfile.ControlTextPtrOffset);
        var value = ptr != 0 ? reader.ReadString(ptr, wide: true, maxChars: 256) : string.Empty;
        var latestPtr = reader.ReadU64(control + BetaBuildProfile.ControlTextPtrOffset);
        if (ptr != latestPtr)
        {
            var current = latestPtr != 0 ? reader.ReadString(latestPtr, wide: true, maxChars: 256) : string.Empty;
            if (current != value)
                throw new SnapshotPendingException($"Texto do controle mudou durante leitura: {name}");
        }
        return value;
    }

    public PagingState ReadPagingState(ProcessMemoryReader reader, ClientIdentity identity)
    {
        var manager = reader.ReadU64(identity.HostAddress + BetaBuildProfile.HostShopManagerOffset);
        var index = reader.ReadI32(manager + BetaBuildProfile.ShopPageIndexOffset);
        var count = reader.ReadI32(manager + BetaBuildProfile.ShopPageCountOffset);
        if (count < 0 || count > 1000 || index < 0 || index >= Math.Max(1, count))
            throw new SnapshotPendingException($"Paginação em atualização: índice {index}, páginas {count}.");
        if (manager != reader.ReadU64(identity.HostAddress + BetaBuildProfile.HostShopManagerOffset) ||
            index != reader.ReadI32(manager + BetaBuildProfile.ShopPageIndexOffset) ||
            count != reader.ReadI32(manager + BetaBuildProfile.ShopPageCountOffset))
            throw new SnapshotPendingException("Paginação mudou durante leitura.");
        return new(manager, index, count);
    }

    public ConsignmentPageData ReadPage(ProcessMemoryReader reader, string? expectedItemName)
    {
        var identity = reader.ReadIdentity();
        var dialog = TryFindOpenShopDialog(reader, identity);
        if (dialog == 0)
            throw new InvalidOperationException("A janela de pesquisa de itens (consignação) não está aberta.");
        var paging = ReadPagingState(reader, identity);

        var offers = new List<MarketOffer>();
        for (var index = 1; index <= BetaBuildProfile.SlotsPerPage; index++)
        {
            var item = ReadControlText(reader, dialog, $"Lbl_Name{index}");
            var money = ReadControlText(reader, dialog, $"Lbl_Money{index}");
            var quantity = ReadControlText(reader, dialog, $"Img_{index}");

            if (string.IsNullOrEmpty(item) && string.IsNullOrEmpty(money))
                continue;

            if (string.IsNullOrEmpty(item) != string.IsNullOrEmpty(money))
                throw new SnapshotPendingException($"Linha {index} em atualização.");

            if (expectedItemName is not null && !string.Equals(item, expectedItemName, StringComparison.Ordinal))
                throw new InvalidOperationException($"Outro item encontrado na pesquisa: '{item}' (esperado: '{expectedItemName}').");

            if (!PriceRegex().IsMatch(money))
                throw new InvalidDataException($"Preço não reconhecido: '{money}'");

            int? quantityShown = null;
            if (!string.IsNullOrEmpty(quantity))
            {
                if (!quantity.All(char.IsAsciiDigit) || !int.TryParse(quantity, out var parsedQty))
                    throw new InvalidDataException($"Quantidade não reconhecida: '{quantity}'");
                quantityShown = parsedQty;
            }

            var coins = long.Parse(money.Replace(",", string.Empty));
            offers.Add(new MarketOffer(index, item, coins, money, quantity, quantityShown, PageIndex: paging.PageIndex));
        }

        var sellChecked = reader.ReadU8(GetControl(reader, dialog, BetaBuildProfile.SellRadio) + BetaBuildProfile.RadioCheckedOffset);
        var buyChecked = reader.ReadU8(GetControl(reader, dialog, BetaBuildProfile.BuyRadio) + BetaBuildProfile.RadioCheckedOffset);

        string side;
        string expectedButtonLabel;
        if (sellChecked == 1 && buyChecked == 0)
        {
            side = "vendendo";
            expectedButtonLabel = "Comprar";
        }
        else if (sellChecked == 0 && buyChecked == 1)
        {
            side = "comprando";
            expectedButtonLabel = "Vender";
        }
        else
        {
            throw new SnapshotPendingException($"Seleção de abas indefinida (Sell={sellChecked}, Buy={buyChecked}).");
        }

        var buttonLabel = ReadControlText(reader, dialog, BetaBuildProfile.ActionButton);
        if (buttonLabel != expectedButtonLabel)
            throw new SnapshotPendingException("Aba e texto do botão de ação ainda não estão coerentes.");

        var searchText = ReadControlText(reader, dialog, BetaBuildProfile.SearchEdit);

        if (reader.ReadIdentity() != identity || TryFindOpenShopDialog(reader, identity) != dialog ||
            ReadPagingState(reader, identity) != paging)
            throw new SnapshotPendingException("Identidade ou diálogo mudou durante captura.");

        var snapshot = new MarketSnapshot(
            searchText,
            expectedItemName ?? string.Empty,
            side,
            DateTimeOffset.UtcNow,
            offers,
            $"Página {paging.PageIndex + 1} de {Math.Max(1, paging.PageCount)}; captura individual.");

        return new ConsignmentPageData(identity, dialog, side, searchText, buttonLabel, snapshot, paging);
    }

    public async Task<ConsignmentPageData> CaptureStablePageAsync(
        ProcessMemoryReader reader,
        string? expectedItemName,
        CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 4; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var first = ReadPage(reader, expectedItemName);
                await Task.Delay(150, cancellationToken).ConfigureAwait(false);
                var second = ReadPage(reader, expectedItemName);

                if (first.Identity == second.Identity && first.DialogAddress == second.DialogAddress &&
                    first.Paging == second.Paging && first.Side == second.Side &&
                    first.SearchText == second.SearchText &&
                    first.Snapshot.Offers.SequenceEqual(second.Snapshot.Offers))
                {
                    return second;
                }
            }
            catch (SnapshotPendingException)
            {
                // Atualização transitória da interface; apenas observar novamente.
            }

            await Task.Delay(100, cancellationToken).ConfigureAwait(false);
        }

        throw new SnapshotPendingException("Página mudou durante captura; nenhum resultado publicado.");
    }
}
