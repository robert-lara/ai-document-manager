namespace AiDocumentManager.Domain.Exceptions;

public sealed class InvalidFolderMoveException : DomainException
{
    public InvalidFolderMoveException()
        : base("A folder cannot be moved into itself or into one of its own subfolders.")
    {
    }
}
