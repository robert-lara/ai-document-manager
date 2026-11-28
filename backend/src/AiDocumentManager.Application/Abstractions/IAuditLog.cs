using AiDocumentManager.Domain.Audit;

namespace AiDocumentManager.Application.Abstractions;

public interface IAuditLog
{
    Task RecordAsync(AuditAction action, Guid documentId, string documentName, CancellationToken cancellationToken);
}
