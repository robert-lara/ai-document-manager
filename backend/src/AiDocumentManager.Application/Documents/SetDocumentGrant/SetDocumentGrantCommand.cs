namespace AiDocumentManager.Application.Documents.SetDocumentGrant;

public sealed record SetDocumentGrantCommand(Guid DocumentId, Guid UserId, bool CanView, bool CanRead, bool CanDelete);
