namespace AiDocumentManager.Api.Contracts;

public sealed record SetDocumentGrantRequest(bool CanView, bool CanRead, bool CanDelete);
