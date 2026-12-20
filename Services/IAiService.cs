namespace DocAssistant.Api.Services;


public interface IAiService
{
    Task<string> SummarizeAsync(string text);
    Task<List<float[]>> EmbedAsync(List<string> texts);
    Task<string> ChatAsync(string prompt);
}