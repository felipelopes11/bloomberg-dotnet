using BloombergTerminal.Core.Interfaces;
using BloombergTerminal.Core.Models;

namespace BloombergTerminal.Infrastructure.Services;

public class MockDataService : IMarketDataService
{
    private static readonly Random _random = new();
    private readonly Dictionary<string, (string Name, string Symbol, decimal BasePrice, decimal Volatility)> _baseAssets = new()
    {
        ["bitcoin"] = ("Bitcoin", "BTC", 94250.00m, 0.015m),
        ["ethereum"] = ("Ethereum", "ETH", 3480.50m, 0.020m),
        ["solana"] = ("Solana", "SOL", 185.30m, 0.035m),
        ["petrobras"] = ("Petrobras (PETR4)", "PETR4", 38.45m, 0.012m),
        ["vale"] = ("Vale S.A. (VALE3)", "VALE3", 62.10m, 0.010m),
        ["nvidia"] = ("NVIDIA Corp.", "NVDA", 132.80m, 0.025m),
        ["apple"] = ("Apple Inc.", "AAPL", 224.50m, 0.008m),
        ["ripple"] = ("XRP", "XRP", 2.35m, 0.040m)
    };

    private readonly Dictionary<string, decimal> _currentPrices = new();

    public MockDataService()
    {
        foreach (var (id, data) in _baseAssets)
        {
            _currentPrices[id] = data.BasePrice;
        }
    }

    public Task<MarketSummary> GetMarketSummaryAsync(CancellationToken cancellationToken = default)
    {
        var assets = new List<AssetQuote>();

        foreach (var (id, data) in _baseAssets)
        {
            // Simulate realistic micro price tick movement (Random Walk)
            var currentPrice = _currentPrices[id];
            var deltaPercent = (decimal)(_random.NextDouble() * 0.01 - 0.0048); // slightly random
            currentPrice = Math.Round(currentPrice * (1 + deltaPercent), 4);
            _currentPrices[id] = currentPrice;

            var change24hPercent = (decimal)((_random.NextDouble() * 8.0) - 3.5);
            var change24hAbs = currentPrice * (change24hPercent / 100m);
            var high24h = currentPrice * (1 + (decimal)_random.NextDouble() * 0.03m);
            var low24h = currentPrice * (1 - (decimal)_random.NextDouble() * 0.03m);
            var volume = currentPrice * _random.Next(500_000, 50_000_000);
            var mcap = currentPrice * _random.Next(10_000_000, 1_000_000_000);

            // Technical indicators simulation
            var rsi = (decimal)(35 + _random.NextDouble() * 35); // 35 - 70 RSI
            var sma20 = currentPrice * (1 + (decimal)(_random.NextDouble() * 0.04 - 0.02));
            var sma50 = currentPrice * (1 + (decimal)(_random.NextDouble() * 0.06 - 0.03));

            var history = GenerateHistory(currentPrice, 24);

            assets.Add(new AssetQuote
            {
                Id = id,
                Symbol = data.Symbol,
                Name = data.Name,
                CurrentPrice = currentPrice,
                Change24hPercent = Math.Round(change24hPercent, 2),
                Change24hAbsolute = Math.Round(change24hAbs, 4),
                High24h = Math.Round(high24h, 2),
                Low24h = Math.Round(low24h, 2),
                Volume24h = Math.Round(volume, 0),
                MarketCap = Math.Round(mcap, 0),
                RSI14 = Math.Round(rsi, 1),
                SMA20 = Math.Round(sma20, 2),
                SMA50 = Math.Round(sma50, 2),
                History = history
            });
        }

        var totalMcap = assets.Sum(a => a.MarketCap);
        var totalVol = assets.Sum(a => a.Volume24h);

        return Task.FromResult(new MarketSummary
        {
            ProviderName = "Simulated Engine (Offline Mock)",
            IsMockFallback = true,
            LastUpdated = DateTime.Now,
            GlobalMarketCap = totalMcap,
            Global24hVolume = totalVol,
            StatusMessage = "Modo de simulação ativado (Alta Precisão)",
            Assets = assets
        });
    }

    public Task<List<HistoricalDataPoint>> GetAssetHistoryAsync(string assetId, CancellationToken cancellationToken = default)
    {
        var basePrice = _currentPrices.TryGetValue(assetId, out var price) ? price : 100m;
        return Task.FromResult(GenerateHistory(basePrice, 30));
    }

    private static List<HistoricalDataPoint> GenerateHistory(decimal currentPrice, int points)
    {
        var list = new List<HistoricalDataPoint>();
        var now = DateTime.Now;
        var tempPrice = currentPrice;

        for (int i = points - 1; i >= 0; i--)
        {
            var noise = (decimal)(_random.NextDouble() * 0.04 - 0.019);
            tempPrice *= (1 + noise);
            list.Add(new HistoricalDataPoint(now.AddHours(-i), Math.Round(tempPrice, 4)));
        }

        return list;
    }
}
