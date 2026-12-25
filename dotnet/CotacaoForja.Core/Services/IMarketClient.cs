using CotacaoForja.Core.Models;

namespace CotacaoForja.Core.Services;

public interface IMarketClient
{
    Task<SearchWindowStatus> CheckSearchWindowStatusAsync(CancellationToken cancellationToken);

    Task<MarketSnapshot> QuerySellOffersAsync(
        MaterialDefinition material,
        CancellationToken cancellationToken);
}
