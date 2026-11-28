using AiDocumentManager.Domain.Audit;

namespace AiDocumentManager.Application.Audit;

public sealed record AuditEntryDto(
    Guid Id,
    DateTime OccurredAtUtc,
    string UserEmail,
    string UserDisplayName,
    AuditAction Action,
    Guid DocumentId,
    string DocumentName);
