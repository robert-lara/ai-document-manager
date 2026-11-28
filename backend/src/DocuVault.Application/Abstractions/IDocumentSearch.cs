using DocuVault.Application.Search;

namespace DocuVault.Application.Abstractions;

public interface IDocumentSearch
{
    Task<IReadOnlyList<DocumentSearchHit>> SearchAsync(
        string searchText,
        int maximumResults,
        CancellationToken cancellationToken);
}
