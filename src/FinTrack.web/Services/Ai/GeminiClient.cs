using System.Text;
using System.Text.Json;
using FinTrack.Web.Models.ViewModels;

namespace FinTrack.Web.Services.Ai;

public class GeminiClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeminiClient(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["ApiKeys:Gemini"] ?? throw new Exception("Gemini API Key missing.");
    }

    public async Task<AiResponse?> GetGoalAdviceAsync(GoalResultViewModel vm)
    {
        var prompt = $@"
You are an expert financial advisor. My current financial snapshot is:
- Net Worth: €{vm.NetWorth}
- Free Liquidity (Cash): €{vm.FreeLiquidity}
- Monthly Savings Capacity: €{vm.MonthlySavingCapacity}

I want to achieve the following goal:
- Goal Name: {vm.Request.GoalName}
- Target Amount: €{vm.Request.TargetAmount}
- Timeframe: {vm.Request.TimeframeYears} years
- Investment Strategy: {vm.Request.Strategy}

Provide exactly 3 structured offers (alternatives) on how I can reach this goal.
Return ONLY a valid JSON object matching this schema:
{{
  ""summary"": ""A brief encouraging summary of my situation."",
  ""offers"": [
    {{
      ""label"": ""Offer 1 Name (e.g. Conservative)"",
      ""title"": ""Short title"",
      ""description"": ""How to execute this offer."",
      ""highlights"": [""Pro 1"", ""Pro 2""],
      ""risks"": [""Risk 1""]
    }}
  ],
  ""warnings"": [""Important financial warning""]
}}";

        var requestBody = new
        {
            contents = new[] { new { parts = new[] { new { text = prompt } } } },
            generationConfig = new { responseMimeType = "application/json" }
        };

        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.6-flash:generateContent?key={_apiKey}";

        try
        {
            // If a 503 or 429 occurs, the ResilienceHandler in Program.cs 
            // will automatically catch it and retry 3 times before proceeding here.
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonResponse);

            var textResult = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text").GetString();

            if (string.IsNullOrEmpty(textResult)) return null;

            return JsonSerializer.Deserialize<AiResponse>(textResult, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (Exception ex)
        {
            // This will only trigger if all 3 automatic retries fail.
            Console.WriteLine($"GEMINI API FINAL ERROR: {ex.Message}");
            return null;
        }
    }
}