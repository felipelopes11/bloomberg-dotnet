using BloombergTerminal.Core.Models;

namespace BloombergTerminal.Core.Interfaces;

public interface IMarketDataService
{
    Task<MarketSummary> GetMarketSummaryAsync(CancellationToken cancellationToken = default);
    Task<List<HistoricalDataPoint>> GetAssetHistoryAsync(string assetId, CancellationToken cancellationToken = default);
}
