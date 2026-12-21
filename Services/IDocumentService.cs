using DocAssistant.Api.Models;

namespace DocAssistant.Api.Services;

public interface IDocumentService
{
    Task<List<Document>> GetAllAsync(string? search);
    Task<Document?> GetByIdAsync(int id);
    Task<Document> CreateAsync(CreateDocumentRequest request);
    Task<List<Document>> CreateBulkAsync(List<CreateDocumentRequest> requests);
    Task<Document?> UpdateAsync(int id, UpdateDocumentRequest request);
    Task<bool> DeleteAsync(int id);
    Task<Document?> EmbedDocumentAsync(int id);
    Task<List<SearchResult>> SearchAsync(string query, int top = 10);
    Task<AskResponse> AskAsync(string question);
    Task<int> EmbedAllMissingAsync();
}