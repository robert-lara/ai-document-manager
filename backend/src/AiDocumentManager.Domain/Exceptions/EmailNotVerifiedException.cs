namespace AiDocumentManager.Domain.Exceptions;

public sealed class EmailNotVerifiedException : DomainException
{
    public EmailNotVerifiedException()
        : base("Verify your email address before signing in.")
    {
    }
}
