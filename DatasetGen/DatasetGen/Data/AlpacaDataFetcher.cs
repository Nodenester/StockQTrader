using System;
using System.Net.Http;
using System.Threading.Tasks;

public class AlpacaDataFetcher
{
    private const string BaseUrl = "https://data.alpaca.markets/v2/stocks/bars";
    private const string ApiKey = "YOUR_ALPACA_API_KEY";
    private const string ApiSecret = "YOUR_ALPACA_API_SECRET";
    private static readonly HttpClient Client = new HttpClient();

    public static async Task<string> FetchFiveMinuteBarsAsync(string symbol, DateTime day)
    {
        try
        {
            var startTime = day.Date.AddHours(9.5).ToString("yyyy-MM-ddTHH:mm:ssZ"); // 9:30 AM EST
            var endTime = day.Date.AddHours(16).ToString("yyyy-MM-ddTHH:mm:ssZ"); // 4:00 PM EST

            var requestUrl = $"{BaseUrl}?symbols={symbol}&timeframe=5Min&start={startTime}&end={endTime}&limit=79&adjustment=raw&feed=sip&sort=asc";

            using (var request = new HttpRequestMessage(HttpMethod.Get, requestUrl))
            {
                request.Headers.Add("APCA-API-KEY-ID", ApiKey);
                request.Headers.Add("APCA-API-SECRET-KEY", ApiSecret);
                request.Headers.Add("Accept", "application/json");

                var response = await Client.SendAsync(request);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
        }
        catch (Exception ex)
        {
            // Handle exceptions (e.g., network errors, authentication issues)
            return $"Error: {ex.Message}";
        }
    }
}
