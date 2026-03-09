using System;
using DatasetGen.Data; 
using System.Threading.Tasks;
using Alpaca.Markets;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            var stockData = await Collector.CollectData();

            // Iterate over each symbol and its associated days of bars
            foreach (var symbol in stockData.Keys)
            {
                int dayNumber = 1;
                Console.WriteLine($"Data for {symbol}:");
                foreach (var dayBars in stockData[symbol])  // Access each day's bars
                {
                    int barNumber = 1; // Reset bar counter for each new day
                    foreach (var bar in dayBars) // Correctly access each bar in the day
                    {
                        // Print the data for each bar
                        //Console.WriteLine($"Bar #{barNumber}: Symbol: {symbol} Time: {bar.TimeUtc}, Open: {bar.Open}, High: {bar.High}, Low: {bar.Low}, Close: {bar.Close}, Volume: {bar.Volume}");
                        barNumber++;
                    }
                    Console.WriteLine(dayNumber + "-------------------------------------------------");
                    dayNumber++;
                }
                Console.WriteLine("=================================================================");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
