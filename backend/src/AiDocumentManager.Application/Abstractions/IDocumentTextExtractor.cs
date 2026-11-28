using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Application.Abstractions;

public interface IDocumentTextExtractor
{
    Task<string> ExtractAsync(DocumentKind kind, Stream content, CancellationToken cancellationToken);
}
