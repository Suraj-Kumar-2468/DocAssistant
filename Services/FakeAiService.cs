using DocAssistant.Api.Models;
namespace DocAssistant.Api.Services;

public class FakeAiService : IAiService
{
    public Task<string> SummarizeAsync(string text) => Task.FromResult($"FAKE: this text has {text.Length} characters.");

    public Task<List<float[]>> EmbedAsync(List<string> texts)
    => Task.FromResult(texts.Select(_ => new float[768]).ToList());

    public Task<string> ChatAsync(string prompt) => Task.FromResult("FAKE answer");
}