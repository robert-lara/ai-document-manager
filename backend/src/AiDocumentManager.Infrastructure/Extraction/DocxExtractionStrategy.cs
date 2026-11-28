using AiDocumentManager.Domain.Documents;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace AiDocumentManager.Infrastructure.Extraction;

internal sealed class DocxExtractionStrategy : ITextExtractionStrategy
{
    public bool Supports(DocumentKind kind)
    {
        return kind == DocumentKind.Docx;
    }

    public Task<string> ExtractAsync(Stream content, CancellationToken cancellationToken)
    {
        return Task.Run(() => ReadAllParagraphs(content), cancellationToken);
    }

    private static string ReadAllParagraphs(Stream content)
    {
        using var document = WordprocessingDocument.Open(content, isEditable: false);
        var paragraphs = document.MainDocumentPart?.Document?.Body?.Descendants<Paragraph>() ?? [];

        return string.Join(Environment.NewLine, paragraphs.Select(paragraph => paragraph.InnerText));
    }
}
