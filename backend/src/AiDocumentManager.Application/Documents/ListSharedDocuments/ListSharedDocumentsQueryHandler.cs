using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Paging;

namespace AiDocumentManager.Application.Documents.ListSharedDocuments;

public sealed class ListSharedDocumentsQueryHandler
    : IQueryHandler<ListSharedDocumentsQuery, PagedList<SharedDocumentDto>>
{
    private readonly IDocumentReader _documents;

    public ListSharedDocumentsQueryHandler(IDocumentReader documents)
    {
        _documents = documents;
    }

    public Task<PagedList<SharedDocumentDto>> HandleAsync(
        ListSharedDocumentsQuery query,
        CancellationToken cancellationToken)
    {
        return _documents.ListSharedWithMeAsync(query.Page, cancellationToken);
    }
}
