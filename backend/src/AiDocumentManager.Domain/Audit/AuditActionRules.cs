namespace AiDocumentManager.Domain.Audit;

public static class AuditActionRules
{
    public static AuditAction ThroughClaude(AuditAction action)
    {
        return action switch
        {
            AuditAction.Uploaded => AuditAction.UploadedByClaude,
            AuditAction.Deleted => AuditAction.DeletedByClaude,
            _ => action
        };
    }
}
