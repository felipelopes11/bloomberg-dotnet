namespace BloombergTerminal.Core.Models;

public class AssetQuote
{
    public required string Id { get; set; }
    public required string Symbol { get; set; }
    public required string Name { get; set; }
    public decimal CurrentPrice { get; set; }
    public decimal Change24hPercent { get; set; }
    public decimal Change24hAbsolute { get; set; }
    public decimal High24h { get; set; }
    public decimal Low24h { get; set; }
    public decimal Volume24h { get; set; }
    public decimal MarketCap { get; set; }
    public decimal RSI14 { get; set; }
    public decimal SMA20 { get; set; }
    public decimal SMA50 { get; set; }
    public List<HistoricalDataPoint> History { get; set; } = new();

    public string FormattedPrice => CurrentPrice switch
    {
        >= 1000 => $"${CurrentPrice:N2}",
        >= 1 => $"${CurrentPrice:N2}",
        _ => $"${CurrentPrice:N4}"
    };

    public string FormattedChange => Change24hPercent >= 0 
        ? $"+{Change24hPercent:F2}%" 
        : $"{Change24hPercent:F2}%";
}
