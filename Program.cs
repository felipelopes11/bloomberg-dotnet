using BloombergTerminal.Infrastructure.Services;
using BloombergTerminal.Presentation.Views;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Display startup splash screen safely
if (!Console.IsOutputRedirected)
{
    try
    {
        AnsiConsole.Clear();
    }
    catch
    {
        // Ignore clear error if console handle is restricted
    }
}

AnsiConsole.Write(
    new FigletText("BLOOMBERG .NET")
        .LeftJustified()
        .Color(Color.Gold1));

AnsiConsole.MarkupLine("[bold yellow]⚡ Inicializando Terminal de Monitoramento Financeiro...[/]");
AnsiConsole.MarkupLine("[dim]Configurando serviços de resiliência HTTP e renderizador Spectre.Console...[/]\n");

var services = new ServiceCollection();

// Register HttpClient and Services
services.AddHttpClient();
services.AddSingleton<MockDataService>();
services.AddSingleton<CoinGeckoDataService>();
services.AddSingleton<FallbackMarketDataService>();
services.AddSingleton<MarketOverviewView>();

var serviceProvider = services.BuildServiceProvider();

try
{
    var view = serviceProvider.GetRequiredService<MarketOverviewView>();
    using var cts = new CancellationTokenSource();

    Console.CancelKeyPress += (sender, eventArgs) =>
    {
        eventArgs.Cancel = true;
        cts.Cancel();
    };

    await view.RunAsync(cts.Token);
}
catch (Exception ex)
{
    AnsiConsole.MarkupLine($"[bold red]❌ Erro crítico no Terminal:[/] [white]{Markup.Escape(ex.Message)}[/]");
}
