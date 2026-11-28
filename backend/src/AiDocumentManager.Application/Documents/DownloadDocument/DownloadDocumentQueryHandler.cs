using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Audit;
using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Application.Documents.DownloadDocument;

public sealed class DownloadDocumentQueryHandler : IQueryHandler<DownloadDocumentQuery, DocumentDownloadDto>
{
    private readonly IDocumentReader _documents;
    private readonly IDocumentFileStore _files;
    private readonly IAuditLog _audit;

    public DownloadDocumentQueryHandler(IDocumentReader documents, IDocumentFileStore files, IAuditLog audit)
    {
        _documents = documents;
        _files = files;
        _audit = audit;
    }

    public async Task<DocumentDownloadDto> HandleAsync(
        DownloadDocumentQuery query,
        CancellationToken cancellationToken)
    {
        var file = await _documents.GetFileAsync(query.DocumentId, cancellationToken);
        var content = await _files.OpenReadAsync(file.StorageKey, cancellationToken);

        await _audit.RecordAsync(AuditAction.Downloaded, query.DocumentId, file.Name, cancellationToken);

        return new DocumentDownloadDto(content, file.Name, DocumentKindResolver.MediaTypeOf(file.Kind));
    }
}
