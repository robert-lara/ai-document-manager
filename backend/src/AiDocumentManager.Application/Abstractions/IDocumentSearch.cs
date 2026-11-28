using AiDocumentManager.Application.Search;

namespace AiDocumentManager.Application.Abstractions;

public interface IDocumentSearch
{
    Task<IReadOnlyList<DocumentSearchHit>> SearchAsync(
        string searchText,
        int maximumResults,
        CancellationToken cancellationToken);
}
