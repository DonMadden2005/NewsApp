using System.Net;
using Newtonsoft.Json;
using NewsApp.Models;

namespace NewsApp.Services;
public class ApiService
{
    private static readonly HttpClient client = new HttpClient();
    private readonly string apiKey; // load from secure config

    public ApiService(string apiKey)
    {
        this.apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
    }

    public async Task<Root> GetNews(string category)
    {
        // map/validate incoming category to allowed API values
        var allowed = new HashSet<string> { "business", "entertainment", "general", "health", "science", "sports", "technology" };
        var cat = category?.ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(cat) || !allowed.Contains(cat))
            cat = "general";

        var url = $"https://gnews.io/api/v4/top-headlines?category={WebUtility.UrlEncode(cat)}&lang=en&apikey={WebUtility.UrlEncode(apiKey)}";

        using var resp = await client.GetAsync(url);
        var content = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode)
            throw new HttpRequestException($"GNews API error {resp.StatusCode}: {content}");

        return JsonConvert.DeserializeObject<Root>(content);
    }
}
