namespace AiDocumentManager.Domain.Audit;

public enum AuditAction
{
    Uploaded,
    Downloaded,
    ReadByAssistant,
    ReadByClaude,
    Deleted,
    UploadedByClaude,
    DeletedByClaude
}
