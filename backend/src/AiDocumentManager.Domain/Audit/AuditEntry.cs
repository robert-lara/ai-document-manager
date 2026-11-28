namespace AiDocumentManager.Domain.Audit;

public sealed class AuditEntry
{
    private AuditEntry()
    {
    }

    public Guid Id { get; private set; }

    public DateTime OccurredAtUtc { get; private set; }

    public Guid UserId { get; private set; }

    public AuditAction Action { get; private set; }

    public Guid DocumentId { get; private set; }

    public string DocumentName { get; private set; } = string.Empty;

    public static AuditEntry Create(Guid userId, AuditAction action, Guid documentId, string documentName, DateTime occurredAtUtc)
    {
        return new AuditEntry
        {
            Id = Guid.CreateVersion7(),
            OccurredAtUtc = occurredAtUtc,
            UserId = userId,
            Action = action,
            DocumentId = documentId,
            DocumentName = documentName
        };
    }
}
