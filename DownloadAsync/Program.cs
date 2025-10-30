using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Linq;

namespace DownloadAsync
{
    internal class Program
    {
        static async Task Main()
        {
            string[] urls = new[]
            {
                "https://example.com",
                "https://dotnet.microsoft.com",
                "https://www.wikipedia.org"
            };

            Console.WriteLine("Starting downloads...");

            // Download all URLs concurrently
            await Task.WhenAll(urls.Select(url => DownloadAndReportAsync(url)));

            Console.WriteLine("All downloads completed!");
        }

        // Method to download content and display its length
        static async Task DownloadAndReportAsync(string url)
        {
            using HttpClient client = new HttpClient();

            try
            {
                string content = await client.GetStringAsync(url);
                Console.WriteLine($"URL: {url} | Length: {content.Length} characters");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading {url}: {ex.Message}");
            }
        }
    }
}
