using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace DocAssistant.Api.Models;

public class Document
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [JsonIgnore]
    public float[]? Embedding { get; set; }
}


public class AskRequest                        // PascalCase: AskRequest, Askrequest nahi
{
    [Required, MaxLength(1000)]                // khaali sawaal pe 400, bahut lamba bhi nahi
    public string Question { get; set; } = "";
}

public class AskResponse
{
    public string Answer { get; set; } = "";
    public List<SearchResult> Sources { get; set; } = new();   // null ki jagah khaali list
}