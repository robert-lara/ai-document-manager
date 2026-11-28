using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Application.Documents;

public sealed record DocumentSummaryDto(
    Guid Id,
    string Name,
    DocumentKind Kind,
    long SizeInBytes,
    string Summary,
    DateTime UploadedAtUtc,
    DocumentProcessingState ProcessingState);
