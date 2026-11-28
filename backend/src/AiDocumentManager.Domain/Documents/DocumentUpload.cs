namespace AiDocumentManager.Domain.Documents;

public sealed record DocumentUpload(
    Guid Id,
    string FileName,
    long SizeInBytes,
    string StorageKey,
    Guid? FolderId,
    bool FileWithAssistant,
    Guid OwnerId,
    DateTime UploadedAtUtc);
