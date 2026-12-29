namespace CotacaoForja.Core.Models;

public enum QuoteMode
{
    LowestPrice,
    TotalSelling
}

public enum QuoteStatus
{
    None,
    Complete,
    Incomplete,
    NoMissingMaterials
}

public sealed record MaterialAllocation(
    string MaterialId,
    string MaterialName,
    int Needed,
    int Owned,
    int Missing,
    int PurchasedUnits,
    int UnfulfilledUnits,
    long CostCoins,
    bool HasUnconfirmedOfferQuantities,
    IReadOnlyList<MaterialPurchase>? Purchases = null,
    string? PriceSourceSide = null);

public sealed record MaterialPurchase(
    string ItemName,
    int UnitsPerMaterial,
    int SourceUnitsPurchased,
    int MaterialUnitsProduced,
    long CostCoins);

public sealed record EquipmentQuote(
    string EquipmentId,
    string EquipmentName,
    long MaterialCostCoins,
    long CraftingFeeCoins,
    long TotalCostCoins,
    QuoteStatus Status,
    IReadOnlyList<MaterialAllocation> Allocations,
    IReadOnlyList<string> Warnings);

public sealed record CategoryQuoteResult(
    string CategoryId,
    DateTimeOffset CalculatedUtc,
    long TotalCostCoins,
    QuoteStatus Status,
    IReadOnlyDictionary<string, EquipmentQuote> EquipmentQuotes,
    IReadOnlyList<string> Warnings,
    QuoteMode Mode = QuoteMode.TotalSelling);

public sealed record QuoteProgress(
    int CompletedSteps,
    int TotalSteps,
    string Message)
{
    public double Fraction => TotalSteps <= 0 ? 0 : Math.Clamp((double)CompletedSteps / TotalSteps, 0, 1);
}
