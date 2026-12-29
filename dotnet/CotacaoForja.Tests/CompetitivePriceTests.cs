using CotacaoForja.Core.Catalog;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;
using CotacaoForja.Core.State;

namespace CotacaoForja.Tests;

internal static partial class Program
{
    private static void TestUserHighestBuyExample()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "CotacaoForja.sln"))) directory = directory.Parent;
        var catalog = JsonRecipeCatalog.LoadFromFile(Path.Combine(directory!.FullName, "CotacaoForja", "Data", "receitas.json"));
        var category = catalog.GetCategory("milenar"); var material = catalog.GetMaterial("morte_demonio");
        long[] prices = [26500000, 26300000, 26000000, 25500000, 25300000, 25000000, 24500000, 24100000, 17000000, 1];
        var snapshot = new MarketSnapshot(material.SearchQuery, material.ExpectedOfferName, "comprando", DateTimeOffset.UtcNow,
            prices.Select((p, i) => new MarketOffer(i + 1, material.ExpectedOfferName, p, p.ToString(), "1", 1)).ToArray(), "Imagem fornecida pelo usuário");
        var state = new CategoryState();
        foreach (var id in category.MaterialIds.Where(id => id != material.Id))
            state.SetOwned("peitoral", id, catalog.GetRequiredQuantity(category.Id, "peitoral", id));
        var result = new QuoteCalculator().Calculate(catalog, category, new HashSet<string> { "peitoral" }, state,
            new Dictionary<string, MarketSnapshot> { [material.Id] = snapshot }, mode: QuoteMode.LowestPrice);
        var line = result.EquipmentQuotes["peitoral"].Allocations.Single(a => a.MaterialId == material.Id);
        AssertEqual(20, line.Missing, "vinte Mortes faltantes");
        AssertEqual(530_000_000L, line.CostCoins, "vinte vezes 26.500.000, sem limitar quantidade do anúncio");
        AssertEqual(QuoteStatus.Complete, result.Status, "simulação por preço fixo completa");
    }
    private static void TestHighestFilteredBuyer()
    {
        var chosen = LowestPricePolicy.SelectReferenceOffer(PriceOffers(1, 100, 110, 120, 1000000000), "comprando");
        AssertEqual(120L, chosen!.UnitPriceCoins, "máximo entre os anúncios que passam pelo MAD");
    }
    private static void TestCompetitiveSellingFallback()
    {
        var chosen = LowestPricePolicy.SelectReferenceOffer(PriceOffers(9000, 50, 1000), "vendendo");
        AssertEqual(50L, chosen!.UnitPriceCoins, "menor venda continua sendo a alternativa");
        AssertTrue(LowestPricePolicy.SelectReferenceOffer(Array.Empty<MarketOffer>(), "comprando") is null, "sem ofertas não inventa preço");
    }
    private static void TestCompetitiveConversion()
    {
        var catalog = WheelCatalog(1);
        var snapshot = MarketOfferCollector.Combine(catalog.GetMaterial("roda"), new[]
        {
            WheelPage(WheelOffer("Roda", 40, 1), WheelOffer("Roda", 50, 1), WheelOffer("Roda", 60, 1),
                WheelOffer("Frag", 2, 1), WheelOffer("Frag", 3, 1), WheelOffer("Frag", 4, 1)) with { Side = "comprando" }
        }, "comprando");
        var chosen = LowestPricePolicy.SelectReferenceOffer(snapshot.Offers, snapshot.Side);
        AssertEqual("Frag", chosen!.ItemName, "fragmentos ainda são a forma mais barata");
        AssertEqual(4L, chosen.UnitPriceCoins, "iguala quem paga mais pelo fragmento, não quem paga dois");
        var result = new QuoteCalculator().Calculate(catalog, catalog.GetCategory("milenar"), new HashSet<string> { "bota" },
            new(), new Dictionary<string, MarketSnapshot> { ["roda"] = snapshot }, mode: QuoteMode.LowestPrice);
        AssertEqual(40L, result.TotalCostCoins, "dez fragmentos vezes quatro, contra Roda pronta a sessenta");
    }
}
