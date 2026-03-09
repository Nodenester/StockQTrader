using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DatasetGen.Data
{
    public class Collector
    {
        public static async Task<Dictionary<string, List<List<Bar>>>> CollectData()
        {
            int numberOfDays = 100;
            int iterations = 10;

            var symbols = new[]
            {
                "AAPL"
            };

            Dictionary<string, List<List<Bar>>> stockData = new Dictionary<string, List<List<Bar>>>();

            foreach (var symbol in symbols)
            {
                var daysData = new List<List<Bar>>();
                for (int i = 0; i < iterations; i++)
                {
                    for (int n = 0; n < numberOfDays; n++)
                    {
                        try
                        {
                            var easternZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
                            var tradingDay = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, easternZone).AddDays(-n - 1).Date;

                            var jsonResponse = await AlpacaDataFetcher.FetchFiveMinuteBarsAsync(symbol, tradingDay);

                            // Parse the JSON response to get bars
                            var barsContainer = JsonConvert.DeserializeObject<BarsContainer>(jsonResponse);
                            var bars = barsContainer.Bars[symbol];

                            var dayBars = new List<Bar>();
                            dayBars.AddRange(bars);
                            daysData.Insert(0, dayBars);
                        }
                        catch {}
                    }
                }

                if (daysData.Any())
                {
                    stockData[symbol] = daysData;
                }
            }

            return stockData;
        }
    }

    public class BarsContainer
    {
        [JsonProperty("bars")]
        public Dictionary<string, List<Bar>> Bars { get; set; }
    }

    public class Bar
    {
        [JsonProperty("o")]
        public decimal Open { get; set; }
        [JsonProperty("h")]
        public decimal High { get; set; }
        [JsonProperty("l")]
        public decimal Low { get; set; }
        [JsonProperty("c")]
        public decimal Close { get; set; }
        [JsonProperty("v")]
        public decimal Volume { get; set; }
        [JsonProperty("n")]
        public ulong TradeCount { get; set; }  // Changed to ulong as needed
        [JsonProperty("vw")]
        public decimal Vwap { get; set; }
        [JsonProperty("t")]
        public DateTime TimeUtc { get; set; }
    }
}
