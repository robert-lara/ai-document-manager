namespace AiDocumentManager.Application.Documents.MoveDocument;

public sealed record MoveDocumentCommand(Guid DocumentId, Guid? DestinationFolderId);
