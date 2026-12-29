using CotacaoForja.Core.Catalog;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.State;

namespace CotacaoForja.Core.Services;

public readonly record struct InventoryTotals(int Needed, int Owned, int Missing);

public static class EquipmentInventory
{
    public static InventoryTotals Summarize(IRecipeCatalog catalog, CategoryDefinition category,
        CategoryState state, IEnumerable<string> equipmentIds, string materialId)
    {
        int needed = 0, owned = 0, missing = 0;
        foreach (var id in equipmentIds.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var required = catalog.GetRequiredQuantity(category.Id, id, materialId);
            var available = state.GetOwned(id, materialId);
            checked
            {
                needed += required;
                owned += available;
                // Sobras atribuídas a uma peça não cobrem faltas de outra.
                missing += QuoteCalculator.CalculateMissing(required, available);
            }
        }
        return new InventoryTotals(needed, owned, missing);
    }
}
