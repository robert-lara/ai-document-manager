using DocuVault.Domain.Documents;

namespace DocuVault.Application.Documents;

public sealed record DocumentFileDto(string Name, DocumentKind Kind, string StorageKey);
