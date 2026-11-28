using DocuVault.Domain.Documents;

namespace DocuVault.Application.Abstractions;

public interface IDocumentTextExtractor
{
    Task<string> ExtractAsync(DocumentKind kind, Stream content, CancellationToken cancellationToken);
}
