using DocuVault.Application.Abstractions;

namespace DocuVault.Application.Documents.ListSharedDocuments;

public sealed class ListSharedDocumentsQueryHandler
    : IQueryHandler<ListSharedDocumentsQuery, IReadOnlyList<SharedDocumentDto>>
{
    private readonly IDocumentReader _documents;

    public ListSharedDocumentsQueryHandler(IDocumentReader documents)
    {
        _documents = documents;
    }

    public Task<IReadOnlyList<SharedDocumentDto>> HandleAsync(
        ListSharedDocumentsQuery query,
        CancellationToken cancellationToken)
    {
        return _documents.ListSharedWithMeAsync(cancellationToken);
    }
}
