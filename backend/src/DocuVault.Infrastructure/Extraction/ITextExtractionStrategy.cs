using DocuVault.Domain.Documents;

namespace DocuVault.Infrastructure.Extraction;

internal interface ITextExtractionStrategy
{
    bool Supports(DocumentKind kind);

    Task<string> ExtractAsync(Stream content, CancellationToken cancellationToken);
}
