namespace CotacaoForja.Core.Models;

public sealed record EquipmentDefinition(
    string Id,
    string Name,
    string IconKey,
    int Order);

public sealed record MaterialDefinition(
    string Id,
    string Name,
    string SearchQuery,
    string ExpectedOfferName,
    string IconKey,
    IReadOnlyList<MaterialConversion>? Conversions = null);

// Quantidade inteira deste item de origem necessária para produzir 1 material da receita.
public sealed record MaterialConversion(string ExpectedOfferName, int UnitsPerMaterial);

public sealed record RecipeLine(
    string MaterialId,
    int Quantity);

public sealed record EquipmentRecipe(
    string EquipmentId,
    long CraftingFeeCoins,
    IReadOnlyList<RecipeLine> Materials);

public sealed record CategoryDefinition(
    string Id,
    string Name,
    int Order,
    bool IsDataConfirmed,
    string? DataNote,
    IReadOnlyList<string> MaterialIds,
    IReadOnlyList<EquipmentRecipe> EquipmentRecipes,
    IReadOnlyDictionary<string, int>? EquipmentItemIds = null);

public sealed record RecipeCatalogDocument(
    int SchemaVersion,
    IReadOnlyList<EquipmentDefinition> Equipments,
    IReadOnlyList<MaterialDefinition> Materials,
    IReadOnlyList<CategoryDefinition> Categories);
