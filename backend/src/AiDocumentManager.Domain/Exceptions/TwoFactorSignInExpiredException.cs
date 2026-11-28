namespace AiDocumentManager.Domain.Exceptions;

public sealed class TwoFactorSignInExpiredException : DomainException
{
    public TwoFactorSignInExpiredException()
        : base("Your sign-in timed out. Enter your email and password again.")
    {
    }
}
