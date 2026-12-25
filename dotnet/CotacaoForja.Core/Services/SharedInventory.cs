using CotacaoForja.Core.Catalog;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.State;

namespace CotacaoForja.Core.Services;

public static class SharedInventory
{
    public static CategoryState Allocate(IRecipeCatalog catalog, CategoryDefinition category,
        IReadOnlySet<string> selected, IReadOnlyDictionary<string, int> owned)
    {
        var result = new CategoryState();
        foreach (var materialId in category.MaterialIds)
        {
            var remaining = Math.Max(0, owned.GetValueOrDefault(materialId));
            foreach (var equipment in catalog.Equipments.Where(e => selected.Contains(e.Id)))
            {
                var take = Math.Min(remaining, catalog.GetRequiredQuantity(category.Id, equipment.Id, materialId));
                result.SetOwned(equipment.Id, materialId, take);
                remaining -= take;
            }
        }
        return result;
    }
}
