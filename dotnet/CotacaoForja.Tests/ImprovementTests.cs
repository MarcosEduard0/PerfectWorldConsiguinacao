using CotacaoForja.Core.Catalog;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;
using CotacaoForja.Core.State;

namespace CotacaoForja.Tests;

internal static partial class Program
{
    private static async Task RunImprovementTests()
    {
        Run("Inventário por peça e UP é independente", TestEquipmentInventory);
        Run("Resumo soma faltas por peça sem transferir excesso e sem duplicar IDs", TestInventorySummary);
        Run("Preço fixo ignora quantidade nula e usa menor preço", TestLowestPrice);
        Run("Preço fixo respeita razão de conversão sem limitar quantidade", TestLowestConversion);
        Run("Total vendendo recusa ofertas de Comprando", TestSellingSide);
        Run("Comprando combina páginas mistas e mantém somente nomes exatos", TestBuyingPages);
        Run("Ambas modalidades sinalizam ausência de ofertas", TestEmptyModes);
        await RunAsync("Maior compra válida tem precedência, com foco antes da consulta", TestBuyingPriority);
        await RunAsync("Sem compras usa menor venda sem limitar estoque", TestBuyingFallback);
        await RunAsync("Total vendendo não consulta Comprando", TestSellingCoordinator);
        await RunAsync("Falha de foco interrompe antes das pesquisas", TestFocusFailure);
        await RunAsync("Cancelamento interrompe antes do foco", TestCancelledCoordinator);
        await RunAsync("Coordenador rejeita aba incorreta sem simular preços", TestWrongSide);
        Run("Catálogo mantém IDs internos e mapeia os oito equipamentos", TestEquipmentIconIds);
        Run("MAD remove extremos baixos e altos sem piso monetário", TestMadOutliers);
        await RunAsync("Coordenador e cálculo usam o mesmo filtro MAD", TestMadCoordinator);
        await RunAsync("Sem anúncios dos dois lados a cotação fica incompleta", TestMadEmptyFallback);
        Run("MAD separa distribuições de materiais e fragmentos", TestMadSourceGroups);
        Run("MAD zero trata preços repetidos sem dividir por zero", TestMadZero);
        Run("Mediana par usa os dois valores centrais", TestMadEven);
        Run("Uma ou duas ofertas não permitem identificar outlier isolado", TestMadSmallSamples);
        Run("Corte MAD aceita score 3,5 e rejeita acima", TestMadBoundary);
        Run("Distribuição real da Lâmina descarta 1 com MAD logarítmico", TestObservedLamina);
        Run("Filtro alcança todos os materiais de UP 2 e UP 3", TestAllRecipeBuyFilters);
        await RunAsync("Janela fechada abre uma vez antes de pesquisar", TestCoordinatorOpensConsignment);
        await RunAsync("Abertura incerta interrompe sem repetir ou pesquisar", TestCoordinatorOpenTimeout);
        await RunAsync("Consignação já aberta não recebe clique de abertura", TestCoordinatorAlreadyOpen);
        await RunAsync("Função recolhida expande antes de abrir a loja", TestCollapsedFunctionMenu);
        await RunAsync("Função expandida não é recolhida ao abrir a loja", TestExpandedFunctionMenu);
        await RunAsync("Loja aberta não recebe nenhum clique no fluxo", TestOpeningFlowAlreadyOpen);
        await RunAsync("Expansão incerta interrompe sem clicar na loja", TestFunctionExpansionTimeout);
        await RunAsync("Abertura incerta não repete o clique na loja", TestShopOpeningTimeout);
        await RunAsync("Abertura externa durante expansão evita segundo clique", TestExternalShopOpening);
        await RunAsync("Menu recolhido após espera interrompe a sequência", TestFunctionMenuCollapsedAgain);
        await RunAsync("Cancelamento inicial evita cliques de abertura", TestOpeningCancelledBeforeStart);
        await RunAsync("Cancelamento após expansão evita clique na loja", TestOpeningCancelledAfterExpansion);
        Run("Exemplo Morte: iguala 26.500.000 e cota vinte por 530 milhões", TestUserHighestBuyExample);
        Run("Maior compra é escolhida depois de rejeitar outliers", TestHighestFilteredBuyer);
        Run("Alternativa Vendendo continua escolhendo o menor preço", TestCompetitiveSellingFallback);
        Run("Conversão iguala maior compra por origem e preserva menor custo", TestCompetitiveConversion);
    }

