using System.Text.Json;
using CotacaoForja.Core.Catalog;
using CotacaoForja.GameClient;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.Services;
using CotacaoForja.Core.State;

// Padrão somente leitura. Navegação normal exige AMBAS as opções explícitas.
var navigate = args.Length == 6 && args[4] == "--percorrer" && args[5] == "--executar";
if ((args.Length != 4 && !navigate) || !int.TryParse(args[0], out var pid))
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
try
{
    using var memory = new ProcessMemoryReader(pid);
    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(navigate ? 60 : 5));
    var reader = new ConsignmentReader();
    MarketSnapshot snapshot;
    object? quote = null;
    if (navigate)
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
        mechanism = navigate ? "Pesquisa e paginação por controles normais; sem transações." :
            "OpenProcess(0x1010) + ReadProcessMemory; nenhuma entrada enviada."
    };
}
catch (Exception ex)
{
    result = new
    {
        success, capturedUtc = DateTimeOffset.UtcNow, pid, material.Id, material.ExpectedOfferName,
        errorType = ex.GetType().Name, error = ex.Message,
        mechanism = navigate ? "Navegação solicitada; resultado interrompido, não reenviar automaticamente." :
            "Diagnóstico somente leitura; nenhuma entrada enviada."
    };
}
Directory.CreateDirectory(Path.GetDirectoryName(output)!);
var json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText(output, json);
Console.WriteLine(json);
return success ? 0 : 1;
