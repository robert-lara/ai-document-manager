namespace AiDocumentManager.Domain.Exceptions;

public sealed class AccountLockedException : DomainException
{
    public AccountLockedException()
        : base("This account is locked. Try again later or ask an administrator.")
    {
    }
}
