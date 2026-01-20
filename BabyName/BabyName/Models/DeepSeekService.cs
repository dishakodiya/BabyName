using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

public class DeepSeekService
{
    private readonly HttpClient _client;

    public DeepSeekService(HttpClient client, IConfiguration config)
    {
        _client = client;
        _client.BaseAddress = new Uri("https://openrouter.ai/api/v1/");
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", config["OpenRouter:ApiKey"]);
        _client.DefaultRequestHeaders.Add("HTTP-Referer", "https://yourproject.com");
        _client.DefaultRequestHeaders.Add("X-Title", "BabyNameHoroscopeAI");
    }

    public async Task<string> PersonalizeHoroscopeAsync(string description, string name, string sign)
    {
        var prompt = $"Based on the following daily horoscope for {sign}, write a personalized version for {name}: {description}";

        var payload = new
        {
            model = "deepseek-chat", // or "mistral-7b-instruct", etc.
            messages = new[]
            {
                new { role = "user", content = prompt }
            }
        };

        var json = JsonConvert.SerializeObject(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("chat/completions", content);

        if (!response.IsSuccessStatusCode)
        {
            return $"Error from AI service: {response.StatusCode}";
        }

        var responseJson = await response.Content.ReadAsStringAsync();

        dynamic result = JsonConvert.DeserializeObject(responseJson);

        string aiResponse = result?.choices?[0]?.message?.content ?? "No response";

        return aiResponse.Trim();
    }
}
