using System.IO;
using CotacaoForja.Core.Catalog;

namespace CotacaoForja.Services;

internal static class RecipeCatalogLoader
{
    public const string EmbeddedResourceName = "CotacaoForja.Data.receitas.json";

    public static JsonRecipeCatalog LoadForStartup()
    {
        var recipesPath = Path.Combine(AppContext.BaseDirectory, "Data", "receitas.json");
        if (File.Exists(recipesPath))
            return JsonRecipeCatalog.LoadFromFile(recipesPath);

        return LoadEmbedded();
    }

    public static JsonRecipeCatalog LoadEmbedded()
    {
        var assembly = typeof(RecipeCatalogLoader).Assembly;
        using var stream = assembly.GetManifestResourceStream(EmbeddedResourceName)
            ?? throw new InvalidOperationException("Receita embutida ausente no executável.");
        using var reader = new StreamReader(stream);
        return JsonRecipeCatalog.LoadFromJson(reader.ReadToEnd());
    }
}
