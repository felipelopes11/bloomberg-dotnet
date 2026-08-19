# ⚡ Bloomberg Terminal .NET 9 (TUI)

> Um **Terminal de Monitoramento Financeiro em Tempo Real** no estilo Bloomberg (Terminal User Interface - TUI), desenvolvido em **C# (.NET 9)** com **Spectre.Console**, **Clean Architecture** e resiliência via **Polly**.

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet)
![Spectre.Console](https://img.shields.io/badge/UI-Spectre.Console-gold?style=for-the-badge)
![Polly Resilience](https://img.shields.io/badge/Resilience-Polly-blue?style=for-the-badge)
![Architecture](https://img.shields.io/badge/Architecture-Clean-brightgreen?style=for-the-badge)

---

## 🌟 Funcionalidades Principais

- **📊 Painéis de Mercado Interativos:** Renderização em estilo dark mode / Bloomberg Terminal com layout dividido em Header, Tabela de Ativos, Gráficos de Tendência, Card de Indicadores Técnicos e Rodapé com Atalhos.
- **⚡ Visualização sem Flicker (`AnsiConsole.Live`):** Loop de renderização em tempo real continuo atualizado dinamicamente via buffer de console, sem chamadas a `Console.Clear()`.
- **📈 Gráficos Unicode Sparklines & ASCII:** Plotagem de dados de variação histórica dos últimos 7 dias utilizando blocos de caracteres Unicode (` ▂▃▄▅▆▇█`) e eixos com preços mínimos e máximos.
- **🛡️ Resiliência HTTP & Fallback Transparente:** Pipeline de resiliência usando **Polly** (timeout de 4s, detecção de erros 429/Offline) com transição automática para o `MockDataService` (simulação de mercado estocástica de alta precisão).
- **🕹️ Navegação por Teclado:**
  - `[↑/↓]` ou `[K/J]`: Navegar entre a lista de ativos.
  - `[1-8]`: Seleção direta de ativo por índice.
  - `[R]`: Forçar atualização imediata de cotações.
  - `[M]`: Alternar manualmente entre modo **LIVE (REST API)** e modo **MOCK (Simulação)**.
  - `[Q]` ou `[Esc]`: Encerrar o terminal com segurança.
- **📐 Indicadores Técnicos Calculados:**
  - **RSI (14)** (Relative Strength Index) com indicação visual de *Sobrecomprado* / *Sobrevendido* / *Neutro*.
  - **Médias Móveis (SMA 20 e SMA 50)**.
  - **Barra de Range de Preço 24h** (`Low ──────█─────── High`).

---

## 🏗️ Arquitetura do Projeto (Clean Architecture Simplificada)

```
c:\Projects\exchangeView\
├── BloombergTerminal.csproj
├── Program.cs                         # Ponto de entrada, configuração de DI e tratamento de exceções
├── Core/
│   ├── Models/
│   │   ├── AssetQuote.cs              # Entidade principal do ativo financeiro e métricas
│   │   ├── HistoricalDataPoint.cs     # Ponto histórico de preço (Timestamp, Price)
│   │   └── MarketSummary.cs           # Resumo do mercado global e estado da conexão
│   └── Interfaces/
│       └── IMarketDataService.cs      # Contrato da camada de dados de mercado
├── Infrastructure/
│   ├── Services/
│   │   ├── CoinGeckoDataService.cs    # Consumo da API pública da CoinGecko (HTTP REST)
│   │   ├── MockDataService.cs         # Gerador estocástico para execução offline / fallback
│   │   └── FallbackMarketDataService.cs # Decorator de resiliência via Polly
└── Presentation/
    ├── Components/
    │   ├── HeaderComponent.cs         # Cabeçalho com relógio e status do provedor
    │   ├── TickerTableComponent.cs    # Tabela com indicador de seleção e variação colorida
    │   ├── SparklineChartComponent.cs # Renderizador de gráfico ASCII e Sparklines Unicode
    │   ├── MetricsCardComponent.cs    # Painel de indicadores técnicos (RSI, SMA, Range)
    │   └── FooterComponent.cs         # Rodapé com teclas de atalho e contador auto-refresh
    └── Views/
        └── MarketOverviewView.cs      # Loop de eventos de terminal e atualização Live
```

---

## 🚀 Como Executar

### Pré-requisitos
- **.NET 9 SDK** instalado em sua máquina.

### Passos
1. Clone o repositório ou navegue até a pasta do projeto:
   ```bash
   cd c:\Projects\exchangeView
   ```
2. Restaure as dependências e execute o projeto:
   ```bash
   dotnet run
   ```

### Suporte Opcional a Chave de API & Cache

O projeto possui um mecanismo de **Cache em Memória (TTL 30s)** para evitar requisições desnecessárias à API pública e proteger contra limites de requisição (HTTP 429). Caso a API estoure o limite ou falhe, o sistema faz um **fallback silencioso** mantendo os dados em cache ou alternando para o modo simulado.

Se você possuir uma chave de API da CoinGecko (Demo/Pro), configure a variável de ambiente antes de executar:

- **PowerShell (Windows):**
  ```powershell
  $env:COINGECKO_API_KEY="sua_chave_aqui"
  dotnet run
  ```
- **Bash (Linux/macOS):**
  ```bash
  export COINGECKO_API_KEY="sua_chave_aqui"
  dotnet run
  ```

---

## 🛠️ Tecnologias e Pacotes Utilizados

- **Linguagem:** C# (.NET 9.0 Console Application)
- **TUI (Terminal User Interface):** `Spectre.Console` (v0.57.2)
- **Resiliência e Políticas de Falha:** `Polly` (v8.7.0)
- **Injeção de Dependências & HTTP:** `Microsoft.Extensions.Http` (v10.0.11) / `System.Net.Http.Json`

---

## 💬 Sugestão de Publicação para o LinkedIn

Copie e adapte o texto abaixo para destacar este projeto no seu perfil profissional:

```markdown
⚡ Bloomberg Terminal Minimalista em C# (.NET 9): TUI de Alta Performance para o Mercado Financeiro 🚀

Desenvolvi uma aplicação de console interativa (TUI - Terminal User Interface) em C# (.NET 9) focada no monitoramento financeiro em tempo real com estilo visual inspirado nos clássicos terminais Bloomberg.

💡 Principais destaques de engenharia:
• Clean Architecture & SOLID: Separação rigorosa entre domínio (Core), serviços de infraestrutura (Infrastructure) e componentes gráficos desacoplados (Presentation).
• Resiliência com Polly: Implementação de um FallbackMarketDataService que garante alta disponibilidade. Caso a API pública (CoinGecko REST) sofra throttling (rate limit HTTP 429) ou instabilidade, a aplicação chaveia de forma transparente para um MockDataService estocástico de alta precisão.
• Renderização sem Flicker via Spectre.Console: Utilização de AnsiConsole.Live para atualização contínua e tratamento de eventos de teclado não-bloqueantes com Console.KeyAvailable.
• Data Viz no Terminal: Conversão de séries temporais financeiras em gráficos Sparklines Unicode ( ▂▃▄▅▆▇█) e cálculo de indicadores como RSI (14), Médias Móveis (SMA20/50) e barra visual de range 24h.

💻 Stack: C# | .NET 9 | Spectre.Console | Polly | Clean Architecture | REST API

Confira o código-fonte completo no GitHub: [Inserir Link do Repositório]

#csharp #dotnet #cleanarchitecture #financialmarkets #spectreconsole #softwareengineering #github #tui
```

---

*Desenvolvido com foco em arquitetura limpa, performance e excelente experiência visual no terminal.*
