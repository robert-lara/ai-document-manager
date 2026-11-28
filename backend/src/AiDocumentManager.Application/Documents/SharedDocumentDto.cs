using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Application.Documents;

public sealed record SharedDocumentDto(
    Guid Id,
    string Name,
    DocumentKind Kind,
    long SizeInBytes,
    string Summary,
    DateTime UploadedAtUtc,
    string OwnerEmail,
    bool CanRead,
    bool CanDelete);
