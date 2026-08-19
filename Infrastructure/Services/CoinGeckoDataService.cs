using System.Net.Http.Json;
using System.Text.Json.Serialization;
using BloombergTerminal.Core.Interfaces;
using BloombergTerminal.Core.Models;

namespace BloombergTerminal.Infrastructure.Services;

public class CoinGeckoDataService : IMarketDataService
{
    private readonly HttpClient _httpClient;
    private MarketSummary? _cachedSummary;
    private DateTime _lastFetchTime = DateTime.MinValue;
    private readonly TimeSpan _cacheDuration = TimeSpan.FromSeconds(30);

    public CoinGeckoDataService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("BloombergTerminalDotNet/1.0");

        // Optional API key support from Environment Variable
        var apiKey = Environment.GetEnvironmentVariable("COINGECKO_API_KEY") 
                  ?? Environment.GetEnvironmentVariable("CG_DEMO_API_KEY");
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("x-cg-demo-api-key", apiKey);
        }
    }

    public async Task<MarketSummary> GetMarketSummaryAsync(CancellationToken cancellationToken = default)
    {
        // Return cached summary if within 30-second TTL window
        if (_cachedSummary != null && (DateTime.Now - _lastFetchTime) < _cacheDuration)
        {
            _cachedSummary.StatusMessage = $"🟢 REST API (Cache {30 - (int)(DateTime.Now - _lastFetchTime).TotalSeconds}s)";
            return _cachedSummary;
        }

        var url = "https://api.coingecko.com/api/v3/coins/markets?vs_currency=usd&ids=bitcoin,ethereum,solana,ripple,cardano,avalanche-2,polkadot,chainlink&order=market_cap_desc&per_page=10&page=1&sparkline=true&price_change_percentage=24h";

        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<CoinGeckoMarketDto>>(url, cancellationToken);
            if (response == null || response.Count == 0)
            {
                throw new InvalidOperationException("API CoinGecko retornou dados vazios.");
            }

            var assets = new List<AssetQuote>();
            foreach (var dto in response)
            {
                var history = new List<HistoricalDataPoint>();
                if (dto.Sparkline7d?.Prices != null && dto.Sparkline7d.Prices.Count > 0)
                {
                    var now = DateTime.Now;
                    var stepMinutes = (7 * 24 * 60) / dto.Sparkline7d.Prices.Count;
                    for (int i = 0; i < dto.Sparkline7d.Prices.Count; i++)
                    {
                        history.Add(new HistoricalDataPoint(now.AddMinutes(-(dto.Sparkline7d.Prices.Count - i) * stepMinutes), dto.Sparkline7d.Prices[i]));
                    }
                }

                var currentPrice = dto.CurrentPrice ?? 0m;
                var change24hPercent = dto.PriceChangePercentage24h ?? 0m;
                var change24hAbs = currentPrice * (change24hPercent / 100m);

                var prices = history.Select(h => h.Price).ToList();
                var rsi = CalculateRsi(prices);
                var sma20 = prices.Count >= 20 ? prices.TakeLast(20).Average() : currentPrice;
                var sma50 = prices.Count >= 50 ? prices.TakeLast(50).Average() : currentPrice;

                assets.Add(new AssetQuote
                {
                    Id = dto.Id,
                    Symbol = dto.Symbol.ToUpperInvariant(),
                    Name = dto.Name,
                    CurrentPrice = currentPrice,
                    Change24hPercent = Math.Round(change24hPercent, 2),
                    Change24hAbsolute = Math.Round(change24hAbs, 4),
                    High24h = dto.High24h ?? currentPrice,
                    Low24h = dto.Low24h ?? currentPrice,
                    Volume24h = dto.TotalVolume ?? 0m,
                    MarketCap = dto.MarketCap ?? 0m,
                    RSI14 = Math.Round(rsi, 1),
                    SMA20 = Math.Round(sma20, 2),
                    SMA50 = Math.Round(sma50, 2),
                    History = history
                });
            }

            _cachedSummary = new MarketSummary
            {
                ProviderName = "CoinGecko Public API",
                IsMockFallback = false,
                LastUpdated = DateTime.Now,
                GlobalMarketCap = assets.Sum(a => a.MarketCap),
                Global24hVolume = assets.Sum(a => a.Volume24h),
                StatusMessage = "Conexão remota ativa via REST HTTP",
                Assets = assets
            };

            _lastFetchTime = DateTime.Now;
            return _cachedSummary;
        }
        catch (HttpRequestException ex) when (_cachedSummary != null)
        {
            // Silent fallback to last known valid cache on rate-limit or network hiccup
            _cachedSummary.StatusMessage = $"🟢 REST API (Mantido Cache - {ex.StatusCode})";
            return _cachedSummary;
        }
    }

    public async Task<List<HistoricalDataPoint>> GetAssetHistoryAsync(string assetId, CancellationToken cancellationToken = default)
    {
        var summary = await GetMarketSummaryAsync(cancellationToken);
        var asset = summary.Assets.FirstOrDefault(a => a.Id.Equals(assetId, StringComparison.OrdinalIgnoreCase));
        return asset?.History ?? new List<HistoricalDataPoint>();
    }

    private static decimal CalculateRsi(List<decimal> prices, int period = 14)
    {
        if (prices.Count <= period) return 50m;

        decimal gains = 0m;
        decimal losses = 0m;

        for (int i = prices.Count - period; i < prices.Count; i++)
        {
            var diff = prices[i] - prices[i - 1];
            if (diff >= 0) gains += diff;
            else losses += Math.Abs(diff);
        }

        if (losses == 0m) return 100m;
        var rs = (gains / period) / (losses / period);
        return 100m - (100m / (1m + rs));
    }

    private class CoinGeckoMarketDto
    {
        [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
        [JsonPropertyName("symbol")] public string Symbol { get; set; } = string.Empty;
        [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
        [JsonPropertyName("current_price")] public decimal? CurrentPrice { get; set; }
        [JsonPropertyName("price_change_percentage_24h")] public decimal? PriceChangePercentage24h { get; set; }
        [JsonPropertyName("high_24h")] public decimal? High24h { get; set; }
        [JsonPropertyName("low_24h")] public decimal? Low24h { get; set; }
        [JsonPropertyName("total_volume")] public decimal? TotalVolume { get; set; }
        [JsonPropertyName("market_cap")] public decimal? MarketCap { get; set; }
        [JsonPropertyName("sparkline_in_7d")] public SparklineDto? Sparkline7d { get; set; }
    }

    private class SparklineDto
    {
        [JsonPropertyName("price")] public List<decimal>? Prices { get; set; }
    }
}
