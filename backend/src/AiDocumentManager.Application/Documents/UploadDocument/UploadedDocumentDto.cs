namespace AiDocumentManager.Application.Documents.UploadDocument;

public sealed record UploadedDocumentDto(Guid DocumentId, Guid? FolderId, string FolderPath);
