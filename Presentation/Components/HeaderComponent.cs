using BloombergTerminal.Core.Models;
using Spectre.Console;

namespace BloombergTerminal.Presentation.Components;

public static class HeaderComponent
{
    public static Panel Render(MarketSummary summary)
    {
        var titleText = new Rule("[bold yellow]⚡ BLOOMBERG .NET TERMINAL ⚡[/]")
        {
            Justification = Justify.Left
        };

        var statusPill = summary.IsMockFallback
            ? "[bold black on yellow] 🟡 FALLBACK MOCK ENGINE [/]"
            : "[bold black on green] 🟢 LIVE REST API [/]";

        var clockText = $"[bold grey]{DateTime.Now:yyyy-MM-dd HH:mm:ss}[/]";

        var grid = new Grid()
            .AddColumn(new GridColumn().LeftAligned())
            .AddColumn(new GridColumn().RightAligned());

        grid.AddRow(
            new Markup($"[bold gold1]TERMINAL PRO[/] | Market Overview  {statusPill}"),
            new Markup($"[dim]System Time:[/] {clockText}")
        );

        var statsGrid = new Grid()
            .AddColumn()
            .AddColumn()
            .AddColumn();

        statsGrid.AddRow(
            $"[grey]Global Cap:[/] [bold white]${summary.GlobalMarketCap / 1e9m:F2}B[/]",
            $"[grey]24h Volume:[/] [bold white]${summary.Global24hVolume / 1e9m:F2}B[/]",
            $"[grey]Provider:[/] [cyan]{summary.ProviderName}[/]"
        );

        var content = new Rows(
            grid,
            new Text(""),
            statsGrid
        );

        return new Panel(content)
            .Border(BoxBorder.Square)
            .BorderStyle(new Style(Color.Gold1))
            .Header("[bold yellow] FINANCIAL INTELLIGENCE ENGINE [/]");
    }
}
