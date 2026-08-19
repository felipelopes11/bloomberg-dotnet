using BloombergTerminal.Core.Interfaces;
using BloombergTerminal.Core.Models;
using BloombergTerminal.Infrastructure.Services;
using BloombergTerminal.Presentation.Components;
using Spectre.Console;

namespace BloombergTerminal.Presentation.Views;

public class MarketOverviewView
{
    private readonly FallbackMarketDataService _dataService;
    private int _selectedIndex = 0;
    private bool _running = true;

    public MarketOverviewView(FallbackMarketDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        TrySafeConsoleAction(() => AnsiConsole.Clear());
        TrySafeConsoleAction(() => AnsiConsole.Cursor.Hide());

        MarketSummary summary = await _dataService.GetMarketSummaryAsync(cancellationToken);
        DateTime lastFetchTime = DateTime.Now;
        int refreshIntervalSeconds = 5;

        // Build base Spectre Layout
        var layout = new Layout("Root")
            .SplitRows(
                new Layout("Header").Size(6),
                new Layout("Body"),
                new Layout("Footer").Size(3)
            );

        layout["Body"].SplitColumns(
            new Layout("Left").Ratio(55),
            new Layout("Right").Ratio(45)
        );

        layout["Right"].SplitRows(
            new Layout("Chart").Ratio(50),
            new Layout("Metrics").Ratio(50)
        );

        if (Console.IsOutputRedirected)
        {
            // Non-interactive fallback mode for headless/redirected execution
            if (summary.Assets.Count > 0)
            {
                var selectedAsset = summary.Assets[0];
                layout["Header"].Update(HeaderComponent.Render(summary));
                layout["Left"].Update(TickerTableComponent.Render(summary.Assets, 0));
                layout["Chart"].Update(SparklineChartComponent.RenderDetailedChart(selectedAsset));
                layout["Metrics"].Update(MetricsCardComponent.Render(selectedAsset));
                layout["Footer"].Update(FooterComponent.Render(summary, refreshIntervalSeconds));
                AnsiConsole.Write(layout);
            }
            return;
        }

        await AnsiConsole.Live(layout)
            .AutoClear(false)
            .Overflow(VerticalOverflow.Crop)
            .StartAsync(async ctx =>
            {
                while (_running && !cancellationToken.IsCancellationRequested)
                {
                    var elapsedSeconds = (DateTime.Now - lastFetchTime).TotalSeconds;
                    int secondsRemaining = Math.Max(0, refreshIntervalSeconds - (int)elapsedSeconds);

                    if (elapsedSeconds >= refreshIntervalSeconds)
                    {
                        try
                        {
                            summary = await _dataService.GetMarketSummaryAsync(cancellationToken);
                            lastFetchTime = DateTime.Now;
                        }
                        catch (Exception ex)
                        {
                            summary.StatusMessage = $"Erro no refresh: {ex.Message}";
                        }
                    }

                    if (summary.Assets.Count > 0)
                    {
                        _selectedIndex = Math.Clamp(_selectedIndex, 0, summary.Assets.Count - 1);
                        var selectedAsset = summary.Assets[_selectedIndex];

                        // Update Components
                        layout["Header"].Update(HeaderComponent.Render(summary));
                        layout["Left"].Update(TickerTableComponent.Render(summary.Assets, _selectedIndex));
                        layout["Chart"].Update(SparklineChartComponent.RenderDetailedChart(selectedAsset));
                        layout["Metrics"].Update(MetricsCardComponent.Render(selectedAsset));
                        layout["Footer"].Update(FooterComponent.Render(summary, secondsRemaining));
                    }

                    ctx.Refresh();

                    // Non-blocking keyboard input processing
                    if (Console.KeyAvailable)
                    {
                        var keyInfo = Console.ReadKey(intercept: true);
                        HandleKeyPress(keyInfo.Key, keyInfo.KeyChar, summary.Assets.Count);

                        if (keyInfo.Key == ConsoleKey.R)
                        {
                            summary.StatusMessage = "Forçando atualização imediata...";
                            ctx.Refresh();
                            summary = await _dataService.GetMarketSummaryAsync(cancellationToken);
                            lastFetchTime = DateTime.Now;
                        }
                        else if (keyInfo.Key == ConsoleKey.M)
                        {
                            _dataService.ToggleForceMock();
                            summary.StatusMessage = _dataService.IsForceMockActive 
                                ? "Modo Mock ativado" 
                                : "Tentando reconexão REST API...";
                            ctx.Refresh();
                            summary = await _dataService.GetMarketSummaryAsync(cancellationToken);
                            lastFetchTime = DateTime.Now;
                        }
                    }

                    await Task.Delay(100, cancellationToken);
                }
            });

        TrySafeConsoleAction(() => AnsiConsole.Cursor.Show());
        TrySafeConsoleAction(() => AnsiConsole.Clear());
        AnsiConsole.Write(new Rule("[bold yellow]TERMINAL ENCERRADO COM SUCESSO[/]"));
        AnsiConsole.MarkupLine("[grey]Obrigado por utilizar o Terminal Bloomberg .NET![/]\n");
    }

    private static void TrySafeConsoleAction(Action action)
    {
        if (!Console.IsOutputRedirected)
        {
            try
            {
                action();
            }
            catch
            {
                // Fallback safe ignore
            }
        }
    }

    private void HandleKeyPress(ConsoleKey key, char keyChar, int assetCount)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
            case ConsoleKey.K:
                _selectedIndex = (_selectedIndex - 1 + assetCount) % assetCount;
                break;
            case ConsoleKey.DownArrow:
            case ConsoleKey.J:
                _selectedIndex = (_selectedIndex + 1) % assetCount;
                break;
            case ConsoleKey.Q:
            case ConsoleKey.Escape:
                _running = false;
                break;
            default:
                if (char.IsDigit(keyChar) && keyChar >= '1' && keyChar <= '9')
                {
                    int index = keyChar - '1';
                    if (index < assetCount)
                    {
                        _selectedIndex = index;
                    }
                }
                break;
        }
    }
}
