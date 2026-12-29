using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;

namespace CotacaoForja.Tests;

internal static partial class Program
{
    private static MarketOffer[] PriceOffers(params long[] prices) => prices.Select((p, i) => WheelOffer("Roda", p, null, i + 1)).ToArray();

    private static void TestMadOutliers()
    {
        var accepted = LowestPricePolicy.FilterOffers(PriceOffers(1, 100, 110, 120, 10000), "comprando");
        AssertTrue(accepted.Select(o => o.UnitPriceCoins).SequenceEqual(new long[] { 100, 110, 120 }), "extremos rejeitados sem excluir preços abaixo de mil");
        AssertEqual(5, LowestPricePolicy.FilterOffers(PriceOffers(1, 100, 110, 120, 10000), "vendendo").Count, "vendas não recebem filtro estatístico");
    }
    private static async Task TestMadCoordinator()
    {
        var catalog = WheelCatalog(3); var fake = LowestFixture();
        fake.BuySnapshots["roda"] = WheelPage(PriceOffers(1, 100, 110, 120, 10000)) with { Side = "comprando" };
        var result = await new QuoteCoordinator(catalog, fake, new()).ExecuteAsync(catalog.GetCategory("milenar"),
            new HashSet<string> { "bota" }, new(), mode: QuoteMode.LowestPrice);
        AssertEqual(360L, result.TotalCostCoins, "maior compra válida após MAD é 120; simula três unidades");
        AssertEqual(0, fake.QueriedMaterialIds.Count, "não recorre a venda quando há compras no conjunto central");
    }
    private static async Task TestMadEmptyFallback()
    {
        var catalog = WheelCatalog(3); var fake = LowestFixture(); fake.BuySnapshots.Clear(); fake.Snapshots["roda"] = WheelPage();
        var result = await new QuoteCoordinator(catalog, fake, new()).ExecuteAsync(catalog.GetCategory("milenar"),
            new HashSet<string> { "bota" }, new(), mode: QuoteMode.LowestPrice);
        AssertEqual(QuoteStatus.Incomplete, result.Status, "nenhum preço inventado");
        AssertEqual(3, result.EquipmentQuotes["bota"].Allocations.Single().UnfulfilledUnits, "falta explícita");
    }
    private static void TestMadSourceGroups()
    {
        var catalog = WheelCatalog(1);
        var snapshot = MarketOfferCollector.Combine(catalog.GetMaterial("roda"), new[]
        {
            WheelPage(WheelOffer("Frag", 1, null), WheelOffer("Frag", 100, null), WheelOffer("Frag", 110, null), WheelOffer("Frag", 120, null),
                WheelOffer("Roda", 50000, 1), WheelOffer("Roda", 51000, 2), WheelOffer("Roda", 52000, 3)) with { Side = "comprando" }
        }, "comprando");
        var result = new QuoteCalculator().Calculate(catalog, catalog.GetCategory("milenar"), new HashSet<string> { "bota" },
            new(), new Dictionary<string, MarketSnapshot> { ["roda"] = snapshot }, mode: QuoteMode.LowestPrice);
        AssertEqual(1200L, result.TotalCostCoins, "iguala maior compra de fragmentos a 120, preservando conversão e menor custo entre fontes");
        AssertEqual(10, result.EquipmentQuotes["bota"].Allocations.Single().Purchases!.Single().SourceUnitsPurchased, "conversão preservada");
    }
    private static void TestMadZero()
    {
        var accepted = LowestPricePolicy.FilterOffers(PriceOffers(1, 500, 500, 500), "comprando");
        AssertEqual(3, accepted.Count, "MAD zero usa denominador mínimo e remove 1 isolado");
        AssertTrue(accepted.All(o => o.UnitPriceCoins == 500), "500 é aceito sem piso monetário");
        AssertEqual(3, LowestPricePolicy.FilterOffers(PriceOffers(500, 500, 500), "comprando").Count, "preços iguais permanecem");
        AssertEqual(0, LowestPricePolicy.FilterOffers(Array.Empty<MarketOffer>(), "comprando").Count, "conjunto vazio não calcula mediana");
    }
    private static void TestMadEven()
    {
        var accepted = LowestPricePolicy.FilterOffers(PriceOffers(1, 100, 110, 120), "comprando");
        AssertTrue(accepted.Select(o => o.UnitPriceCoins).SequenceEqual(new long[] { 100, 110, 120 }), "mediana par e MAD em escala logarítmica");
    }
    private static void TestMadSmallSamples()
    {
        AssertEqual(1, LowestPricePolicy.FilterOffers(PriceOffers(1), "comprando").Count, "preço isolado não pode ser classificado como outlier");
        AssertEqual(2, LowestPricePolicy.FilterOffers(PriceOffers(1, 1000000), "comprando").Count, "dois preços simétricos em torno da mediana");
    }
    private static void TestMadBoundary()
    {
        var boundary = Math.Abs(LowestPricePolicy.ModifiedZScore(93000m, 100000m, 1349m));
        AssertEqual(LowestPricePolicy.OutlierCutoff, boundary, "score exatamente 3,5");
        AssertTrue(Math.Abs(LowestPricePolicy.ModifiedZScore(107001m, 100000m, 1349m)) > LowestPricePolicy.OutlierCutoff,
            "desvio adicional excede o corte");
    }
}
