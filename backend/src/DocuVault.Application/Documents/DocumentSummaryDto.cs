using DocuVault.Domain.Documents;

namespace DocuVault.Application.Documents;

public sealed record DocumentSummaryDto(
    Guid Id,
    string Name,
    DocumentKind Kind,
    long SizeInBytes,
    string Summary,
    DateTime UploadedAtUtc);
