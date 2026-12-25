using System.Text.Json;
using CotacaoForja.Core.Models;

namespace CotacaoForja.Core.Catalog;

public sealed class JsonRecipeCatalog : IRecipeCatalog
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    private readonly Dictionary<string, EquipmentDefinition> _equipmentsById;
    private readonly Dictionary<string, MaterialDefinition> _materialsById;
    private readonly Dictionary<string, CategoryDefinition> _categoriesById;
    private readonly Dictionary<(string CategoryId, string EquipmentId), EquipmentRecipe> _recipes;

    public IReadOnlyList<EquipmentDefinition> Equipments { get; }
    public IReadOnlyList<CategoryDefinition> Categories { get; }

    public JsonRecipeCatalog(RecipeCatalogDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        if (document.Equipments.Count == 0)
            throw new InvalidDataException("O catálogo de receitas deve definir ao menos um equipamento.");
        if (document.Categories.Count == 0)
            throw new InvalidDataException("O catálogo de receitas deve definir ao menos uma categoria.");

        Equipments = document.Equipments.OrderBy(e => e.Order).ToArray();
        Categories = document.Categories.OrderBy(c => c.Order).ToArray();

        _equipmentsById = Equipments.ToDictionary(e => e.Id, StringComparer.OrdinalIgnoreCase);
        _materialsById = document.Materials.ToDictionary(m => m.Id, StringComparer.OrdinalIgnoreCase);
        _categoriesById = Categories.ToDictionary(c => c.Id, StringComparer.OrdinalIgnoreCase);
        _recipes = new();

        foreach (var material in document.Materials)
        {
            var names = new HashSet<string>(StringComparer.Ordinal) { material.ExpectedOfferName };
            foreach (var conversion in material.Conversions ?? [])
            {
                if (string.IsNullOrWhiteSpace(conversion.ExpectedOfferName) || conversion.UnitsPerMaterial < 2)
                    throw new InvalidDataException($"Conversão inválida para '{material.Id}'.");
                if (!names.Add(conversion.ExpectedOfferName))
                    throw new InvalidDataException($"Nome de oferta repetido nas conversões de '{material.Id}'.");
            }
        }

        foreach (var category in Categories)
        {
            foreach (var materialId in category.MaterialIds)
            {
                if (!_materialsById.ContainsKey(materialId))
                    throw new InvalidDataException($"Material '{materialId}' referenciado na categoria '{category.Id}' não existe.");
            }

            foreach (var recipe in category.EquipmentRecipes)
            {
                if (!_equipmentsById.ContainsKey(recipe.EquipmentId))
                    throw new InvalidDataException($"Equipamento '{recipe.EquipmentId}' referenciado na categoria '{category.Id}' não existe.");
                if (recipe.CraftingFeeCoins < 0)
                    throw new InvalidDataException($"Taxa de fabricação negativa em '{category.Id}/{recipe.EquipmentId}'.");

                foreach (var line in recipe.Materials)
                {
                    if (!_materialsById.ContainsKey(line.MaterialId))
                        throw new InvalidDataException($"Material '{line.MaterialId}' na receita '{category.Id}/{recipe.EquipmentId}' não existe.");
                    if (line.Quantity < 0)
                        throw new InvalidDataException($"Quantidade negativa para '{line.MaterialId}' em '{category.Id}/{recipe.EquipmentId}'.");
                }

                _recipes[(category.Id.ToLowerInvariant(), recipe.EquipmentId.ToLowerInvariant())] = recipe;
            }
        }
    }

    public static JsonRecipeCatalog LoadFromFile(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Arquivo de receitas não encontrado: {path}", path);

        var json = File.ReadAllText(path);
        return LoadFromJson(json);
    }

    public static JsonRecipeCatalog LoadFromJson(string json)
    {
        var document = JsonSerializer.Deserialize<RecipeCatalogDocument>(json, JsonOptions)
            ?? throw new InvalidDataException("Não foi possível desserializar o catálogo de receitas.");
        return new JsonRecipeCatalog(document);
    }

    public MaterialDefinition GetMaterial(string materialId) =>
        _materialsById.TryGetValue(materialId, out var material)
            ? material
            : throw new KeyNotFoundException($"Material não encontrado: {materialId}");

    public CategoryDefinition GetCategory(string categoryId) =>
        _categoriesById.TryGetValue(categoryId, out var category)
            ? category
            : throw new KeyNotFoundException($"Categoria não encontrada: {categoryId}");

    public EquipmentDefinition GetEquipment(string equipmentId) =>
        _equipmentsById.TryGetValue(equipmentId, out var equipment)
            ? equipment
            : throw new KeyNotFoundException($"Equipamento não encontrado: {equipmentId}");

    public int GetRequiredQuantity(string categoryId, string equipmentId, string materialId)
    {
        if (!_recipes.TryGetValue((categoryId.ToLowerInvariant(), equipmentId.ToLowerInvariant()), out var recipe))
            return 0;

        var total = 0;
        foreach (var line in recipe.Materials)
        {
            if (string.Equals(line.MaterialId, materialId, StringComparison.OrdinalIgnoreCase))
                total += line.Quantity;
        }
        return total;
    }

    public long GetCraftingFee(string categoryId, string equipmentId) =>
        _recipes.TryGetValue((categoryId.ToLowerInvariant(), equipmentId.ToLowerInvariant()), out var recipe)
            ? recipe.CraftingFeeCoins
            : 0;
}
