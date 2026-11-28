using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Infrastructure.Extraction;

internal interface ITextExtractionStrategy
{
    bool Supports(DocumentKind kind);

    Task<string> ExtractAsync(Stream content, CancellationToken cancellationToken);
}
