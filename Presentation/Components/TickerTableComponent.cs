using BloombergTerminal.Core.Models;
using Spectre.Console;

namespace BloombergTerminal.Presentation.Components;

public static class TickerTableComponent
{
    public static Table Render(List<AssetQuote> assets, int selectedIndex)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.DeepSkyBlue1)
            .Expand();

        table.AddColumn(new TableColumn("[bold yellow]SEL[/]").Centered());
        table.AddColumn(new TableColumn("[bold white]SYMBOL[/]").NoWrap());
        table.AddColumn(new TableColumn("[bold white]NAME[/]"));
        table.AddColumn(new TableColumn("[bold white]PRICE[/]").RightAligned().NoWrap());
        table.AddColumn(new TableColumn("[bold white]24H CHANGE[/]").RightAligned().NoWrap());
        table.AddColumn(new TableColumn("[bold white]24H HIGH[/]").RightAligned().NoWrap());
        table.AddColumn(new TableColumn("[bold white]24H LOW[/]").RightAligned().NoWrap());
        table.AddColumn(new TableColumn("[bold white]VOLUME[/]").RightAligned().NoWrap());
        table.AddColumn(new TableColumn("[bold white]TREND (7D)[/]").Centered().NoWrap());

        for (int i = 0; i < assets.Count; i++)
        {
            var asset = assets[i];
            bool isSelected = (i == selectedIndex);

            string selMarker = isSelected ? "[bold yellow]▶[/]" : " ";
            string symbolStr = isSelected 
                ? $"[bold yellow on blue] {asset.Symbol} [/]" 
                : $"[bold white]{asset.Symbol}[/]";
            
            string nameStr = isSelected 
                ? $"[bold yellow]{asset.Name}[/]" 
                : $"[grey]{asset.Name}[/]";

            string priceStr = $"[bold white]{asset.FormattedPrice}[/]";

            string changeColor = asset.Change24hPercent >= 0 ? "green" : "red";
            string changeStr = $"[{changeColor}]{asset.FormattedChange}[/]";

            string highStr = $"[grey]${asset.High24h:N2}[/]";
            string lowStr = $"[grey]${asset.Low24h:N2}[/]";
            string volStr = $"[dim]${asset.Volume24h / 1e6m:N1}M[/]";

            string sparkline = SparklineChartComponent.GenerateSparklineString(asset.History, 10);

            table.AddRow(
                selMarker,
                symbolStr,
                nameStr,
                priceStr,
                changeStr,
                highStr,
                lowStr,
                volStr,
                sparkline
            );
        }

        return table;
    }
}
