namespace AiDocumentManager.Domain.Exceptions;

public sealed class DocumentNotFoundException : DomainException
{
    public DocumentNotFoundException(Guid documentId)
        : base($"Document {documentId} does not exist.")
    {
    }
}
