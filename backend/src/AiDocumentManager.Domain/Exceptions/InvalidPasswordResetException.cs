namespace AiDocumentManager.Domain.Exceptions;

public sealed class InvalidPasswordResetException : DomainException
{
    public InvalidPasswordResetException()
        : base("The reset link is invalid or has expired. Ask for a new one.")
    {
    }
}
