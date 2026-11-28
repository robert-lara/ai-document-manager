using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Domain.Exceptions;

namespace AiDocumentManager.Domain.Folders;

public sealed class Folder
{
    private Folder()
    {
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public Guid? ParentFolderId { get; private set; }

    public Guid OwnerId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static Folder Create(string name, Guid? parentFolderId, Guid ownerId, DateTime createdAtUtc)
    {
        return new Folder
        {
            Id = Guid.CreateVersion7(),
            Name = ItemNameRules.Normalize(name),
            ParentFolderId = parentFolderId,
            OwnerId = ownerId,
            CreatedAtUtc = createdAtUtc
        };
    }

    public void MoveTo(Guid? newParentFolderId, FolderHierarchy hierarchy)
    {
        if (newParentFolderId is Guid parentId && hierarchy.IsSameOrDescendant(Id, parentId))
        {
            throw new InvalidFolderMoveException();
        }

        ParentFolderId = newParentFolderId;
    }
}
