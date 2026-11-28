using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Folders;

namespace AiDocumentManager.Application.Search;

public sealed class SearchDocumentsQueryHandler : IQueryHandler<SearchDocumentsQuery, IReadOnlyList<SearchResultDto>>
{
    private const int MaximumResults = 50;
    private const string SharedPathText = "Shared with you";

    private readonly IDocumentSearch _search;
    private readonly IFolderReader _folders;

    public SearchDocumentsQueryHandler(IDocumentSearch search, IFolderReader folders)
    {
        _search = search;
        _folders = folders;
    }

    public async Task<IReadOnlyList<SearchResultDto>> HandleAsync(
        SearchDocumentsQuery query,
        CancellationToken cancellationToken)
    {
        var hits = await _search.SearchAsync(query.Text, MaximumResults, cancellationToken);
        var paths = new FolderPathBuilder(await _folders.ListAllAsync(cancellationToken));

        return hits
            .Select(hit => new SearchResultDto(
                hit.DocumentId,
                hit.Name,
                hit.Kind,
                paths.Contains(hit.FolderId) ? hit.FolderId : null,
                paths.PathTextOrDefault(hit.FolderId, SharedPathText),
                hit.Snippet))
            .ToList();
    }
}
