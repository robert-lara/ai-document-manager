namespace AiDocumentManager.Domain.Exceptions;

public sealed class UserNotFoundException : DomainException
{
    public UserNotFoundException(Guid userId)
        : base($"The user '{userId}' does not exist.")
    {
    }
}
