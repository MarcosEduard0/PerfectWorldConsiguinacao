namespace CotacaoForja.Core.Models;

public sealed record MarketOffer(
    int Slot,
    string ItemName,
    long UnitPriceCoins,
    string PriceText,
    string QuantityText,
    int? QuantityShown,
    int UnitsPerMaterial = 1,
    int PageIndex = 0);

public sealed record MarketSnapshot(
    string SearchText,
    string ExpectedItemName,
    string Side,
    DateTimeOffset CapturedUtc,
    IReadOnlyList<MarketOffer> Offers,
    string CoverageNote,
    int PagesRead = 1,
    bool AllPagesRead = false);

public sealed record SearchWindowStatus(
    bool IsProcessFound,
    bool IsBuildSupported,
    bool IsSearchWindowOpen,
    int? ProcessId,
    string? CharacterName,
    string Message)
{
    public static SearchWindowStatus Closed(string message) =>
        new(false, false, false, null, null, message);
}

public sealed record ClientProcessOption(
    int ProcessId,
    ulong CreationFileTime,
    string? CharacterName,
    uint PlayerId,
    bool IsBuildSupported,
    bool IsSearchWindowOpen)
{
    public string DisplayText
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(CharacterName))
                return CharacterName.Trim();
            return ProcessId > 0 ? $"PID {ProcessId}" : "Cliente";
        }
    }

    public override string ToString() => DisplayText;
}
