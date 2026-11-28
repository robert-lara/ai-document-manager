namespace AiDocumentManager.Application.Audit.ListAuditEntries;

public sealed record ListAuditEntriesQuery(int Take, DateTime? Before);
