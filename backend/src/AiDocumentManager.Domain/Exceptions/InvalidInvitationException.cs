namespace AiDocumentManager.Domain.Exceptions;

public sealed class InvalidInvitationException : DomainException
{
    public InvalidInvitationException()
        : base("This invitation is invalid, expired or already used.")
    {
    }
}
