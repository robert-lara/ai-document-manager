namespace AiDocumentManager.Application.Exceptions;

public sealed class DocumentTextExtractionFailedException : Exception
{
    public DocumentTextExtractionFailedException(string fileName, Exception innerException)
        : base($"The text of '{fileName}' could not be read. The file may be corrupt or protected.", innerException)
    {
    }
}
