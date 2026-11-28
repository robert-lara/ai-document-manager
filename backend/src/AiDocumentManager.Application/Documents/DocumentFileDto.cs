using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Application.Documents;

public sealed record DocumentFileDto(string Name, DocumentKind Kind, string StorageKey);
