using BloombergTerminal.Core.Models;
using Spectre.Console;

namespace BloombergTerminal.Presentation.Components;

public static class SparklineChartComponent
{
    private static readonly char[] SparklineChars = { ' ', '▂', '▃', '▄', '▅', '▆', '▇', '█' };

    public static string GenerateSparklineString(List<HistoricalDataPoint> history, int maxLen = 14)
    {
        if (history == null || history.Count == 0)
            return "[grey]───[/]";

        var points = history.Select(h => h.Price).ToList();
        if (points.Count > maxLen)
        {
            var step = (double)points.Count / maxLen;
            var sampled = new List<decimal>();
            for (int i = 0; i < maxLen; i++)
            {
                sampled.Add(points[(int)(i * step)]);
            }
            points = sampled;
        }

        var min = points.Min();
        var max = points.Max();
        var range = max - min;

        var sb = new System.Text.StringBuilder();        foreach (var val in points)
        {
            int index = range == 0 ? 3 : (int)((val - min) / range * 7);
            index = Math.Clamp(index, 0, 7);
            sb.Append(SparklineChars[index]);
        }

        var first = points.First();
        var last = points.Last();
        var color = last >= first ? "green" : "red";

        return $"[{color}]{sb}[/]";
    }

    public static Panel RenderDetailedChart(AssetQuote asset)
    {
        if (asset.History == null || asset.History.Count == 0)
        {
            return new Panel("[grey]Dados históricos indisponíveis para o ativo.[/]")
                .Header("[bold] TREND ANALYSIS [/]");
        }

        var prices = asset.History.Select(h => h.Price).ToList();
        var min = prices.Min();
        var max = prices.Max();
        var range = max - min == 0 ? 1m : max - min;

        int height = 7;
        int width = 36;

        // Sample points to fit chart width
        var step = (double)prices.Count / width;
        var sampled = new List<decimal>();
        for (int i = 0; i < width; i++)
        {
            int idx = Math.Min((int)(i * step), prices.Count - 1);
            sampled.Add(prices[idx]);
        }

        char[,] canvas = new char[height, width];
        for (int r = 0; r < height; r++)
            for (int c = 0; c < width; c++)
                canvas[r, c] = ' ';

        for (int c = 0; c < width; c++)
        {
            var norm = (sampled[c] - min) / range;
            int row = (int)((1 - norm) * (height - 1));
            row = Math.Clamp(row, 0, height - 1);
            canvas[row, c] = '•';
        }

        var sb = new System.Text.StringBuilder();        var isBullish = asset.Change24hPercent >= 0;
        var trendColor = isBullish ? "green" : "red";

        sb.AppendLine($" [dim]MAX:[/] [bold green]${max:N2}[/]");
        for (int r = 0; r < height; r++)
        {
            sb.Append("  ");
            for (int c = 0; c < width; c++)
            {
                var ch = canvas[r, c];
                if (ch == '•')
                    sb.Append($"[{trendColor}]█[/]");
                else
                    sb.Append("[grey]·[/]");
            }
            sb.AppendLine();
        }
        sb.AppendLine($" [dim]MIN:[/] [bold red]${min:N2}[/]");

        var sparkString = GenerateSparklineString(asset.History, 28);
        sb.AppendLine($"\n [dim]7D Sparkline:[/] {sparkString}");

        return new Panel(new Markup(sb.ToString()))
            .Header($"[bold yellow] 📈 TREND CHART ({asset.Symbol}) [/]")
            .Border(BoxBorder.Rounded)
            .BorderStyle(new Style(isBullish ? Color.Green : Color.Red));
    }
}
