# DocAssistant

An ASP.NET Core (.NET 10) API that answers questions from stored documents using Retrieval-Augmented Generation (RAG), with source citations.

## How it works
1. **Indexing:** each document is embedded (nomic-embed-text, 768 dimensions) when it is created or updated, and stored with EF Core in SQLite.
2. **Retrieval:** a question is embedded and ranked against documents by cosine similarity; the top 3 are kept and anything below a 0.4 relevance threshold is dropped in code. If nothing is relevant, the API returns a fallback answer without calling the LLM.
3. **Generation:** relevant documents are put into a grounded prompt (numbered sources, prompt-injection guard), and llama3.2:3b answers with citations like [1]. The response includes the source documents.

## Design notes
- Controller → DocumentService → IAiService (Ollama) layering with dependency injection
- `IAiService` abstraction with a `FakeAiService` for running without Ollama
- Embedding failures are logged and never block saves; a backfill endpoint re-embeds later
- Model names and Ollama URL come from configuration

## Run it
Requires [Ollama](https://ollama.com) with `nomic-embed-text` and `llama3.2:3b` pulled.

    ollama serve
    dotnet ef database update
    dotnet run

Then open `/swagger` and try `POST /api/documents/ask` with `{ "question": "..." }`.