using CotacaoForja.Core.Models;

namespace CotacaoForja.Core.Services;

public static class MarketOfferCollector
{
    public static MarketSnapshot Combine(MaterialDefinition material, IReadOnlyList<MarketSnapshot> pages, string side = "vendendo")
    {
        if (pages.Count == 0)
            throw new ArgumentException("Nenhuma página foi lida.", nameof(pages));
        if (side is not ("vendendo" or "comprando")) throw new ArgumentException("Aba inválida.", nameof(side));
        if (pages.Any(p => p.Side != side || p.SearchText != pages[0].SearchText))
            throw new InvalidOperationException("As páginas não pertencem à mesma pesquisa e aba.");

        var sources = new Dictionary<string, int>(StringComparer.Ordinal) { [material.ExpectedOfferName] = 1 };
        foreach (var conversion in material.Conversions ?? [])
            sources.Add(conversion.ExpectedOfferName, conversion.UnitsPerMaterial);

        // Ofertas iguais em páginas distintas podem ser anúncios válidos: preservar ambas.
        var offers = pages.SelectMany(p => p.Offers)
            .Where(o => sources.ContainsKey(o.ItemName))
            .Select(o => o with { UnitsPerMaterial = sources[o.ItemName] }).ToArray();

        return new MarketSnapshot(pages[0].SearchText, material.ExpectedOfferName, side,
            pages.Max(p => p.CapturedUtc), offers,
            $"Pesquisa percorrida até a última página: {pages.Count} página(s). Somente nomes exatos cadastrados.",
            pages.Count, true);
    }
}
