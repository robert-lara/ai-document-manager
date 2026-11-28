namespace AiDocumentManager.Application.Documents.UploadDocument;

public sealed record UploadDocumentCommand(
    string FileName,
    long SizeInBytes,
    Stream Content,
    Guid? FolderId,
    UploadPlacement Placement);
