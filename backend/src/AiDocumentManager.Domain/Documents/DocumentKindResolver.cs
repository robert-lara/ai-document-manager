using AiDocumentManager.Domain.Exceptions;

namespace AiDocumentManager.Domain.Documents;

public static class DocumentKindResolver
{
    private static readonly IReadOnlyDictionary<string, DocumentKind> KindsByExtension =
        new Dictionary<string, DocumentKind>(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"] = DocumentKind.Pdf,
            [".doc"] = DocumentKind.Doc,
            [".docx"] = DocumentKind.Docx,
            [".md"] = DocumentKind.Markdown,
            [".txt"] = DocumentKind.PlainText,
            [".json"] = DocumentKind.Json,
            [".csv"] = DocumentKind.Csv
        };

    public static bool IsSupported(string fileName)
    {
        return KindsByExtension.ContainsKey(Path.GetExtension(fileName));
    }

    public static DocumentKind FromFileName(string fileName)
    {
        if (!KindsByExtension.TryGetValue(Path.GetExtension(fileName), out var kind))
        {
            throw new UnsupportedDocumentKindException(fileName);
        }

        return kind;
    }

    public static string MediaTypeOf(DocumentKind kind)
    {
        return kind switch
        {
            DocumentKind.Pdf => "application/pdf",
            DocumentKind.Doc => "application/msword",
            DocumentKind.Docx => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            DocumentKind.Markdown => "text/markdown",
            DocumentKind.PlainText => "text/plain",
            DocumentKind.Json => "application/json",
            DocumentKind.Csv => "text/csv",
            _ => "application/octet-stream"
        };
    }
}
