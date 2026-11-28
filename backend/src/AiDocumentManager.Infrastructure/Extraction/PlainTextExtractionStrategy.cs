using System.Text;
using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Infrastructure.Extraction;

internal sealed class PlainTextExtractionStrategy : ITextExtractionStrategy
{
    private static readonly IReadOnlySet<DocumentKind> SupportedKinds = new HashSet<DocumentKind>
    {
        DocumentKind.PlainText,
        DocumentKind.Markdown,
        DocumentKind.Json,
        DocumentKind.Csv
    };

    public bool Supports(DocumentKind kind)
    {
        return SupportedKinds.Contains(kind);
    }

    public async Task<string> ExtractAsync(Stream content, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(content, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

        return await reader.ReadToEndAsync(cancellationToken);
    }
}
