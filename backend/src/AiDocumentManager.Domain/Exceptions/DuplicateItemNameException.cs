namespace AiDocumentManager.Domain.Exceptions;

public sealed class DuplicateItemNameException : DomainException
{
    public DuplicateItemNameException(string name)
        : base($"An item named '{name}' already exists in that location.")
    {
    }
}
