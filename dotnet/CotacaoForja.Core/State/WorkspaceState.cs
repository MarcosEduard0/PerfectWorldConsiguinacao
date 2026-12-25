using CotacaoForja.Core.Models;

namespace CotacaoForja.Core.State;

public sealed class CategoryState
{
    public const string SummaryViewId = "__summary__";

    public HashSet<string> SelectedEquipmentIds { get; } = new(StringComparer.OrdinalIgnoreCase);

    public string? ActiveViewId { get; set; }

    private readonly Dictionary<(string EquipmentId, string MaterialId), int> _ownedQuantities = new();

    public CategoryQuoteResult? LastQuote { get; set; }
    public Dictionary<string, int> SharedOwned { get; } = new(StringComparer.OrdinalIgnoreCase);

    public int GetOwned(string equipmentId, string materialId) =>
        _ownedQuantities.TryGetValue(Normalize(equipmentId, materialId), out var qty) ? qty : 0;

    public void SetOwned(string equipmentId, string materialId, int quantity) =>
        _ownedQuantities[Normalize(equipmentId, materialId)] = Math.Max(0, quantity);

    public IReadOnlyDictionary<(string EquipmentId, string MaterialId), int> GetOwnedSnapshot() =>
        new Dictionary<(string, string), int>(_ownedQuantities);

    private static (string, string) Normalize(string equipmentId, string materialId) =>
        (equipmentId.ToLowerInvariant(), materialId.ToLowerInvariant());
}

public sealed class WorkspaceState
{
    private readonly Dictionary<string, CategoryState> _categories = new(StringComparer.OrdinalIgnoreCase);

    public string ActiveCategoryId { get; set; } = string.Empty;

    public CategoryState GetCategoryState(string categoryId)
    {
        if (!_categories.TryGetValue(categoryId, out var state))
        {
            state = new CategoryState();
            _categories[categoryId] = state;
        }
        return state;
    }
}
