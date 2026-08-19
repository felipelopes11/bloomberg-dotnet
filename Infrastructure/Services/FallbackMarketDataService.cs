using BloombergTerminal.Core.Interfaces;
using BloombergTerminal.Core.Models;
using Polly;

namespace BloombergTerminal.Infrastructure.Services;

public class FallbackMarketDataService : IMarketDataService
{
    private readonly CoinGeckoDataService _primaryService;
    private readonly MockDataService _fallbackService;
    private bool _forceMock = false;

    public FallbackMarketDataService(CoinGeckoDataService primaryService, MockDataService fallbackService)
    {
        _primaryService = primaryService;
        _fallbackService = fallbackService;
    }

    public void ToggleForceMock()
    {
        _forceMock = !_forceMock;
    }

    public bool IsForceMockActive => _forceMock;

    public async Task<MarketSummary> GetMarketSummaryAsync(CancellationToken cancellationToken = default)
    {
        if (_forceMock)
        {
            var mockResult = await _fallbackService.GetMarketSummaryAsync(cancellationToken);
            mockResult.StatusMessage = "Modo MOCK forçado manualmente";
            return mockResult;
        }

        try
        {
            var pipeline = new ResiliencePipelineBuilder<MarketSummary>()
                .AddTimeout(TimeSpan.FromSeconds(5))
                .Build();

            return await pipeline.ExecuteAsync(async ct => await _primaryService.GetMarketSummaryAsync(ct), cancellationToken);
        }
        catch (Exception ex)
        {
            var fallbackData = await _fallbackService.GetMarketSummaryAsync(cancellationToken);
            var shortReason = ex.Message.Contains("429") ? "Rate Limit HTTP 429" : "Timeout/Offline";
            fallbackData.StatusMessage = $"🟡 FALLBACK SILENCIOSO ({shortReason})";
            fallbackData.IsMockFallback = true;
            return fallbackData;
        }
    }

    public async Task<List<HistoricalDataPoint>> GetAssetHistoryAsync(string assetId, CancellationToken cancellationToken = default)
    {
        if (_forceMock)
        {
            return await _fallbackService.GetAssetHistoryAsync(assetId, cancellationToken);
        }

        try
        {
            return await _primaryService.GetAssetHistoryAsync(assetId, cancellationToken);
        }
        catch
        {
            return await _fallbackService.GetAssetHistoryAsync(assetId, cancellationToken);
        }
    }
}
