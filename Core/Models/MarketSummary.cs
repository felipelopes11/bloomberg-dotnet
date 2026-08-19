namespace BloombergTerminal.Core.Models;

public class MarketSummary
{
    public required string ProviderName { get; set; }
    public bool IsMockFallback { get; set; }
    public DateTime LastUpdated { get; set; }
    public decimal GlobalMarketCap { get; set; }
    public decimal Global24hVolume { get; set; }
    public string? StatusMessage { get; set; }
    public List<AssetQuote> Assets { get; set; } = new();
}
