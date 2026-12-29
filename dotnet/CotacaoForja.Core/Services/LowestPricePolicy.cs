using CotacaoForja.Core.Models;

namespace CotacaoForja.Core.Services;

public static class LowestPricePolicy
{
    public const decimal ModifiedZScoreFactor = 0.6745m;
    public const decimal OutlierCutoff = 3.5m;
    // Tolerância numérica na escala logarítmica; não é um preço mínimo de anúncio.
    public const decimal MinimumMad = 0.000000001m;

    public static decimal TransformPrice(long price) => price > 0 ? (decimal)Math.Log(price)
        : throw new ArgumentOutOfRangeException(nameof(price), "Logaritmo exige preço positivo.");

    public static decimal ModifiedZScore(decimal value, decimal median, decimal mad) =>
        ModifiedZScoreFactor * (value - median) / Math.Max(mad, MinimumMad);

    public static IReadOnlyList<MarketOffer> FilterOffers(IEnumerable<MarketOffer> offers, string side)
    {
        if (side is not ("comprando" or "vendendo")) return Array.Empty<MarketOffer>();
        var eligible = offers.Where(o => o.UnitPriceCoins >= (side == "comprando" ? 1 : 0) && o.UnitsPerMaterial > 0).ToArray();
        if (side == "vendendo") return eligible;

        var result = new List<MarketOffer>();
        // Não misturar distribuições de itens distintos (Roda pronta e fragmento).
        // Cada anúncio conta uma vez, sem ponderação por quantidade anunciada.
        foreach (var group in eligible.GroupBy(o => (o.ItemName, o.UnitsPerMaterial)))
        {
            var prices = group.Select(o => TransformPrice(o.UnitPriceCoins)).OrderBy(p => p).ToArray();
            var median = Median(prices);
            var deviations = prices.Select(p => Math.Abs(p - median)).OrderBy(p => p).ToArray();
            var mad = Math.Max(Median(deviations), MinimumMad);
            result.AddRange(group.Where(o =>
                Math.Abs(ModifiedZScore(TransformPrice(o.UnitPriceCoins), median, mad)) <= OutlierCutoff));
        }
        return result;
    }

    private static decimal Median(decimal[] sorted)
    {
        var middle = sorted.Length / 2;
        return sorted.Length % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2m;
    }

    public static MarketOffer? SelectReferenceOffer(IEnumerable<MarketOffer> offers, string side)
    {
        IEnumerable<MarketOffer> candidates = FilterOffers(offers, side);
        if (side == "comprando")
        {
            // Igualar o maior comprador válido de cada item de origem.
            candidates = candidates.GroupBy(o => (o.ItemName, o.UnitsPerMaterial))
                .Select(g => g.OrderByDescending(o => o.UnitPriceCoins).ThenBy(o => o.PageIndex).ThenBy(o => o.Slot).First());
        }
        // Entre item pronto e conversões, preservar a alternativa de menor custo efetivo.
        // Em Vendendo, continuar usando o menor preço anunciado como alternativa.
        return candidates.OrderBy(o => checked(o.UnitPriceCoins * o.UnitsPerMaterial))
            .ThenBy(o => o.UnitsPerMaterial).FirstOrDefault();
    }
}
