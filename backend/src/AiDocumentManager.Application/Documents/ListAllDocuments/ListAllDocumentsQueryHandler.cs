using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Paging;
using AiDocumentManager.Application.Security;

namespace AiDocumentManager.Application.Documents.ListAllDocuments;

public sealed class ListAllDocumentsQueryHandler : IQueryHandler<ListAllDocumentsQuery, PagedList<AdminDocumentDto>>
{
    private readonly IDocumentReader _documents;
    private readonly AccessGuard _guard;

    public ListAllDocumentsQueryHandler(IDocumentReader documents, AccessGuard guard)
    {
        _documents = documents;
        _guard = guard;
    }

    public Task<PagedList<AdminDocumentDto>> HandleAsync(
        ListAllDocumentsQuery query,
        CancellationToken cancellationToken)
    {
        _guard.RequireAdmin();

        return _documents.ListAllAsync(query.Page, cancellationToken);
    }
}
