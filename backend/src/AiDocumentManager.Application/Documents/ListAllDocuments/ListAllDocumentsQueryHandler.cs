using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Security;

namespace AiDocumentManager.Application.Documents.ListAllDocuments;

public sealed class ListAllDocumentsQueryHandler : IQueryHandler<ListAllDocumentsQuery, IReadOnlyList<AdminDocumentDto>>
{
    private readonly IDocumentReader _documents;
    private readonly AccessGuard _guard;

    public ListAllDocumentsQueryHandler(IDocumentReader documents, AccessGuard guard)
    {
        _documents = documents;
        _guard = guard;
    }

    public Task<IReadOnlyList<AdminDocumentDto>> HandleAsync(
        ListAllDocumentsQuery query,
        CancellationToken cancellationToken)
    {
        _guard.RequireAdmin();

        return _documents.ListAllAsync(cancellationToken);
    }
}
