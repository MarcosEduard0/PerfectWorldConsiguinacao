using CotacaoForja.Core.Models;

namespace CotacaoForja.Core.Catalog;

public interface IRecipeCatalog
{
    IReadOnlyList<EquipmentDefinition> Equipments { get; }
    IReadOnlyList<CategoryDefinition> Categories { get; }

    MaterialDefinition GetMaterial(string materialId);
    CategoryDefinition GetCategory(string categoryId);
    EquipmentDefinition GetEquipment(string equipmentId);
    int GetRequiredQuantity(string categoryId, string equipmentId, string materialId);
    long GetCraftingFee(string categoryId, string equipmentId);
}
