using CotacaoForja.Core.Catalog;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;
using CotacaoForja.Core.State;

namespace CotacaoForja.Tests;

internal static partial class Program
{
    private sealed class FakeMarketClient : IMarketClient
    {
        public SearchWindowStatus Status { get; set; } = new(true, true, true, 1234, "Coitadinho", "Pesquisa de itens aberta");
        public Dictionary<string, MarketSnapshot> Snapshots { get; } = new(StringComparer.OrdinalIgnoreCase);
        public List<string> QueriedMaterialIds { get; } = new();
        public int? SelectedProcessId { get; private set; }
        public Dictionary<string, MarketSnapshot> BuySnapshots { get; } = new(StringComparer.OrdinalIgnoreCase);
        public List<string> BuyQueries { get; } = new();
        public List<string> Events { get; } = new();
        public bool FocusFails { get; set; }
        public bool OpenSucceeds { get; set; }
        public bool OpenTimesOut { get; set; }
        public int OpenCount { get; private set; }
        public Task<SearchWindowStatus> EnsureConsignmentOpenAsync(CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested(); OpenCount++; Events.Add("open");
            if (OpenTimesOut) throw new TimeoutException("Abertura incerta");
            if (OpenSucceeds) Status = Status with { IsSearchWindowOpen = true };
            return Task.FromResult(Status);
        }
        public Task FocusSelectedClientAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested(); Events.Add("focus");
            if (FocusFails) throw new InvalidOperationException("Foco indisponível");
            return Task.CompletedTask;
        }
        public Task<MarketSnapshot> QueryBuyOffersAsync(MaterialDefinition material, CancellationToken cancellationToken)
        {
            BuyQueries.Add(material.Id); Events.Add("buy:" + material.Id);
            return Task.FromResult(BuySnapshots.GetValueOrDefault(material.Id) ??
                new MarketSnapshot(material.SearchQuery, material.ExpectedOfferName, "comprando", DateTimeOffset.UtcNow,
                    Array.Empty<MarketOffer>(), "Fixture vazia"));
        }

        public Task<IReadOnlyList<ClientProcessOption>> ListClientsAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<ClientProcessOption>>(Array.Empty<ClientProcessOption>());

        public void SelectClient(int? processId, ulong? creationFileTime = null) =>
            SelectedProcessId = processId;

        public Task<SearchWindowStatus> CheckSearchWindowStatusAsync(CancellationToken cancellationToken)
        { Events.Add("status"); return Task.FromResult(Status); }

