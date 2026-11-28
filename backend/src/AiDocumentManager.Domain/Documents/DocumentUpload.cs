namespace AiDocumentManager.Domain.Documents;

public sealed record DocumentUpload(
    Guid Id,
    string FileName,
    long SizeInBytes,
    string StorageKey,
    string ExtractedText,
    string Summary,
    Guid? FolderId,
    Guid OwnerId,
    DateTime UploadedAtUtc);
