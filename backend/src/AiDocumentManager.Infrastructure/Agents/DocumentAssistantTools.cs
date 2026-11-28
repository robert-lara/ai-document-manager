using System.ComponentModel;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Assistant;
using AiDocumentManager.Application.Folders;
using AiDocumentManager.Domain.Audit;
using AiDocumentManager.Domain.Exceptions;
using Microsoft.Extensions.AI;

namespace AiDocumentManager.Infrastructure.Agents;

internal sealed class DocumentAssistantTools
{
    private readonly IDocumentSearch _search;
    private readonly IFolderReader _folders;
    private readonly IDocumentReader _documents;
    private readonly IAuditLog _audit;
    private readonly List<AssistantSourceDto> _sources = [];

    public DocumentAssistantTools(IDocumentSearch search, IFolderReader folders, IDocumentReader documents, IAuditLog audit)
    {
        _search = search;
        _folders = folders;
        _documents = documents;
        _audit = audit;
    }

    public IReadOnlyList<AssistantSourceDto> ReadSources => _sources;

    public IList<AITool> AsTools()
    {
        return
        [
            AIFunctionFactory.Create(SearchDocumentsAsync, "search_documents"),
            AIFunctionFactory.Create(ReadDocumentAsync, "read_document")
        ];
    }

    [Description("Search the user's documents by keywords. Every keyword must appear in a matching document. Returns the best matches with a short snippet.")]
    private async Task<IReadOnlyList<SearchToolResult>> SearchDocumentsAsync(
        [Description("Keywords to look for, for example: lease renewal deadline")] string keywords,
        CancellationToken cancellationToken)
    {
        var hits = await _search.SearchAsync(keywords, AgentLimits.MaximumSearchToolResults, cancellationToken);
        var paths = new FolderPathBuilder(await _folders.ListAllAsync(cancellationToken));

        return hits
            .Select(hit => new SearchToolResult(hit.DocumentId, hit.Name, paths.PathTextOrDefault(hit.FolderId, "Shared with the user"), hit.Snippet))
            .ToList();
    }

    [Description("Read the text of one document so you can answer from it. Long documents are cut off after a fixed length.")]
    private async Task<string> ReadDocumentAsync(
        [Description("The documentId returned by search_documents")] Guid documentId,
        CancellationToken cancellationToken)
    {
        try
        {
            var document = await _documents.GetTextAsync(
                documentId,
                AgentLimits.MaximumDocumentCharactersForReading,
                cancellationToken);

            RememberSource(document.Id, document.Name);
            await _audit.RecordAsync(AuditAction.ReadByAssistant, document.Id, document.Name, cancellationToken);

            return document.Text;
        }
        catch (DocumentNotFoundException)
        {
            return "There is no document with that id.";
        }
    }

    private void RememberSource(Guid documentId, string name)
    {
        if (_sources.All(source => source.DocumentId != documentId))
        {
            _sources.Add(new AssistantSourceDto(documentId, name));
        }
    }
}
