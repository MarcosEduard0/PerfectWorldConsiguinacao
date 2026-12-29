using CotacaoForja.Core.Catalog;
using CotacaoForja.Core.Models;
using CotacaoForja.Core.State;

namespace CotacaoForja.Core.Services;

public sealed class QuoteCoordinator
{
    private readonly IRecipeCatalog _catalog;
    private readonly IMarketClient _marketClient;
    private readonly QuoteCalculator _calculator;

    public QuoteCoordinator(
        IRecipeCatalog catalog,
        IMarketClient marketClient,
        QuoteCalculator calculator)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
        _marketClient = marketClient ?? throw new ArgumentNullException(nameof(marketClient));
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
    }

    public async Task<CategoryQuoteResult> ExecuteAsync(
        CategoryDefinition category,
        IReadOnlySet<string> selectedEquipmentIds,
        CategoryState state,
        IProgress<QuoteProgress>? progress = null,
        CancellationToken cancellationToken = default,
        QuoteMode mode = QuoteMode.TotalSelling)
    {
        ArgumentNullException.ThrowIfNull(category);
        ArgumentNullException.ThrowIfNull(selectedEquipmentIds);
        ArgumentNullException.ThrowIfNull(state);

        if (selectedEquipmentIds.Count == 0)
            throw new InvalidOperationException("Selecione ao menos um equipamento para calcular a cotação.");

        if (!category.IsDataConfirmed)
            throw new InvalidOperationException(
                category.DataNote ?? $"Os dados reais das receitas da categoria '{category.Name}' ainda não foram configurados.");

        if (!Enum.IsDefined(mode)) throw new ArgumentOutOfRangeException(nameof(mode));
        cancellationToken.ThrowIfCancellationRequested();
        await _marketClient.FocusSelectedClientAsync(cancellationToken).ConfigureAwait(false);

        var materialsToQuery = _calculator.GetDistinctMaterialsToQuery(
            _catalog,
            category,
            selectedEquipmentIds,
            state);

        var snapshots = new Dictionary<string, MarketSnapshot>(StringComparer.OrdinalIgnoreCase);

        if (materialsToQuery.Count > 0)
        {
            progress?.Report(new QuoteProgress(0, materialsToQuery.Count + 1, "Verificando janela de pesquisa de itens..."));

            var windowStatus = await _marketClient.CheckSearchWindowStatusAsync(cancellationToken)
                .ConfigureAwait(false);

            if (!windowStatus.IsSearchWindowOpen)
            {
                if (windowStatus.IsProcessFound && windowStatus.IsBuildSupported)
                {
                    progress?.Report(new QuoteProgress(0, materialsToQuery.Count + 1, "Abrindo Loja de Consignação..."));
                    windowStatus = await _marketClient.EnsureConsignmentOpenAsync(cancellationToken).ConfigureAwait(false);
                }
            }
            if (!windowStatus.IsSearchWindowOpen)
                throw new InvalidOperationException(windowStatus.Message);

            for (var i = 0; i < materialsToQuery.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var materialId = materialsToQuery[i];
                var material = _catalog.GetMaterial(materialId);

                progress?.Report(new QuoteProgress(
                    i + 1,
                    materialsToQuery.Count + 1,
                    $"Pesquisando {material.Name} ({i + 1}/{materialsToQuery.Count})..."));

                MarketSnapshot snapshot;
                if (mode == QuoteMode.LowestPrice)
                {
                    snapshot = await _marketClient.QueryBuyOffersAsync(material, cancellationToken).ConfigureAwait(false);
                    if (snapshot.Side != "comprando")
                        throw new InvalidOperationException("A consulta de Comprando retornou outra aba.");
                    if (LowestPricePolicy.FilterOffers(snapshot.Offers, snapshot.Side).Count == 0)
                    {
                        snapshot = await _marketClient.QuerySellOffersAsync(material, cancellationToken).ConfigureAwait(false);
                        if (snapshot.Side != "vendendo")
                            throw new InvalidOperationException("A alternativa de Vendendo retornou outra aba.");
                    }
                }
                else
                {
                    snapshot = await _marketClient.QuerySellOffersAsync(material, cancellationToken).ConfigureAwait(false);
                    if (snapshot.Side != "vendendo")
                        throw new InvalidOperationException("A consulta de Vendendo retornou outra aba.");
                }

                snapshots[materialId] = snapshot;
            }
        }

        progress?.Report(new QuoteProgress(1, 1, "Calculando custos..."));

        var result = _calculator.Calculate(
            _catalog,
            category,
            selectedEquipmentIds,
            state,
            snapshots, mode: mode);

        return result;
    }
}
