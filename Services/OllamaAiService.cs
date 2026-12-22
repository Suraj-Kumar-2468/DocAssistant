using System.Text.Json;
using DocAssistant.Api.Models;
namespace DocAssistant.Api.Services;

public class OllamaAiService : IAiService
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly string _baseUrl;
    private readonly string _model;
    private readonly string _embedModel;
    private readonly ILogger<OllamaAiService> _logger;


    public OllamaAiService(IHttpClientFactory httpFactory, IConfiguration config, ILogger<OllamaAiService> logger)
    {
        _httpFactory = httpFactory;
        _baseUrl = config["Ai:BaseUrl"]!;
        _model = config["Ai:Model"]!;
        _embedModel = config["Ai:EmbedModel"]!;
        _logger = logger;
    }

    public async Task<List<float[]>> EmbedAsync(List<string> texts)
    {
        var body = new { model = _embedModel, input = texts };   // list bhejo
        var client = _httpFactory.CreateClient();
        var response = await client.PostAsJsonAsync($"{_baseUrl}/api/embed", body);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();   // Ollama ka asli message
            _logger.LogError("Ollama embed failed. Status: {Status}, Body: {Body}",
                             (int)response.StatusCode, error);
            throw new HttpRequestException(
                $"Embedding request failed with status {(int)response.StatusCode}",
                null,
                response.StatusCode);
        }

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("embeddings")
                   .EnumerateArray()                                          // har document
                   .Select(e => e.EnumerateArray()                            // uske 768 numbers
                                 .Select(n => n.GetSingle()).ToArray())
                   .ToList();
    }



    public async Task<string> SummarizeAsync(string text)
    {
        var body = new
        {
            model = _model,
            stream = false,
            messages = new[]
            {
                new { role = "user", content = $"Give a detailed explanation about the content of this text in 2 short sentences:\n\n{text}" }
            }
        };

        // 3. Bhejo
        var client = _httpFactory.CreateClient();
        var response = await client.PostAsJsonAsync($"{_baseUrl}/api/chat", body); 
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogError("Ollama summarize failed. Status: {Status}, Body: {Body}",
                             (int)response.StatusCode, error);
            throw new HttpRequestException(
                $"Summarize request failed with status {(int)response.StatusCode}",
                null,
                response.StatusCode);
        }

        // 4. Jawab se summary nikaalo
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var summary = json.GetProperty("message").GetProperty("content").GetString();

        return summary ?? "";
    }
    public async Task<string> ChatAsync(string prompt)
    {
        var body = new
        {
            model = _model,
            stream = false,
            messages = new[] { new { role = "user", content = prompt } }
        };

        var client = _httpFactory.CreateClient();
        var response = await client.PostAsJsonAsync($"{_baseUrl}/api/chat", body);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("message").GetProperty("content").GetString() ?? "";
    }

}