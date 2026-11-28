namespace AiDocumentManager.Domain.Exceptions;

public sealed class UnsupportedDocumentKindException : DomainException
{
    public UnsupportedDocumentKindException(string fileName)
        : base($"'{fileName}' is not a supported file type. Supported types are pdf, doc, docx, md, txt, json and csv.")
    {
    }
}
