using CotacaoForja.Core.Catalog;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;
using CotacaoForja.Core.State;

namespace CotacaoForja.Tests;

internal static partial class Program
{
    // Preços observados em evidencias/abertura-menu/lamina-comprando-passivo.json.
    private static readonly long[] ObservedLaminaPrices = [2060000, 2030000, 1440000, 1430000, 1];
    private static void TestObservedLamina()
    {
        var accepted = LowestPricePolicy.FilterOffers(PriceOffers(ObservedLaminaPrices), "comprando");
        AssertEqual(4, accepted.Count, "somente o preço de 1 é descartado");
        AssertEqual(1430000L, accepted.Min(o => o.UnitPriceCoins), "menor compra restante é 1.430.000");
        AssertEqual(2060000L, LowestPricePolicy.SelectReferenceOffer(PriceOffers(ObservedLaminaPrices), "comprando")!.UnitPriceCoins,
            "referência competitiva iguala quem paga 2.060.000");
        AssertEqual(0, LowestPricePolicy.FilterOffers(PriceOffers(0, -1), "comprando").Count, "log não aceita preço zero/negativo");
    }
    private static void TestAllRecipeBuyFilters()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "CotacaoForja.sln"))) directory = directory.Parent;
        var catalog = JsonRecipeCatalog.LoadFromFile(Path.Combine(directory!.FullName, "CotacaoForja", "Data", "receitas.json"));
        int cases = 0;
        foreach (var category in catalog.Categories)
        foreach (var materialId in category.MaterialIds)
        {
            var material = catalog.GetMaterial(materialId);
            var equipment = catalog.Equipments.First(e => catalog.GetRequiredQuantity(category.Id, e.Id, materialId) > 0);
            var needed = catalog.GetRequiredQuantity(category.Id, equipment.Id, materialId);
            var state = new CategoryState();
            foreach (var other in category.MaterialIds.Where(id => id != materialId))
                state.SetOwned(equipment.Id, other, catalog.GetRequiredQuantity(category.Id, equipment.Id, other));
            var snapshot = new MarketSnapshot(material.SearchQuery, material.ExpectedOfferName, "comprando", DateTimeOffset.UtcNow,
                ObservedLaminaPrices.Select((p, i) => new MarketOffer(i + 1, material.ExpectedOfferName, p, p.ToString(), "", null)).ToArray(), "Fixture geral");
            var result = new QuoteCalculator().Calculate(catalog, category, new HashSet<string> { equipment.Id }, state,
                new Dictionary<string, MarketSnapshot> { [materialId] = snapshot }, mode: QuoteMode.LowestPrice);
            AssertEqual(checked(2060000L * needed), result.EquipmentQuotes[equipment.Id].Allocations.Single(a => a.MaterialId == materialId).CostCoins,
                category.Name + "/" + material.Name);
            cases++;
        }
        AssertEqual(28, cases, "10 materiais UP 2 e 18 UP 3 exercitados no cálculo");
    }
    private static async Task TestCoordinatorOpensConsignment()
    {
        var catalog = WheelCatalog(1); var fake = LowestFixture();
        fake.Status = new SearchWindowStatus(true, true, false, 1234, "Fixture", "Janela fechada"); fake.OpenSucceeds = true;
        var result = await new QuoteCoordinator(catalog, fake, new()).ExecuteAsync(catalog.GetCategory("milenar"), new HashSet<string> { "bota" }, new());
        AssertEqual(1, fake.OpenCount, "uma abertura"); AssertEqual(QuoteStatus.Complete, result.Status, "pesquisa após abertura");
        AssertTrue(fake.Events.IndexOf("open") < fake.Events.IndexOf("sell:roda"), "abrir antes de pesquisar");
    }
    private static async Task TestCoordinatorOpenTimeout()
    {
        var catalog = WheelCatalog(1); var fake = LowestFixture();
        fake.Status = new SearchWindowStatus(true, true, false, 1234, "Fixture", "Janela fechada"); fake.OpenTimesOut = true;
        try
        {
            await new QuoteCoordinator(catalog, fake, new()).ExecuteAsync(catalog.GetCategory("milenar"), new HashSet<string> { "bota" }, new());
            throw new Exception("Abertura incerta deveria interromper");
        }
        catch (TimeoutException)
        {
            AssertEqual(1, fake.OpenCount, "sem repetir abertura"); AssertEqual(0, fake.QueriedMaterialIds.Count, "sem pesquisar após abertura incerta");
        }
    }
    private static async Task TestCoordinatorAlreadyOpen()
    {
        var catalog = WheelCatalog(1); var fake = LowestFixture();
        await new QuoteCoordinator(catalog, fake, new()).ExecuteAsync(catalog.GetCategory("milenar"), new HashSet<string> { "bota" }, new());
        AssertEqual(0, fake.OpenCount, "janela aberta não é alternada");
    }
}
