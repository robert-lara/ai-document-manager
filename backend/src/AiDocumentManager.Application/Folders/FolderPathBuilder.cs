using AiDocumentManager.Domain.Exceptions;

namespace AiDocumentManager.Application.Folders;

public sealed class FolderPathBuilder
{
    private const string RootPathText = "/";
    private const string SegmentSeparator = "/";

    private readonly IReadOnlyDictionary<Guid, FolderNodeDto> _nodesById;

    public FolderPathBuilder(IEnumerable<FolderNodeDto> nodes)
    {
        _nodesById = nodes.ToDictionary(node => node.Id);
    }

    public bool Contains(Guid? folderId)
    {
        return folderId is Guid id && _nodesById.ContainsKey(id);
    }

    public string PathTextOrDefault(Guid? folderId, string fallback)
    {
        return folderId is null || Contains(folderId) ? PathTextOf(folderId) : fallback;
    }

    public IReadOnlyList<FolderNodeDto> BreadcrumbsTo(Guid? folderId)
    {
        var breadcrumbs = new List<FolderNodeDto>();
        var currentId = folderId;

        while (currentId is Guid id)
        {
            var node = FindNode(id);
            breadcrumbs.Insert(0, node);
            currentId = node.ParentFolderId;
        }

        return breadcrumbs;
    }

    public string PathTextOf(Guid? folderId)
    {
        var breadcrumbs = BreadcrumbsTo(folderId);

        if (breadcrumbs.Count == 0)
        {
            return RootPathText;
        }

        return SegmentSeparator + string.Join(SegmentSeparator, breadcrumbs.Select(node => node.Name));
    }

    private FolderNodeDto FindNode(Guid folderId)
    {
        if (!_nodesById.TryGetValue(folderId, out var node))
        {
            throw new FolderNotFoundException(folderId);
        }

        return node;
    }
}
