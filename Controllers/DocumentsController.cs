using DocAssistant.Api.Data;
using DocAssistant.Api.Models;
using Microsoft.AspNetCore.Mvc;
using DocAssistant.Api.Services;


namespace DocAssistant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentService _documentService;
    private readonly ILogger<DocumentsController> _logger;
    private readonly IAiService _aiService;

    public DocumentsController(IDocumentService documentService, IAiService aiService, ILogger<DocumentsController> logger)
    {
        _documentService = documentService;
        _aiService = aiService;
        _logger = logger;
    }

    [HttpGet()]
    public async Task<ActionResult<List<Document>>> GetAll([FromQuery(Name = "search")] string? search)
    {

        return await _documentService.GetAllAsync(search);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Document>> GetById(int id)
    {
        var doc = await _documentService.GetByIdAsync(id);
        return doc is null ? NotFound() : doc;

    }

    [HttpPost("bulk")]
    public async Task<ActionResult<List<Document>>> CreateBulk(List<CreateDocumentRequest> requests)
    {
        if (requests.Count == 0)
            return BadRequest("No documents to create");

        List<Document> createdDocs = await _documentService.CreateBulkAsync(requests);
        return StatusCode(201, createdDocs);
    }


    [HttpGet("search")]
    public async Task<ActionResult<List<SearchResult>>> Search([FromQuery] string q, [FromQuery] int top = 3)
    {
        if (string.IsNullOrWhiteSpace(q)) return BadRequest("Query is required.");
        return await _documentService.SearchAsync(q, top);
    }

    [HttpPost]
    public async Task<ActionResult<Document>> Create(CreateDocumentRequest request)
    {
        Document createdDocument = await _documentService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = createdDocument.Id }, createdDocument);
    }

    [HttpPatch("{id:int}")]
    public async Task<ActionResult<Document>> Update(int id, UpdateDocumentRequest request)
    {
        if (request.Title is null && request.Content is null)
            return BadRequest("Nothing to update");
        Document? updatedDocument = await _documentService.UpdateAsync(id, request);
        return updatedDocument is null ? NotFound("Not found") : updatedDocument;
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _documentService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id}/embed")]
    public async Task<IActionResult> Embed(int id)
    {
        var doc = await _documentService.EmbedDocumentAsync(id);
        return doc is null ? NotFound() : Ok(new { doc.Id, length = doc.Embedding!.Length });
    }

    [HttpPost("{id}/summarize")]
    public async Task<IActionResult> Summarize(int id)
    {
        var doc = await _documentService.GetByIdAsync(id);
        if (doc == null)
        {
            return NotFound();
        }
        var summarycontent = await _aiService.SummarizeAsync(doc.Content);
        return Ok(new { id, summary = summarycontent });
    }


    [HttpPost("ask")]
    public async Task<ActionResult<AskResponse>> Ask(AskRequest request)
    {
        return await _documentService.AskAsync(request.Question);
    }

    [HttpPost("embed-all-missing")]
    public async Task<IActionResult> EmbedAllMissing()
    {
        try
        {
            int count = await _documentService.EmbedAllMissingAsync();
            return Ok(new { embedded = count });
        }
        catch (HttpRequestException)
        {
            return Problem(statusCode: 503, title: "AI service unavailable");
        }
        catch (TaskCanceledException) when (!HttpContext.RequestAborted.IsCancellationRequested)
        {
            return Problem(statusCode: 504, title: "AI service timed out");
        }
    }


}