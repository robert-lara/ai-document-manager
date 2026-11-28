namespace AiDocumentManager.Domain.Exceptions;

public sealed class InvalidItemNameException : DomainException
{
    public InvalidItemNameException(IReadOnlyList<string> violations)
        : base(string.Join(" ", violations))
    {
    }
}
