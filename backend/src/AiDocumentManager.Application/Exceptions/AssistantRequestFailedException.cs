namespace AiDocumentManager.Application.Exceptions;

public sealed class AssistantRequestFailedException : Exception
{
    public AssistantRequestFailedException(Exception innerException)
        : base("The assistant could not complete the request. Please try again.", innerException)
    {
    }
}