    private static void TestEquipmentInventory()
    {
        var workspace = new WorkspaceState();
        var up2 = workspace.GetCategoryState("milenar"); var up3 = workspace.GetCategoryState("sagrado");
        up2.SetOwned("bota", "m1", 300);
        AssertEqual(0, up2.GetOwned("peitoral", "m1"), "Peitoral inicia zerado");
        AssertEqual(0, up3.GetOwned("bota", "m1"), "UP 3 inicia zerado");
        up3.SetOwned("bota", "m1", 10); up2.SetOwned("peitoral", "m1", 15);
        AssertEqual(300, up2.GetOwned("bota", "m1"), "retorno à Bota UP2");
        AssertEqual(10, up3.GetOwned("bota", "m1"), "estoque UP3 preservado");
    }
    private static void TestInventorySummary()
    {
        var catalog = BuildTestCatalog(); var state = new CategoryState();
        state.SetOwned("bota", "m1", 10); state.SetOwned("luva", "m1", 1);
        var totals = EquipmentInventory.Summarize(catalog, catalog.GetCategory("milenar"), state,
            new[] { "bota", "luva", "BOTA" }, "m1");
        AssertEqual(new InventoryTotals(6, 11, 2), totals, "falta não é necessário menos estoque global");
        var empty = EquipmentInventory.Summarize(catalog, catalog.GetCategory("milenar"), state, Array.Empty<string>(), "m1");
        AssertEqual(new InventoryTotals(0, 0, 0), empty, "resumo vazio");
    }
    private static void TestLowestPrice()
    {
        var catalog = WheelCatalog(10);
        var snap = WheelPage(WheelOffer("Roda", 9, 1), WheelOffer("Roda", 3, null));
        var result = new QuoteCalculator().Calculate(catalog, catalog.GetCategory("milenar"),
            new HashSet<string> { "bota", "luva" }, new(), new Dictionary<string, MarketSnapshot> { ["roda"] = snap }, mode: QuoteMode.LowestPrice);
        AssertEqual(60L, result.TotalCostCoins, "20 vezes menor preço, apesar de quantidade desconhecida");
        AssertEqual(QuoteStatus.Complete, result.Status, "simulação completa");
        AssertEqual(QuoteMode.LowestPrice, result.Mode, "modalidade preservada");
    }
    private static void TestLowestConversion()
    {
        var catalog = WheelCatalog(10);
        var snap = MarketOfferCollector.Combine(catalog.GetMaterial("roda"), new[]
            { WheelPage(WheelOffer("Frag", 3, 1), WheelOffer("Roda", 40, 10)) });
        var result = new QuoteCalculator().Calculate(catalog, catalog.GetCategory("milenar"), new HashSet<string> { "bota" },
            new(), new Dictionary<string, MarketSnapshot> { ["roda"] = snap }, mode: QuoteMode.LowestPrice);
        AssertEqual(300L, result.TotalCostCoins, "10 rodas vezes 10 fragmentos vezes 3");
        AssertEqual(100, result.EquipmentQuotes["bota"].Allocations.Single().Purchases!.Single().SourceUnitsPurchased, "100 fragmentos simulados");
    }
    private static void TestSellingSide()
    {
        var catalog = WheelCatalog(1);
        var result = new QuoteCalculator().Calculate(catalog, catalog.GetCategory("milenar"), new HashSet<string> { "bota" }, new(),
            new Dictionary<string, MarketSnapshot> { ["roda"] = WheelPage(WheelOffer("Roda", 2, 10)) with { Side = "comprando" } });
        AssertEqual(QuoteStatus.Incomplete, result.Status, "ofertas de compra não são estoque de venda");
    }
    private static void TestBuyingPages()
    {
        var catalog = WheelCatalog(1);
        var pages = new[] { WheelPage(WheelOffer("Roda", 2, null), WheelOffer("Roda parecida", 1, 10)) with { Side = "comprando" },
            WheelPage(WheelOffer("Frag", 1, 5)) with { Side = "comprando" } };
        var result = MarketOfferCollector.Combine(catalog.GetMaterial("roda"), pages, "comprando");
        AssertEqual(2, result.PagesRead, "duas páginas"); AssertEqual(2, result.Offers.Count, "somente nomes exatos");
        AssertEqual(10, result.Offers[1].UnitsPerMaterial, "razão do fragmento");
        AssertEqual("comprando", result.Side, "aba mantida");
    }
    private static void TestEmptyModes()
    {
        var catalog = WheelCatalog(3);
        foreach (var mode in Enum.GetValues<QuoteMode>())
        {
            var result = new QuoteCalculator().Calculate(catalog, catalog.GetCategory("milenar"), new HashSet<string> { "bota" },
                new(), new Dictionary<string, MarketSnapshot> { ["roda"] = WheelPage() }, mode: mode);
            AssertEqual(QuoteStatus.Incomplete, result.Status, "vazio é incompleto");
            AssertEqual(3, result.EquipmentQuotes["bota"].Allocations.Single().UnfulfilledUnits, "falta completa sinalizada");
        }
    }
    private static FakeMarketClient LowestFixture()
    {
        var fake = new FakeMarketClient();
        fake.Snapshots["roda"] = WheelPage(WheelOffer("Roda", 1, 1));
        fake.BuySnapshots["roda"] = WheelPage(WheelOffer("Roda", 9000, 5), WheelOffer("Roda", 3000, null)) with { Side = "comprando" };
        return fake;
    }
    private static async Task TestBuyingPriority()
    {
        var fake = LowestFixture(); var catalog = WheelCatalog(10);
        var result = await new QuoteCoordinator(catalog, fake, new()).ExecuteAsync(catalog.GetCategory("milenar"),
            new HashSet<string> { "bota", "luva" }, new(), mode: QuoteMode.LowestPrice);
        AssertEqual(180_000L, result.TotalCostCoins, "iguala compra de 9000, não a compra de 3000 nem venda 1");
        AssertEqual(0, fake.QueriedMaterialIds.Count, "não consulta venda quando existe compra");
        AssertEqual(1, fake.BuyQueries.Count, "pesquisa deduplicada");
        AssertEqual("focus", fake.Events[0], "foco primeiro"); AssertEqual("status", fake.Events[1], "status depois");
    }
    private static async Task TestBuyingFallback()
    {
        var fake = LowestFixture(); fake.BuySnapshots.Clear(); var catalog = WheelCatalog(10);
        var result = await new QuoteCoordinator(catalog, fake, new()).ExecuteAsync(catalog.GetCategory("milenar"),
            new HashSet<string> { "bota" }, new(), mode: QuoteMode.LowestPrice);
        AssertEqual(10L, result.TotalCostCoins, "preço venda 1 vezes 10 apesar de só uma unidade");
        AssertEqual(1, fake.BuyQueries.Count, "consulta compra primeiro"); AssertEqual(1, fake.QueriedMaterialIds.Count, "fallback venda");
        AssertEqual("vendendo", result.EquipmentQuotes["bota"].Allocations.Single().PriceSourceSide, "fonte registrada");
    }
    private static async Task TestSellingCoordinator()
    {
        var fake = LowestFixture(); var catalog = WheelCatalog(10);
        var result = await new QuoteCoordinator(catalog, fake, new()).ExecuteAsync(catalog.GetCategory("milenar"),
            new HashSet<string> { "bota" }, new(), mode: QuoteMode.TotalSelling);
        AssertEqual(0, fake.BuyQueries.Count, "somente venda"); AssertEqual(1L, result.TotalCostCoins, "compra só unidade disponível");
        AssertEqual(QuoteStatus.Incomplete, result.Status, "estoque insuficiente sinalizado");
    }
    private static async Task TestFocusFailure()
    {
        var fake = LowestFixture(); fake.FocusFails = true; var catalog = WheelCatalog(1);
        try
        {
            await new QuoteCoordinator(catalog, fake, new()).ExecuteAsync(catalog.GetCategory("milenar"), new HashSet<string> { "bota" }, new());
            throw new Exception("Falha de foco deveria interromper");
        }
        catch (InvalidOperationException) { AssertEqual(1, fake.Events.Count, "nenhuma leitura/pesquisa após falha de foco"); }
    }
    private static async Task TestCancelledCoordinator()
    {
        var fake = LowestFixture(); var catalog = WheelCatalog(1);
        try
        {
            await new QuoteCoordinator(catalog, fake, new()).ExecuteAsync(catalog.GetCategory("milenar"), new HashSet<string> { "bota" }, new(),
                cancellationToken: new CancellationToken(true));
            throw new Exception("Cancelamento deveria interromper");
        }
        catch (OperationCanceledException) { AssertEqual(0, fake.Events.Count, "sem foco nem pesquisa"); }
    }
    private static void TestEquipmentIconIds()
    {
        var path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "CotacaoForja", "Data", "receitas.json"));
        var catalog = JsonRecipeCatalog.LoadFromFile(path);
        AssertEqual("UP 2", catalog.GetCategory("milenar").Name, "rótulo UP2");
        AssertEqual("UP 3", catalog.GetCategory("sagrado").Name, "rótulo UP3");
        var ids = new Dictionary<string, int> { ["peitoral"] = 59933, ["calca"] = 59944, ["bota"] = 59953, ["luva"] = 59962 };
        foreach (var (equipment, id) in ids)
        {
            AssertEqual(id, catalog.GetCategory("milenar").EquipmentItemIds![equipment], "ícone UP2");
            AssertEqual(id + 1, catalog.GetCategory("sagrado").EquipmentItemIds![equipment], "ícone UP3");
        }
    }
    private static async Task TestWrongSide()
    {
        var catalog = WheelCatalog(1); var fake = LowestFixture();
        fake.BuySnapshots["roda"] = fake.BuySnapshots["roda"] with { Side = "vendendo" };
        try
        {
            await new QuoteCoordinator(catalog, fake, new()).ExecuteAsync(catalog.GetCategory("milenar"),
                new HashSet<string> { "bota" }, new(), mode: QuoteMode.LowestPrice);
            throw new Exception("Aba incorreta deveria ser rejeitada");
        }
        catch (InvalidOperationException) { AssertEqual(0, fake.QueriedMaterialIds.Count, "erro não vira fallback silencioso"); }
    }
}
