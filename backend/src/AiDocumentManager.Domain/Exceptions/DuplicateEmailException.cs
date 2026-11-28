namespace AiDocumentManager.Domain.Exceptions;

public sealed class DuplicateEmailException : DomainException
{
    public DuplicateEmailException(string email)
        : base($"An account for '{email}' already exists.")
    {
    }
}
