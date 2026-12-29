using CotacaoForja.Core.Catalog;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.State;

namespace CotacaoForja.Core.Services;

public sealed class QuoteCalculator
{
    private sealed class OfferLot
    {
        public long UnitPriceCoins { get; }
        public int RemainingUnits { get; set; }

        public OfferLot(long unitPriceCoins, int remainingUnits)
        {
            UnitPriceCoins = unitPriceCoins;
            RemainingUnits = remainingUnits;
        }
    }

    private sealed class SourcePool
    {
        public string ItemName { get; }
        public int UnitsPerMaterial { get; }
        private readonly List<OfferLot> _lots;

        public SourcePool(string itemName, int unitsPerMaterial, IEnumerable<MarketOffer> offers)
        {
            if (unitsPerMaterial < 1) throw new InvalidDataException("Conversão de oferta inválida.");
            ItemName = itemName;
            UnitsPerMaterial = unitsPerMaterial;
            _lots = offers.OrderBy(o => o.UnitPriceCoins).ThenBy(o => o.PageIndex).ThenBy(o => o.Slot)
                .Select(o => new OfferLot(o.UnitPriceCoins, o.QuantityShown!.Value)).ToList();
        }

        public bool TryGetNextUnitCost(out long cost)
        {
            cost = 0;
            var remaining = UnitsPerMaterial;
            foreach (var lot in _lots)
            {
                var take = Math.Min(remaining, lot.RemainingUnits);
                cost = checked(cost + lot.UnitPriceCoins * take);
                remaining -= take;
                if (remaining == 0) return true;
            }
            return false; // Fragmentos incompletos não produzem uma unidade fictícia.
        }

        public void TakeOneUnit()
        {
            var remaining = UnitsPerMaterial;
            foreach (var lot in _lots)
            {
                var take = Math.Min(remaining, lot.RemainingUnits);
                lot.RemainingUnits -= take;
                remaining -= take;
                if (remaining == 0) return;
            }
            throw new InvalidOperationException("Estoque mudou durante a alocação.");
        }
    }

    public static int CalculateMissing(int needed, int owned) =>
        Math.Max(0, Math.Max(0, needed) - Math.Max(0, owned));

