namespace AiDocumentManager.Domain.Exceptions;

public sealed class InvalidTwoFactorCodeException : DomainException
{
    public InvalidTwoFactorCodeException()
        : base("The code is not valid. Try again.")
    {
    }
}
