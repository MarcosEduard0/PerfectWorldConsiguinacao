using System.Text.Json;
using CotacaoForja.Core.Catalog;
using CotacaoForja.GameClient;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;
using CotacaoForja.Core.State;

// Padrão somente leitura. Navegação normal exige AMBAS as opções explícitas.
var navigate = args.Length == 6 && args[4] == "--percorrer" && args[5] == "--executar";
var compare = args.Length == 6 && args[4] == "--comparar" && args[5] == "--executar";
if ((args.Length != 4 && !navigate && !compare) || !int.TryParse(args[0], out var pid))
{
    Console.Error.WriteLine("Uso: <PID> <receitas.json> <materialId> <saida.json> [--percorrer --executar]");
    return 2;
}

var root = new DirectoryInfo(AppContext.BaseDirectory);
while (root is not null && !File.Exists(Path.Combine(root.FullName, "HANDOFF.md")))
    root = root.Parent;
if (root is null)
    throw new InvalidOperationException("Raiz do projeto não encontrada.");
var output = Path.GetFullPath(args[3]);
var relative = Path.GetRelativePath(root.FullName, output);
if (Path.IsPathRooted(relative) || relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar))
    throw new InvalidOperationException("A evidência deve ficar no projeto.");
if (File.Exists(output))
    throw new IOException("Saída já existe; preservar a evidência anterior.");

var catalog = JsonRecipeCatalog.LoadFromFile(args[1]);
var material = catalog.GetMaterial(args[2]);
object result;
var success = false;
MarketSnapshot? completedBuy = null;
try
{
    using var memory = new ProcessMemoryReader(pid);
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(navigate || compare ? 90 : 5));
    var reader = new ConsignmentReader();
    MarketSnapshot snapshot;
    object? quote = null;
    if (compare)
    {
        var market = new PwMarketClient();
        market.SelectClient(pid, memory.CreationFileTime);
        await market.FocusSelectedClientAsync(timeout.Token);
        var buy = await market.QueryBuyOffersAsync(material, timeout.Token);
        completedBuy = buy;
        var sell = await market.QuerySellOffersAsync(material, timeout.Token);
        var accepted = LowestPricePolicy.FilterOffers(buy.Offers, "comprando");
        var groups = buy.Offers.GroupBy(o => (o.ItemName, o.UnitsPerMaterial)).Where(group => group.Any(o => o.UnitPriceCoins > 0)).Select(group =>
        {
            var sorted = group.Where(o => o.UnitPriceCoins > 0).Select(o => (decimal)o.UnitPriceCoins).OrderBy(p => p).ToArray();
            decimal Median(decimal[] data) => data.Length % 2 == 1 ? data[data.Length / 2] :
                (data[data.Length / 2 - 1] + data[data.Length / 2]) / 2m;
            var median = Median(sorted);
            var mad = Median(sorted.Select(p => Math.Abs(p - median)).OrderBy(p => p).ToArray());
            var logs = sorted.Select(p => LowestPricePolicy.TransformPrice((long)p)).OrderBy(p => p).ToArray();
            var logMedian = Median(logs);
            var logMad = Median(logs.Select(p => Math.Abs(p - logMedian)).OrderBy(p => p).ToArray());
            return new { group.Key, Prices = sorted, RawMedian = median, RawMAD = mad,
                RawLegacyScores = sorted.Select(p => LowestPricePolicy.ModifiedZScoreFactor * (p - median) / Math.Max(mad, 1m)).ToArray(),
                LogMedian = logMedian, LogMAD = logMad,
                ModifiedLogScores = logs.Select(p => LowestPricePolicy.ModifiedZScore(p, logMedian, logMad)).ToArray() };
        }).ToArray();
        quote = new { Buy = buy, Sell = sell, AcceptedBuy = accepted, Statistics = groups,
            note = "Uma consulta por aba, sem compras/vendas/forja. Registra resultado aceito pelo algoritmo da compilação atual." };
        snapshot = sell;
    }
    else if (navigate)
    {
        using var process = System.Diagnostics.Process.GetProcessById(pid);
        snapshot = await new ConsignmentNavigator(reader).SearchSellOffersAsync(
            memory, process.MainWindowHandle, material, timeout.Token);
        var state = new CategoryState();
        var category = catalog.GetCategory("milenar");
        foreach (var id in category.MaterialIds.Where(id => id != material.Id))
            state.SetOwned("bota", id, catalog.GetRequiredQuantity(category.Id, "bota", id));
        quote = new QuoteCalculator().Calculate(catalog, category, new HashSet<string> { "bota" }, state,
            new Dictionary<string, MarketSnapshot> { [material.Id] = snapshot });
    }
    else
    {
        var page = await reader.CaptureStablePageAsync(memory, material.ExpectedOfferName, timeout.Token);
        snapshot = page.Snapshot;
    }
    success = true;
    result = new
    {
        success, capturedUtc = DateTimeOffset.UtcNow, pid, material.Id, material.ExpectedOfferName,
        profileSha256 = memory.Sha256, Snapshot = snapshot, Quote = quote,
        FinalPaging = reader.ReadPagingState(memory, memory.ReadIdentity()),
        mechanism = navigate || compare ? "Pesquisa e paginação por controles normais; sem transações." :
            "OpenProcess(0x1010) + ReadProcessMemory; nenhuma entrada enviada."
    };
}
catch (Exception ex)
{
    result = new
    {
        success, capturedUtc = DateTimeOffset.UtcNow, pid, material.Id, material.ExpectedOfferName,
        errorType = ex.GetType().Name, error = ex.Message,
        PartialBuy = completedBuy,
        mechanism = navigate || compare ? "Navegação solicitada; resultado interrompido, não reenviar automaticamente." :
            "Diagnóstico somente leitura; nenhuma entrada enviada."
    };
}
Directory.CreateDirectory(Path.GetDirectoryName(output)!);
var json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText(output, json);
Console.WriteLine(json);
return success ? 0 : 1;
