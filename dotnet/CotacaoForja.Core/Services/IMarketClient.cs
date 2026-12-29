using CotacaoForja.Core.Models;

namespace CotacaoForja.Core.Services;

public interface IMarketClient
{
    Task<IReadOnlyList<ClientProcessOption>> ListClientsAsync(CancellationToken cancellationToken);

    void SelectClient(int? processId, ulong? creationFileTime = null);

    Task<SearchWindowStatus> CheckSearchWindowStatusAsync(CancellationToken cancellationToken);

    Task FocusSelectedClientAsync(CancellationToken cancellationToken);

    Task<SearchWindowStatus> EnsureConsignmentOpenAsync(CancellationToken cancellationToken);

    Task<MarketSnapshot> QueryBuyOffersAsync(
        MaterialDefinition material,
        CancellationToken cancellationToken);

    Task<MarketSnapshot> QuerySellOffersAsync(
        MaterialDefinition material,
        CancellationToken cancellationToken);
}
