using BloombergTerminal.Core.Models;
using Spectre.Console;

namespace BloombergTerminal.Presentation.Components;

public static class MetricsCardComponent
{
    public static Panel Render(AssetQuote asset)
    {
        var grid = new Grid()
            .AddColumn(new GridColumn().LeftAligned())
            .AddColumn(new GridColumn().RightAligned());

        // RSI Status
        string rsiColor = asset.RSI14 switch
        {
            >= 70 => "red",
            <= 30 => "green",
            _ => "yellow"
        };
        string rsiStatus = asset.RSI14 switch
        {
            >= 70 => "Overbought (Sobrecomprado)",
            <= 30 => "Oversold (Sobrevendido)",
            _ => "Neutral (Neutro)"
        };

        // Moving Average Signal
        string maSignal = asset.CurrentPrice >= asset.SMA20 
            ? "[green]BULLISH (Acima SMA20)[/]" 
            : "[red]BEARISH (Abaixo SMA20)[/]";

        // 24h Range Visual Bar
        decimal rangeTotal = asset.High24h - asset.Low24h;
        int barLength = 20;
        int pos = rangeTotal == 0 
            ? 10 
            : (int)((asset.CurrentPrice - asset.Low24h) / rangeTotal * barLength);
        pos = Math.Clamp(pos, 0, barLength - 1);

        char[] rangeBarChars = Enumerable.Repeat('─', barLength).ToArray();
        rangeBarChars[pos] = '█';
        string rangeBarStr = new string(rangeBarChars);

        var table = new Table().NoBorder().HideHeaders();
        table.AddColumn("Key");
        table.AddColumn("Value");

        table.AddRow("[grey]Symbol / Name:[/]", $"[bold white]{asset.Symbol}[/] - [dim]{asset.Name}[/]");
        table.AddRow("[grey]Current Price:[/]", $"[bold gold1]{asset.FormattedPrice}[/]");
        table.AddRow("[grey]24h Delta:[/]", asset.Change24hPercent >= 0 ? $"[green]+${asset.Change24hAbsolute:N4} ({asset.FormattedChange})[/]" : $"[red]-${Math.Abs(asset.Change24hAbsolute):N4} ({asset.FormattedChange})[/]");
        table.AddRow("[grey]Market Cap:[/]", $"[bold white]${asset.MarketCap / 1e9m:N2}B[/]");
        table.AddRow("[grey]24h Range Bar:[/] ", $"[dim]Low[/] [cyan]{rangeBarStr}[/] [dim]High[/]");
        table.AddRow("[grey]RSI (14):[/]", $"[{rsiColor}]{asset.RSI14:F1}[/] [dim]({rsiStatus})[/]");
        table.AddRow("[grey]SMA (20):[/]", $"[white]${asset.SMA20:N2}[/]");
        table.AddRow("[grey]SMA (50):[/]", $"[white]${asset.SMA50:N2}[/]");
        table.AddRow("[grey]Signal Trend:[/]", maSignal);

        return new Panel(table)
            .Header($"[bold cyan] 📊 METRICS & INDICATORS ({asset.Symbol}) [/]")
            .Border(BoxBorder.Rounded)
            .BorderStyle(new Style(Color.Cyan1));
    }
}
