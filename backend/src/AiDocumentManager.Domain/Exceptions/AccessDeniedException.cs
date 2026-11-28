namespace AiDocumentManager.Domain.Exceptions;

public sealed class AccessDeniedException : DomainException
{
    public AccessDeniedException()
        : base("You do not have permission to do that.")
    {
    }
}
