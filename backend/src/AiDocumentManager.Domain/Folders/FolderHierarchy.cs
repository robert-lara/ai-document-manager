namespace AiDocumentManager.Domain.Folders;

public sealed class FolderHierarchy
{
    private readonly IReadOnlyDictionary<Guid, Guid?> _parentByFolderId;

    public FolderHierarchy(IEnumerable<Folder> folders)
    {
        _parentByFolderId = folders.ToDictionary(folder => folder.Id, folder => folder.ParentFolderId);
    }

    public bool IsSameOrDescendant(Guid ancestorId, Guid candidateId)
    {
        Guid? current = candidateId;

        while (current is Guid currentId)
        {
            if (currentId == ancestorId)
            {
                return true;
            }

            current = _parentByFolderId.GetValueOrDefault(currentId);
        }

        return false;
    }

    public IReadOnlyCollection<Guid> SubtreeIdsOf(Guid rootId)
    {
        return _parentByFolderId.Keys
            .Where(folderId => IsSameOrDescendant(rootId, folderId))
            .ToList();
    }
}
