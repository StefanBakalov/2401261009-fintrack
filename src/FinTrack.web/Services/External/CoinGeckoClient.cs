using System.Text.Json;

namespace FinTrack.Web.Services.External;

public class CoinGeckoClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public CoinGeckoClient(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["ApiKeys:CoinGecko"] ?? throw new Exception("CoinGecko API Key missing.");
        _httpClient.BaseAddress = new Uri("https://api.coingecko.com/api/v3/");
    }

    public async Task<decimal?> GetCryptoPriceAsync(string symbol)
    {
        var id = symbol.ToUpper() switch
        {
            "BTC" => "bitcoin",
            "ETH" => "ethereum",
            "SOL" => "solana",
            "XRP" => "ripple",
            "BNB" => "binancecoin",
            "ADA" => "cardano",
            "DOGE" => "dogecoin",
            "LINK" => "chainlink",
            "AVAX" => "avalanche-2",
            "DOT" => "polkadot",
            _ => symbol.ToLower()
        };

        try
        {
            var url = $"simple/price?ids={id}&vs_currencies=eur&x_cg_demo_api_key={_apiKey}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            if (doc.RootElement.TryGetProperty(id, out var coinData) &&
                coinData.TryGetProperty("eur", out var eurPrice))
            {
                return eurPrice.GetDecimal();
            }
            return null;
        }
        catch
        {
            return null; 
        }
    }
}