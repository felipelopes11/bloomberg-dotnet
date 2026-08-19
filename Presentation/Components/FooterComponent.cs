using BloombergTerminal.Core.Models;
using Spectre.Console;

namespace BloombergTerminal.Presentation.Components;

public static class FooterComponent
{
    public static Panel Render(MarketSummary summary, int nextRefreshSeconds)
    {
        var shortcutsGrid = new Grid()
            .AddColumn(new GridColumn().LeftAligned())
            .AddColumn(new GridColumn().RightAligned());

        var shortcuts = "[bold yellow][[↑/↓]][/] Mudar Ativo  |  [bold yellow][[1-8]][/] Sel Direta  |  [bold yellow][[R]][/] Refresh  |  [bold yellow][[M]][/] Toggle Mock  |  [bold yellow][[Q/Esc]][/] Sair";
        var status = $"[grey]Auto-refresh em:[/] [bold cyan]{nextRefreshSeconds}s[/]  |  [grey]Status:[/] [italic]{summary.StatusMessage ?? "OK"}[/]";

        shortcutsGrid.AddRow(
            new Markup(shortcuts),
            new Markup(status)
        );

        return new Panel(shortcutsGrid)
            .Border(BoxBorder.Square)
            .BorderStyle(new Style(Color.Grey));
    }
}
