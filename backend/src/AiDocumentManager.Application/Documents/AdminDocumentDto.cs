using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Application.Documents;

public sealed record AdminDocumentDto(
    Guid Id,
    string Name,
    DocumentKind Kind,
    long SizeInBytes,
    string Summary,
    DateTime UploadedAtUtc,
    Guid OwnerId,
    string OwnerEmail);
