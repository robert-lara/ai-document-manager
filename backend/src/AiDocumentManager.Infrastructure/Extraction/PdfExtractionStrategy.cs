using AiDocumentManager.Domain.Documents;
using UglyToad.PdfPig;

namespace AiDocumentManager.Infrastructure.Extraction;

internal sealed class PdfExtractionStrategy : ITextExtractionStrategy
{
    public bool Supports(DocumentKind kind)
    {
        return kind == DocumentKind.Pdf;
    }

    public Task<string> ExtractAsync(Stream content, CancellationToken cancellationToken)
    {
        return Task.Run(() => ReadAllPages(content, cancellationToken), cancellationToken);
    }

    private static string ReadAllPages(Stream content, CancellationToken cancellationToken)
    {
        using var document = PdfDocument.Open(content);
        var pageTexts = new List<string>();

        foreach (var page in document.GetPages())
        {
            cancellationToken.ThrowIfCancellationRequested();
            pageTexts.Add(page.Text);
        }

        return string.Join(Environment.NewLine, pageTexts);
    }
}