        public Task<MarketSnapshot> QuerySellOffersAsync(MaterialDefinition material, CancellationToken cancellationToken)
        {
            QueriedMaterialIds.Add(material.Id);
            Events.Add("sell:" + material.Id);
            if (!Snapshots.TryGetValue(material.Id, out var snap))
                throw new InvalidOperationException($"Snapshot não configurado para {material.Id}");
            return Task.FromResult(snap);
        }
    }

    private static int _passed;

    public static async Task<int> Main()
    {
        Run("CalculateMissing clamps cleanly", TestCalculateMissing);
        Run("Shared offer pool avoids double counting across equipments", TestSharedOfferPool);
        Run("Crafting fee added per selected equipment", TestCraftingFee);
        Run("Insufficient offers mark quote as Incomplete", TestInsufficientOffers);
        Run("Null quantity offers are never silently assumed as 1", TestNullQuantityNotAssumedAsOne);
        Run("WorkspaceState preserves state independently per category", TestWorkspaceStatePreservation);
        Run("GetDistinctMaterialsToQuery deduplicates and skips satisfied items", TestDeduplication);
        await RunAsync("Coordinator checks closed window before querying", TestCoordinatorClosedWindow);
        await RunAsync("Coordinator blocks unconfirmed category data", TestCoordinatorUnconfirmedCategory);
        await RunAsync("Coordinator deduplicates queries and reports progress", TestCoordinatorDeduplicationAndProgress);
        Run("App Data/receitas.json loads cleanly", TestAppRecipesFileLoads);
        Run("ClientProcessOption DisplayText uses nick or PID fallback", TestClientDisplayText);
        Run("Ten wheels need one hundred fragments", TestTenWheels);
        Run("Fragments from separate offers form complete groups", TestSplitFragments);
        Run("Incomplete fragment groups do not create fractional wheels", TestIncompleteFragments);
        Run("Ready wheels and fragments compete by real marginal cost", TestMixedWheelSources);
        Run("Ready wheel wins when cheaper than ten fragments", TestCheaperReadyWheel);
        Run("Converted stock is shared across equipments", TestSharedFragments);
        Run("Owned wheels reduce fragment purchases", TestOwnedWheels);
        Run("Page collection preserves exact names and repeated valid lots", TestCollectPages);
        Run("Conversion ratio must be valid", TestInvalidConversion);
        Run("Consolidated inventory is consumed once across selected pieces", TestConsolidatedInventory);
        Run("Excess consolidated inventory never becomes a negative missing quantity", TestConsolidatedExcess);
        Run("App version parser accepts tags and rejects prereleases", TestAppVersionParser);
        Run("GitHub latest release parser detects a newer stable tag", TestGitHubReleaseParserNewer);
        Run("GitHub latest release parser ignores current, draft and invalid payloads", TestGitHubReleaseParserIgnored);
        Run("GitHub latest release parser reads the installable exe asset", TestGitHubReleaseParserInstallableAsset);
        Run("Self-update helpers parse SHA-256 and gate the published exe", TestAppSelfUpdateHelpers);

        await RunImprovementTests();
        Console.WriteLine($"OK: {_passed} testes passaram.");
        return 0;
    }

    private static void Run(string name, Action test)
    {
        test();
        _passed++;
        Console.WriteLine($"[PASS] {name}");
    }

    private static async Task RunAsync(string name, Func<Task> test)
    {
        await test();
        _passed++;
        Console.WriteLine($"[PASS] {name}");
    }

    private static void AssertEqual<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception($"{message}: esperado={expected}, atual={actual}");
    }

    private static void AssertTrue(bool condition, string message)
    {
        if (!condition)
            throw new Exception(message);
    }

    private static JsonRecipeCatalog BuildTestCatalog(bool confirmed = true)
    {
        var doc = new RecipeCatalogDocument(
            1,
            new[]
            {
                new EquipmentDefinition("bota", "Bota", "IconBoot", 1),
                new EquipmentDefinition("luva", "Luva", "IconGlove", 2),
                new EquipmentDefinition("calca", "Calça", "IconPants", 3),
                new EquipmentDefinition("peitoral", "Peitoral", "IconChest", 4)
            },
            new[]
            {
                new MaterialDefinition("m1", "Morte Bruto", "Morte", "Morte Bruto", "IconOre"),
                new MaterialDefinition("m2", "Cinzas Bruta", "Cinzas", "Cinzas Bruta", "IconIngot")
            },
            new[]
            {
                new CategoryDefinition(
                    "milenar",
                    "Milenar",
                    1,
                    confirmed,
                    confirmed ? null : "Pendente",
                    new[] { "m1", "m2" },
                    new[]
                    {
                        new EquipmentRecipe("bota", 1000, new[] { new RecipeLine("m1", 3), new RecipeLine("m2", 5) }),
                        new EquipmentRecipe("luva", 2000, new[] { new RecipeLine("m1", 3), new RecipeLine("m2", 2) })
                    }),
                new CategoryDefinition(
                    "sagrado",
                    "Sagrado",
                    2,
                    confirmed,
                    confirmed ? null : "Pendente",
                    new[] { "m1" },
                    new[]
                    {
                        new EquipmentRecipe("bota", 5000, new[] { new RecipeLine("m1", 10) })
                    })
            });
        return new JsonRecipeCatalog(doc);
    }

    private static void TestCalculateMissing()
    {
        AssertEqual(7, QuoteCalculator.CalculateMissing(10, 3), "10-3");
        AssertEqual(0, QuoteCalculator.CalculateMissing(10, 10), "10-10");
        AssertEqual(0, QuoteCalculator.CalculateMissing(10, 15), "10-15");
        AssertEqual(5, QuoteCalculator.CalculateMissing(5, -2), "negativo");
    }

    private static void TestSharedOfferPool()
    {
        var catalog = BuildTestCatalog();
        var cat = catalog.GetCategory("milenar");
        var state = new CategoryState();
        state.SetOwned("bota", "m1", 1); // Bota precisa 2 de m1
        state.SetOwned("luva", "m1", 0); // Luva precisa 3 de m1 -> total 5
        state.SetOwned("bota", "m2", 5); // zero faltante
        state.SetOwned("luva", "m2", 2); // zero faltante

        var selected = new HashSet<string> { "bota", "luva" };
        var snapshots = new Dictionary<string, MarketSnapshot>
        {
            ["m1"] = new("Morte", "Morte Bruto", "vendendo", DateTimeOffset.UtcNow, new[]
            {
                new MarketOffer(1, "Morte Bruto", 100, "100", "2", 2), // Bota consome os 2
                new MarketOffer(2, "Morte Bruto", 200, "200", "3", 3)  // Luva consome os 3
            }, "página visível")
        };

        var result = new QuoteCalculator().Calculate(catalog, cat, selected, state, snapshots);
        AssertEqual(QuoteStatus.Complete, result.Status, "status completo");
        AssertEqual(200L, result.EquipmentQuotes["bota"].MaterialCostCoins, "bota mat");
        AssertEqual(1200L, result.EquipmentQuotes["bota"].TotalCostCoins, "bota total com taxa");
        AssertEqual(600L, result.EquipmentQuotes["luva"].MaterialCostCoins, "luva mat não pode reutilizar oferta de 100");
        AssertEqual(2600L, result.EquipmentQuotes["luva"].TotalCostCoins, "luva total com taxa");
        AssertEqual(3800L, result.TotalCostCoins, "total geral");
    }

    private static void TestCraftingFee()
    {
        var catalog = BuildTestCatalog();
        var cat = catalog.GetCategory("sagrado");
        var state = new CategoryState();
        state.SetOwned("bota", "m1", 10);
        var result = new QuoteCalculator().Calculate(
            catalog,
            cat,
            new HashSet<string> { "bota" },
            state,
            new Dictionary<string, MarketSnapshot>());
        AssertEqual(QuoteStatus.Complete, result.Status, "taxa torna completo");
        AssertEqual(5000L, result.TotalCostCoins, "somente taxa");
    }

    private static void TestInsufficientOffers()
    {
        var catalog = BuildTestCatalog();
        var cat = catalog.GetCategory("sagrado");
        var state = new CategoryState();
        var snapshots = new Dictionary<string, MarketSnapshot>
        {
            ["m1"] = new("Morte", "Morte Bruto", "vendendo", DateTimeOffset.UtcNow, new[]
            {
                new MarketOffer(1, "Morte Bruto", 100, "100", "4", 4)
            }, "página visível")
        };

        var result = new QuoteCalculator().Calculate(
            catalog,
            cat,
            new HashSet<string> { "bota" },
            state,
            snapshots);

        AssertEqual(QuoteStatus.Incomplete, result.Status, "deve marcar incompleta");
        AssertEqual(QuoteStatus.Incomplete, result.EquipmentQuotes["bota"].Status, "equipamento incompleto");
        AssertEqual(6, result.EquipmentQuotes["bota"].Allocations[0].UnfulfilledUnits, "faltam 6 unid");
        AssertTrue(result.Warnings.Count > 0, "deve haver aviso");
    }

    private static void TestNullQuantityNotAssumedAsOne()
    {
        var catalog = BuildTestCatalog();
        var cat = catalog.GetCategory("milenar");
        var state = new CategoryState();
        state.SetOwned("bota", "m1", 2); // precisa 1
        state.SetOwned("bota", "m2", 5);

        var snapshots = new Dictionary<string, MarketSnapshot>
        {
            ["m1"] = new("Morte", "Morte Bruto", "vendendo", DateTimeOffset.UtcNow, new[]
            {
                new MarketOffer(1, "Morte Bruto", 500, "500", "", null)
            }, "página visível")
        };

        var result = new QuoteCalculator().Calculate(
            catalog,
            cat,
            new HashSet<string> { "bota" },
            state,
            snapshots);

        AssertEqual(QuoteStatus.Incomplete, result.Status, "null não deve ser inferido como 1");
        AssertTrue(result.EquipmentQuotes["bota"].Allocations[0].HasUnconfirmedOfferQuantities, "sinalizar oferta sem quantidade");
        AssertEqual(0L, result.EquipmentQuotes["bota"].MaterialCostCoins, "não precificar unidade não confirmada");
    }

    private static void TestWorkspaceStatePreservation()
    {
        var ws = new WorkspaceState();
        var milenar = ws.GetCategoryState("milenar");
        var sagrado = ws.GetCategoryState("sagrado");

        milenar.SelectedEquipmentIds.Add("bota");
        milenar.SetOwned("bota", "m1", 4);
        sagrado.SelectedEquipmentIds.Add("peitoral");
        sagrado.SetOwned("bota", "m1", 9);

        AssertTrue(ws.GetCategoryState("milenar").SelectedEquipmentIds.Contains("bota"), "milenar preserva bota");
        AssertTrue(!ws.GetCategoryState("milenar").SelectedEquipmentIds.Contains("peitoral"), "milenar isolado");
        AssertEqual(4, ws.GetCategoryState("milenar").GetOwned("bota", "m1"), "milenar qty");
        AssertEqual(9, ws.GetCategoryState("sagrado").GetOwned("bota", "m1"), "sagrado qty");
    }

    private static void TestDeduplication()
    {
        var catalog = BuildTestCatalog();
        var cat = catalog.GetCategory("milenar");
        var state = new CategoryState();
        state.SetOwned("bota", "m2", 5);
        state.SetOwned("luva", "m2", 2);

        var mats = new QuoteCalculator().GetDistinctMaterialsToQuery(
            catalog,
            cat,
            new HashSet<string> { "bota", "luva" },
            state);

        AssertEqual(1, mats.Count, "somente m1 deve ser pesquisado e uma única vez");
        AssertEqual("m1", mats[0], "m1");
    }

    private static async Task TestCoordinatorClosedWindow()
    {
        var catalog = BuildTestCatalog();
        var fake = new FakeMarketClient { Status = SearchWindowStatus.Closed("Janela fechada") };
        var coordinator = new QuoteCoordinator(catalog, fake, new QuoteCalculator());

        var threw = false;
        try
        {
            await coordinator.ExecuteAsync(
                catalog.GetCategory("sagrado"),
                new HashSet<string> { "bota" },
                new CategoryState());
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("fechada"))
        {
            threw = true;
        }

        AssertTrue(threw, "deve recusar se janela estiver fechada");
        AssertEqual(0, fake.QueriedMaterialIds.Count, "nenhuma pesquisa deve ser disparada");
    }

    private static async Task TestCoordinatorUnconfirmedCategory()
    {
        var catalog = BuildTestCatalog(confirmed: false);
        var fake = new FakeMarketClient();
        var coordinator = new QuoteCoordinator(catalog, fake, new QuoteCalculator());

        var threw = false;
        try
        {
            await coordinator.ExecuteAsync(
                catalog.GetCategory("milenar"),
                new HashSet<string> { "bota" },
                new CategoryState());
        }
        catch (InvalidOperationException)
        {
            threw = true;
        }

        AssertTrue(threw, "deve bloquear cálculo com receita não confirmada");
    }

    private static async Task TestCoordinatorDeduplicationAndProgress()
    {
        var catalog = BuildTestCatalog();
        var fake = new FakeMarketClient();
        fake.Snapshots["m1"] = new("Morte", "Morte Bruto", "vendendo", DateTimeOffset.UtcNow,
            new[] { new MarketOffer(1, "Morte Bruto", 10, "10", "20", 20) }, "ok");
        fake.Snapshots["m2"] = new("Cinzas", "Cinzas Bruta", "vendendo", DateTimeOffset.UtcNow,
            new[] { new MarketOffer(1, "Cinzas Bruta", 5, "5", "20", 20) }, "ok");

        var progressEvents = new List<QuoteProgress>();
        var progress = new SyncProgress(p => progressEvents.Add(p));
        var coordinator = new QuoteCoordinator(catalog, fake, new QuoteCalculator());

        var result = await coordinator.ExecuteAsync(
            catalog.GetCategory("milenar"),
            new HashSet<string> { "bota", "luva" },
            new CategoryState(),
            progress);

        AssertEqual(2, fake.QueriedMaterialIds.Count, "cada material pesquisado uma única vez");
        AssertEqual(QuoteStatus.Complete, result.Status, "completo");
        AssertTrue(progressEvents.Count >= 3, "progresso reportado");
    }

    private static JsonRecipeCatalog WheelCatalog(int needed = 1, int ratio = 10) => new(new RecipeCatalogDocument(
        1,
        new[] { new EquipmentDefinition("bota", "Bota", "", 1), new EquipmentDefinition("luva", "Luva", "", 2) },
        new[] { new MaterialDefinition("roda", "Roda", "Roda", "Roda", "",
            new[] { new MaterialConversion("Frag", ratio) }) },
        new[] { new CategoryDefinition("milenar", "Milenar", 1, true, null, new[] { "roda" },
            new[] { new EquipmentRecipe("bota", 0, new[] { new RecipeLine("roda", needed) }),
                    new EquipmentRecipe("luva", 0, new[] { new RecipeLine("roda", needed) }) }) }));

    private static MarketOffer WheelOffer(string name, long price, int? quantity, int slot = 1, int page = 0) =>
        new(slot, name, price, price.ToString(), quantity?.ToString() ?? "", quantity, PageIndex: page);

    private static MarketSnapshot WheelPage(params MarketOffer[] offers) =>
        new("Roda", "", "vendendo", DateTimeOffset.UtcNow, offers, "página de teste");

    private static CategoryQuoteResult WheelQuote(JsonRecipeCatalog catalog, MarketOffer[] offers,
        CategoryState? state = null, params string[] selected)
    {
        var snapshot = MarketOfferCollector.Combine(catalog.GetMaterial("roda"), new[] { WheelPage(offers) });
        return new QuoteCalculator().Calculate(catalog, catalog.GetCategory("milenar"),
            new HashSet<string>(selected.Length == 0 ? new[] { "bota" } : selected), state ?? new(),
            new Dictionary<string, MarketSnapshot> { ["roda"] = snapshot });
    }

    private static void TestTenWheels()
    {
        var result = WheelQuote(WheelCatalog(10), new[] { WheelOffer("Frag", 3, 100) });
        AssertEqual(QuoteStatus.Complete, result.Status, "10 rodas completas");
        AssertEqual(300L, result.TotalCostCoins, "100 fragmentos pagos");
        var allocation = result.EquipmentQuotes["bota"].Allocations.Single();
        AssertEqual(10, allocation.PurchasedUnits, "unidades da receita");
        AssertEqual(100, allocation.Purchases!.Single().SourceUnitsPurchased, "unidades de origem");
    }

    private static void TestSplitFragments()
    {
        var result = WheelQuote(WheelCatalog(), new[] { WheelOffer("Frag", 2, 6), WheelOffer("Frag", 3, 4, 2) });
        AssertEqual(QuoteStatus.Complete, result.Status, "grupo completo entre anúncios");
        AssertEqual(24L, result.TotalCostCoins, "6x2 + 4x3");
    }

    private static void TestIncompleteFragments()
    {
        var result = WheelQuote(WheelCatalog(), new[] { WheelOffer("Frag", 2, 9), WheelOffer("Frag", 1, null, 2) });
        AssertEqual(QuoteStatus.Incomplete, result.Status, "9 fragmentos não bastam");
        AssertEqual(0L, result.TotalCostCoins, "não comprar lote incompleto fictício");
        AssertEqual(1, result.EquipmentQuotes["bota"].Allocations.Single().UnfulfilledUnits, "falta uma roda");
    }

    private static void TestMixedWheelSources()
    {
        var result = WheelQuote(WheelCatalog(3), new[]
        {
            WheelOffer("Roda", 30, 1), WheelOffer("Frag", 1, 10, 2), WheelOffer("Frag", 5, 10, 3)
        });
        AssertEqual(90L, result.TotalCostCoins, "10 fragmentos baratos + 1 roda + 10 caros");
        AssertEqual(QuoteStatus.Complete, result.Status, "estoque misto completo");
        AssertEqual(20, result.EquipmentQuotes["bota"].Allocations.Single().Purchases!
            .Single(p => p.ItemName == "Frag").SourceUnitsPurchased, "20 fragmentos efetivos");
    }

    private static void TestCheaperReadyWheel()
    {
        var result = WheelQuote(WheelCatalog(), new[] { WheelOffer("Roda", 10, 1), WheelOffer("Frag", 2, 10, 2) });
        AssertEqual(10L, result.TotalCostCoins, "roda pronta mais barata");
        AssertEqual("Roda", result.EquipmentQuotes["bota"].Allocations.Single().Purchases!.Single().ItemName, "origem pronta");
    }

    private static void TestSharedFragments()
    {
        var result = WheelQuote(WheelCatalog(), new[] { WheelOffer("Frag", 2, 10) }, null, "bota", "luva");
        AssertEqual(QuoteStatus.Incomplete, result.Status, "dez fragmentos não viram duas rodas");
        AssertEqual(20L, result.TotalCostCoins, "estoque consumido só uma vez");
        AssertEqual(QuoteStatus.Incomplete, result.EquipmentQuotes["luva"].Status, "segunda peça sem estoque");
    }

    private static void TestOwnedWheels()
    {
        var state = new CategoryState(); state.SetOwned("bota", "roda", 9);
        var result = WheelQuote(WheelCatalog(10), new[] { WheelOffer("Frag", 3, 10) }, state);
        AssertEqual(30L, result.TotalCostCoins, "só uma roda faltante");
    }

    private static void TestCollectPages()
    {
        var material = WheelCatalog().GetMaterial("roda");
        var result = MarketOfferCollector.Combine(material, new[]
        {
            WheelPage(WheelOffer("Frag", 3, 10), WheelOffer("Outro item", 1, 100, 2)),
            WheelPage(WheelOffer("Roda", 20, 2, page: 1), WheelOffer("Frag", 3, 10, 2, 1))
        });
        AssertEqual(3, result.Offers.Count, "nomes exatos; lotes iguais preservados");
        AssertEqual(2, result.PagesRead, "duas páginas");
        AssertTrue(result.AllPagesRead, "varredura concluída");
        AssertEqual(10, result.Offers.First().UnitsPerMaterial, "ratio configurada");
        AssertEqual(1, result.Offers.Single(o => o.ItemName == "Roda").UnitsPerMaterial, "pronta sem conversão");
    }

    private static void TestInvalidConversion()
    {
        try { WheelCatalog(ratio: 0); }
        catch (InvalidDataException) { return; }
        throw new Exception("Conversão zero deveria ser rejeitada.");
    }

    private static void TestConsolidatedInventory()
    {
        var catalog = BuildTestCatalog(); var category = catalog.GetCategory("milenar");
        var selected = new HashSet<string> { "bota", "luva" };
        var allocated = SharedInventory.Allocate(catalog, category, selected,
            new Dictionary<string, int> { ["m1"] = 4 });
        AssertEqual(3, allocated.GetOwned("bota", "m1"), "primeira peça recebe 3");
        AssertEqual(1, allocated.GetOwned("luva", "m1"), "segunda recebe apenas a sobra");
        AssertEqual(2, QuoteCalculator.CalculateMissing(3, allocated.GetOwned("luva", "m1")), "faltam 2, sem duplicar estoque");
        var none = SharedInventory.Allocate(catalog, category, new HashSet<string>(), new Dictionary<string, int> { ["m1"] = 4 });
        AssertEqual(0, none.GetOwnedSnapshot().Count, "nenhuma peça não consome estoque");
    }

    private static void TestConsolidatedExcess()
    {
        var catalog = BuildTestCatalog(); var category = catalog.GetCategory("milenar");
        var state = SharedInventory.Allocate(catalog, category, new HashSet<string> { "bota", "luva" },
            new Dictionary<string, int> { ["m1"] = 100, ["m2"] = -10 });
        AssertEqual(3, state.GetOwned("bota", "m1"), "excesso limitado à necessidade");
        AssertEqual(3, state.GetOwned("luva", "m1"), "restante também limitado");
        AssertEqual(0, state.GetOwned("bota", "m2"), "estoque negativo sanitizado");
    }

    private static void TestAppRecipesFileLoads()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "CotacaoForja.sln")))
            dir = dir.Parent;
        AssertTrue(dir is not null, "CotacaoForja.sln não encontrado a partir do diretório de testes");
        var path = Path.Combine(dir!.FullName, "CotacaoForja", "Data", "receitas.json");
        var catalog = JsonRecipeCatalog.LoadFromFile(path);
        AssertEqual(4, catalog.Equipments.Count, "4 equipamentos");
        AssertEqual(2, catalog.Categories.Count, "2 categorias");

        var milenar = catalog.GetCategory("milenar");
        AssertTrue(milenar.IsDataConfirmed, "Milenar deve estar confirmado");
        AssertEqual(10, milenar.MaterialIds.Count, "Milenar tem 10 materiais");
        AssertEqual(400, catalog.GetRequiredQuantity("milenar", "bota", "anel_crepusculo"), "bota anel");
        AssertEqual(10, catalog.GetRequiredQuantity("milenar", "peitoral", "roda_destino"), "peitoral roda");
        AssertEqual(200, catalog.GetRequiredQuantity("milenar", "peitoral", "cinzas_ilusao"), "peitoral cinzas");
        AssertEqual(20, catalog.GetRequiredQuantity("milenar", "peitoral", "morte_demonio"), "peitoral morte");
        AssertEqual(200, catalog.GetRequiredQuantity("milenar", "calca", "lamina_demoniaca"), "calca lamina");
        AssertEqual(20, catalog.GetRequiredQuantity("milenar", "calca", "absurdo_senhora"), "calca absurdo");
        AssertEqual(200, catalog.GetRequiredQuantity("milenar", "bota", "gloria_soberano"), "bota gloria");
        AssertEqual(20, catalog.GetRequiredQuantity("milenar", "bota", "mascara_tsu"), "bota mascara");
        AssertEqual(200, catalog.GetRequiredQuantity("milenar", "luva", "malicia_conselheiro"), "luva malicia");
        AssertEqual(20, catalog.GetRequiredQuantity("milenar", "luva", "lamento_dinastia"), "luva lamento");
        AssertEqual(0, catalog.GetRequiredQuantity("milenar", "bota", "cinzas_ilusao"), "bota nao usa cinzas");

        var sagrado = catalog.GetCategory("sagrado");
        AssertTrue(sagrado.IsDataConfirmed, "Sagrado deve estar confirmado");
        AssertEqual(18, sagrado.MaterialIds.Count, "Sagrado tem 18 materiais");
        AssertEqual(800, catalog.GetRequiredQuantity("sagrado", "peitoral", "anel_crepusculo"), "sagrado peitoral anel");
        AssertEqual(400, catalog.GetRequiredQuantity("sagrado", "peitoral", "cinzas_ilusao"), "sagrado peitoral cinzas");
        AssertEqual(40, catalog.GetRequiredQuantity("sagrado", "peitoral", "morte_demonio"), "sagrado peitoral morte");
        AssertEqual(10, catalog.GetRequiredQuantity("sagrado", "peitoral", "roda_destino"), "sagrado peitoral roda");
        AssertEqual(320, catalog.GetRequiredQuantity("sagrado", "peitoral", "asas_soberano"), "sagrado peitoral asas");
        AssertEqual(35, catalog.GetRequiredQuantity("sagrado", "peitoral", "coracao_chungyun"), "sagrado peitoral coracao");
        AssertEqual(10, catalog.GetRequiredQuantity("sagrado", "peitoral", "esmeralda_princesa"), "sagrado peitoral esmeralda");
        AssertEqual(320, catalog.GetRequiredQuantity("sagrado", "calca", "espirito_chungyun"), "sagrado calca espirito");
        AssertEqual(35, catalog.GetRequiredQuantity("sagrado", "calca", "arco_soberano"), "sagrado calca arco");
        AssertEqual(320, catalog.GetRequiredQuantity("sagrado", "bota", "beijo_senhora"), "sagrado bota beijo");
        AssertEqual(35, catalog.GetRequiredQuantity("sagrado", "bota", "cetro_soberano"), "sagrado bota cetro");
        AssertEqual(320, catalog.GetRequiredQuantity("sagrado", "luva", "asas_soberano"), "sagrado luva asas");
        AssertEqual(35, catalog.GetRequiredQuantity("sagrado", "luva", "esplendor_nemen"), "sagrado luva esplendor");
        var esmeralda = catalog.GetMaterial("esmeralda_princesa");
        AssertEqual(10, esmeralda.Conversions!.Single().UnitsPerMaterial, "esmeralda 10 fragmentos");
    }

    private static void TestAppVersionParser()
    {
        AssertEqual(new Version(1, 2, 0, 0), AppVersion.Parse("v1.2.0"), "tag com prefixo v");
        AssertEqual(new Version(1, 2, 0, 0), AppVersion.Parse("1.2.0+abc"), "metadados de commit são ignorados");
        AssertEqual("v1.2.0", AppVersion.FormatDisplay(new Version(1, 2, 0, 0)), "exibição com prefixo v");
        AssertTrue(AppVersion.Parse("v1.3.0-beta") is null, "pré-lançamento é rejeitado");
        AssertTrue(AppVersion.IsNewer(new Version(1, 2, 1, 0), new Version(1, 2, 0, 0)), "versão remota maior");
        AssertTrue(!AppVersion.IsNewer(new Version(1, 2, 0, 0), new Version(1, 2, 0, 0)), "mesma versão não é atualização");
    }

    private static void TestGitHubReleaseParserNewer()
    {
        const string json = """
            {
              "tag_name": "v1.2.0",
              "draft": false,
              "prerelease": false,
              "html_url": "https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/tag/v1.2.0",
              "body": "Correções de cotação"
            }
            """;
        var result = GitHubReleaseParser.ParseLatestRelease(json, new Version(1, 0, 0, 0));
        AssertTrue(result.UpdateAvailable && result.Release is not null, "release mais nova deve ser detectada");
        AssertEqual("v1.2.0", result.Release!.DisplayVersion, "versão exibida da release");
        AssertEqual("Correções de cotação", result.Release.Notes, "notas da release");
        AssertTrue(GitHubReleaseParser.IsAllowedReleaseUrl(result.Release.ReleaseUrl), "URL da release deve ser do GitHub");
    }

    private static void TestGitHubReleaseParserIgnored()
    {
        const string currentJson = """
            {
              "tag_name": "v1.0.0",
              "draft": false,
              "prerelease": false,
              "html_url": "https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/tag/v1.0.0",
              "body": "Atual"
            }
            """;
        AssertTrue(!GitHubReleaseParser.ParseLatestRelease(currentJson, new Version(1, 0, 0, 0)).UpdateAvailable,
            "mesma tag não oferece atualização");

        var draftJson = currentJson.Replace("\"draft\": false", "\"draft\": true")
            .Replace("v1.0.0", "v1.1.0");
        AssertTrue(!GitHubReleaseParser.ParseLatestRelease(draftJson, new Version(1, 0, 0, 0)).UpdateAvailable,
            "rascunho é ignorado");

        var untrustedJson = currentJson.Replace("v1.0.0", "v1.1.0")
            .Replace("https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/tag/v1.1.0", "https://evil.example/release");
        var untrusted = GitHubReleaseParser.ParseLatestRelease(untrustedJson, new Version(1, 0, 0, 0));
        AssertTrue(untrusted.UpdateAvailable, "tag mais nova continua válida");
        AssertEqual(GitHubReleaseParser.LatestReleasePageUrl, untrusted.Release!.ReleaseUrl,
            "URL fora do GitHub cai no endereço padrão da release");
        AssertTrue(!GitHubReleaseParser.IsAllowedReleaseUrl("http://github.com/MarcosEduard0/PerfectWorldConsiguinacao"),
            "HTTP simples é rejeitado");
    }

    private static void TestGitHubReleaseParserInstallableAsset()
    {
        var sampleHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes("cotacao-test"))).ToLowerInvariant();
        var json = $$"""
            {
              "tag_name": "v1.2.0",
              "draft": false,
              "prerelease": false,
              "html_url": "https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/tag/v1.2.0",
              "body": "Atualização automática",
              "assets": [
                {
                  "name": "CotacaoForja.exe",
                  "size": 134663211,
                  "digest": "sha256:{{sampleHash}}",
                  "browser_download_url": "https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/download/v1.2.0/CotacaoForja.exe"
                },
                {
                  "name": "CotacaoForja.exe.sha256",
                  "size": 83,
                  "browser_download_url": "https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/download/v1.2.0/CotacaoForja.exe.sha256"
                }
              ]
            }
            """;
        var result = GitHubReleaseParser.ParseLatestRelease(json, new Version(1, 0, 1, 0));
        AssertTrue(result.UpdateAvailable && result.Release is not null, "release com exe deve ser detectada");
        AssertTrue(result.Release!.HasInstallableAsset, "exe e checksum devem ficar disponíveis para instalação");
        AssertEqual(sampleHash, result.Release.ExpectedSha256, "digest SHA-256 do exe");
        AssertEqual(134663211, result.Release.Size, "tamanho do exe");
        AssertTrue(GitHubReleaseParser.IsAllowedReleaseUrl(result.Release.DownloadUrl), "URL do exe deve ser do GitHub");
        AssertTrue(GitHubReleaseParser.IsAllowedReleaseUrl(result.Release.ChecksumUrl), "URL do checksum deve ser do GitHub");

        var untrusted = json.Replace(
            "https://github.com/MarcosEduard0/PerfectWorldConsiguinacao/releases/download",
            "https://evil.example/download");
        var untrustedResult = GitHubReleaseParser.ParseLatestRelease(untrusted, new Version(1, 0, 1, 0));
        AssertTrue(untrustedResult.UpdateAvailable, "tag mais nova continua visível");
        AssertTrue(!untrustedResult.Release!.HasInstallableAsset, "URL fora do GitHub não libera instalação automática");
    }

    private static void TestAppSelfUpdateHelpers()
    {
        var sampleHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes("cotacao-test"))).ToLowerInvariant();
        AssertEqual(sampleHash, AppSelfUpdate.ParseDigest("sha256:" + sampleHash.ToUpperInvariant()), "digest GitHub");
        AssertTrue(AppSelfUpdate.ParseDigest("md5:1234") is null, "digest que não é SHA-256 é rejeitado");
        AssertEqual(sampleHash, AppSelfUpdate.ParseSha256Asset($"{sampleHash}  CotacaoForja.exe\n"), "linha do arquivo sha256");
        AssertEqual(sampleHash, AppSelfUpdate.ParseSha256Asset($"outro  outro.exe\n{sampleHash} *CotacaoForja.exe\n"),
            "marcador binário do sha256");
        AssertTrue(AppSelfUpdate.ParseSha256Asset("nao-e-hash  CotacaoForja.exe") is null, "sha256 inválido é rejeitado");

        var tempDir = Path.Combine(Path.GetTempPath(), $"cotacao-self-update-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        try
        {
            var exePath = Path.Combine(tempDir, "CotacaoForja.exe");
            File.WriteAllText(exePath, "cotacao-test");
            AssertTrue(AppSelfUpdate.CanSelfUpdate(exePath), "exe único permite atualização automática");
            File.WriteAllText(Path.Combine(tempDir, "CotacaoForja.dll"), "dll");
            AssertTrue(!AppSelfUpdate.CanSelfUpdate(exePath), "build com DLL ao lado bloqueia a troca do exe");
            AssertTrue(!AppSelfUpdate.CanSelfUpdate(Path.Combine(tempDir, "dotnet.exe")), "host dotnet não se atualiza");
            AssertTrue(AppSelfUpdate.VerifyFileSha256(exePath, sampleHash), "hash do arquivo de teste confere");
            var script = AppSelfUpdate.BuildApplyScript(1234, exePath, exePath + ".new");
            AssertTrue(script.Contains("$targetPid = 1234"), "script espera o processo atual");
            AssertTrue(script.Contains("CotacaoForja.exe"), "script troca o exe publicado");
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { /* limpeza de teste */ }
        }
    }

    private static void TestClientDisplayText()
    {
        var withNick = new ClientProcessOption(27032, 1, "Coitadinho", 10880, true, true);
        var emptyNick = new ClientProcessOption(27032, 1, "   ", 0, true, false);
        var nullNick = new ClientProcessOption(9999, 0, null, 0, false, false);

        AssertEqual("Coitadinho", withNick.DisplayText, "nick deve ser exibido sozinho");
        AssertEqual("PID 27032", emptyNick.DisplayText, "espaço vazio usa PID");
        AssertEqual("PID 9999", nullNick.DisplayText, "nick nulo usa PID");
        AssertTrue(!string.IsNullOrWhiteSpace(nullNick.DisplayText), "seletor nunca fica sem texto");
        AssertEqual("Coitadinho", withNick.ToString(), "ToString do item usa o nick");
        AssertEqual("PID 9999", nullNick.ToString(), "ToString do item usa PID quando não há nick");
    }

    private sealed class SyncProgress(Action<QuoteProgress> handler) : IProgress<QuoteProgress>
    {
        public void Report(QuoteProgress value) => handler(value);
    }
}