    public IReadOnlyList<string> GetDistinctMaterialsToQuery(
        IRecipeCatalog catalog,
        CategoryDefinition category,
        IReadOnlySet<string> selectedEquipmentIds,
        CategoryState state)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(category);
        ArgumentNullException.ThrowIfNull(selectedEquipmentIds);
        ArgumentNullException.ThrowIfNull(state);

        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var materialId in category.MaterialIds)
        {
            var anyMissing = false;
            foreach (var equipment in catalog.Equipments)
            {
                if (!selectedEquipmentIds.Contains(equipment.Id))
                    continue;

                var needed = catalog.GetRequiredQuantity(category.Id, equipment.Id, materialId);
                var owned = state.GetOwned(equipment.Id, materialId);
                if (CalculateMissing(needed, owned) > 0)
                {
                    anyMissing = true;
                    break;
                }
            }

            if (anyMissing && seen.Add(materialId))
                result.Add(materialId);
        }

        return result;
    }

    public CategoryQuoteResult Calculate(
        IRecipeCatalog catalog,
        CategoryDefinition category,
        IReadOnlySet<string> selectedEquipmentIds,
        CategoryState state,
        IReadOnlyDictionary<string, MarketSnapshot> snapshotsByMaterialId,
        DateTimeOffset? calculatedUtc = null,
        QuoteMode mode = QuoteMode.TotalSelling)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(category);
        ArgumentNullException.ThrowIfNull(selectedEquipmentIds);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(snapshotsByMaterialId);
        if (!Enum.IsDefined(mode)) throw new ArgumentOutOfRangeException(nameof(mode));

        // Pool compartilhado de ofertas de venda por material para evitar dupla contagem entre peças.
        var pools = new Dictionary<string, List<SourcePool>>(StringComparer.OrdinalIgnoreCase);
        var unconfirmedCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var (materialId, snapshot) in snapshotsByMaterialId)
        {
            if (snapshot.Side != "vendendo") continue;
            var verifiedLots = snapshot.Offers
                .Where(o => o.QuantityShown.HasValue && o.QuantityShown.Value > 0 && o.UnitPriceCoins >= 0)
                .GroupBy(o => (o.ItemName, o.UnitsPerMaterial))
                .Select(g => new SourcePool(g.Key.ItemName, g.Key.UnitsPerMaterial, g))
                .ToList();

            pools[materialId] = verifiedLots;
            unconfirmedCounts[materialId] = snapshot.Offers.Count(o => !o.QuantityShown.HasValue);
        }

        var equipmentQuotes = new Dictionary<string, EquipmentQuote>(StringComparer.OrdinalIgnoreCase);
        var globalWarnings = new List<string>();
        var anyIncomplete = false;
        var anyMissingAcrossAll = false;
        long grandTotal = 0;

        foreach (var equipment in catalog.Equipments)
        {
            if (!selectedEquipmentIds.Contains(equipment.Id))
                continue;

            var allocations = new List<MaterialAllocation>();
            var warnings = new List<string>();
            long materialCost = 0;
            var equipmentIncomplete = false;
            var equipmentHasMissing = false;

            foreach (var materialId in category.MaterialIds)
            {
                var material = catalog.GetMaterial(materialId);
                var needed = catalog.GetRequiredQuantity(category.Id, equipment.Id, materialId);
                var owned = state.GetOwned(equipment.Id, materialId);
                var missing = CalculateMissing(needed, owned);

                if (needed == 0 && owned == 0)
                    continue;

                if (missing == 0)
                {
                    allocations.Add(new MaterialAllocation(
                        material.Id,
                        material.Name,
                        needed,
                        owned,
                        0,
                        0,
                        0,
                        0,
                        false));
                    continue;
                }

                equipmentHasMissing = true;
                anyMissingAcrossAll = true;

                var remainingToBuy = missing;
                var purchased = 0;
                long lineCost = 0;
                var purchases = new Dictionary<(string Name, int Ratio), MaterialPurchase>();

                if (mode == QuoteMode.LowestPrice && snapshotsByMaterialId.TryGetValue(materialId, out var fixedSnapshot))
                {
                    // Preço fixo por material produzido; a quantidade do anúncio não limita a simulação.
                    var best = LowestPricePolicy.SelectReferenceOffer(fixedSnapshot.Offers, fixedSnapshot.Side);
                    if (best is not null)
                    {
                        lineCost = checked(best.UnitPriceCoins * best.UnitsPerMaterial * missing);
                        purchased = missing;
                        remainingToBuy = 0;
                        purchases[(best.ItemName, best.UnitsPerMaterial)] = new MaterialPurchase(
                            best.ItemName, best.UnitsPerMaterial, checked(missing * best.UnitsPerMaterial), missing, lineCost);
                    }
                }
                else if (mode == QuoteMode.TotalSelling && pools.TryGetValue(materialId, out var lots))
                {
                    while (remainingToBuy > 0)
                    {
                        SourcePool? best = null;
                        long bestCost = long.MaxValue;
                        foreach (var source in lots)
                        {
                            if (source.TryGetNextUnitCost(out var cost) &&
                                (best is null || cost < bestCost ||
                                 cost == bestCost && source.UnitsPerMaterial < best.UnitsPerMaterial))
                            {
                                best = source;
                                bestCost = cost;
                            }
                        }
                        if (best is null) break;
                        best.TakeOneUnit();
                        lineCost = checked(lineCost + bestCost);
                        purchased++;
                        remainingToBuy--;
                        var key = (best.ItemName, best.UnitsPerMaterial);
                        var used = purchases.GetValueOrDefault(key,
                            new MaterialPurchase(best.ItemName, best.UnitsPerMaterial, 0, 0, 0));
                        purchases[key] = used with
                        {
                            SourceUnitsPurchased = checked(used.SourceUnitsPurchased + best.UnitsPerMaterial),
                            MaterialUnitsProduced = used.MaterialUnitsProduced + 1,
                            CostCoins = checked(used.CostCoins + bestCost)
                        };
                    }
                }

                var unconfirmedCount = unconfirmedCounts.GetValueOrDefault(materialId, 0);
                var hasUnconfirmed = mode == QuoteMode.TotalSelling && unconfirmedCount > 0;

                if (remainingToBuy > 0)
                {
                    equipmentIncomplete = true;
                    anyIncomplete = true;

                    var detail = hasUnconfirmed
                        ? $"{equipment.Name}: faltam {remainingToBuy} unid. de {material.Name} nas ofertas com quantidade confirmada ({unconfirmedCount} anúncio(s) sem quantidade explícita ignorados)."
                        : $"{equipment.Name}: faltam {remainingToBuy} unid. de {material.Name} nas ofertas pesquisadas.";

                    warnings.Add(detail);
                    globalWarnings.Add(detail);
                }

                checked
                {
                    materialCost += lineCost;
                }

                allocations.Add(new MaterialAllocation(
                    material.Id,
                    material.Name,
                    needed,
                    owned,
                    missing,
                    purchased,
                    remainingToBuy,
                    lineCost,
                    hasUnconfirmed,
                    purchases.Values.ToArray(),
                    snapshotsByMaterialId.GetValueOrDefault(materialId)?.Side));
            }

            var fee = catalog.GetCraftingFee(category.Id, equipment.Id);
            long totalCost;
            checked
            {
                totalCost = materialCost + fee;
                grandTotal += totalCost;
            }

            var status = equipmentIncomplete
                ? QuoteStatus.Incomplete
                : (!equipmentHasMissing && fee == 0 ? QuoteStatus.NoMissingMaterials : QuoteStatus.Complete);

            equipmentQuotes[equipment.Id] = new EquipmentQuote(
                equipment.Id,
                equipment.Name,
                materialCost,
                fee,
                totalCost,
                status,
                allocations,
                warnings);
        }

        var overallStatus = anyIncomplete
            ? QuoteStatus.Incomplete
            : (!anyMissingAcrossAll && grandTotal == 0 ? QuoteStatus.NoMissingMaterials : QuoteStatus.Complete);

        return new CategoryQuoteResult(
            category.Id,
            calculatedUtc ?? DateTimeOffset.UtcNow,
            grandTotal,
            overallStatus,
            equipmentQuotes,
            globalWarnings,
            mode);
    }
}
