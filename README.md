# StockQTrader

Dataset generator for a Q-learning stock trading agent. Fetches historical 5-minute OHLCV bars from the Alpaca Markets API and structures them by symbol and trading day for use as reinforcement learning training data.

> **Archived** — This project is from April 2024 and is no longer actively maintained.

## What It Does

- Connects to the [Alpaca Markets](https://alpaca.markets/) data API
- Fetches 5-minute intraday bars (open, high, low, close, volume, VWAP, trade count) for configured stock symbols
- Collects up to 1,000 trading days of data (100 days x 10 iterations) per symbol
- Organizes bars by symbol and trading day into a nested dictionary structure
- Includes a stub `Signals` class for future technical indicator generation

## Tech Stack

- **Language**: C# / .NET 8.0
- **IDE**: Visual Studio 2022 (v17.9)
- **Packages**:
  - [Alpaca.Markets](https://www.nuget.org/packages/Alpaca.Markets/) 7.0.6
  - [Newtonsoft.Json](https://www.nuget.org/packages/Newtonsoft.Json/) 13.0.3

## Setup

1. Get API keys from [Alpaca](https://alpaca.markets/)
2. Set your keys in `DatasetGen/DatasetGen/Data/AlpacaDataFetcher.cs`:
   ```csharp
   private const string ApiKey = "YOUR_ALPACA_API_KEY";
   private const string ApiSecret = "YOUR_ALPACA_API_SECRET";
   ```
3. Configure target symbols in `DatasetGen/DatasetGen/Data/Collector.cs`
4. Build and run:
   ```
   cd DatasetGen
   dotnet run --project DatasetGen
   ```

## License

MIT License. See [LICENSE](LICENSE) for details.
