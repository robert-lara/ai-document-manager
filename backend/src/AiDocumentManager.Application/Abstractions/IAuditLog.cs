using AiDocumentManager.Application.Documents;
using AiDocumentManager.Domain.Audit;

namespace AiDocumentManager.Application.Abstractions;

public interface IAuditLog
{
    Task RecordAsync(AuditAction action, Guid documentId, string documentName, CancellationToken cancellationToken);

    Task RecordManyAsync(AuditAction action, IReadOnlyCollection<DocumentFileReference> documents, CancellationToken cancellationToken);
}
