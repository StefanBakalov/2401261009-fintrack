using System.Text.Json;

namespace FinTrack.Web.Services.External;

public class FinnhubClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public FinnhubClient(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["ApiKeys:Finnhub"] ?? throw new Exception("Finnhub API Key missing.");
        _httpClient.BaseAddress = new Uri("https://finnhub.io/api/v1/");
    }

    public async Task<decimal?> GetStockPriceAsync(string symbol)
    {
        if (string.IsNullOrWhiteSpace(symbol)) return null;

        try
        {
            var url = $"quote?symbol={symbol.ToUpper()}&token={_apiKey}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            if (doc.RootElement.TryGetProperty("c", out var priceElement))
            {
                var price = priceElement.GetDecimal();
                return price > 0 ? price : null;
            }
            return null;
        }
        catch
        {
            return null;
        }
    }
}