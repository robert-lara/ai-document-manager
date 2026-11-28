namespace AiDocumentManager.Domain.Exceptions;

public sealed class FolderNotFoundException : DomainException
{
    public FolderNotFoundException(Guid folderId)
        : base($"Folder {folderId} does not exist.")
    {
    }
}
