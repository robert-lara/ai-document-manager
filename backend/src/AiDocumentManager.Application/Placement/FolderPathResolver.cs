using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Domain.Folders;

namespace AiDocumentManager.Application.Placement;

public sealed class FolderPathResolver
{
    private const char SegmentSeparator = '/';
    private const int MaximumDepth = 4;

    private readonly IFolderRepository _folders;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _clock;

    public FolderPathResolver(IFolderRepository folders, ICurrentUser currentUser, TimeProvider clock)
    {
        _folders = folders;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<Guid?> EnsurePathAsync(string pathText, CancellationToken cancellationToken)
    {
        var knownFolders = (await _folders.ListAllAsync(cancellationToken)).ToList();
        Guid? parentId = null;

        foreach (var segment in ValidSegmentsOf(pathText))
        {
            var matches = ChildrenNamed(knownFolders, parentId, segment);
            var folder = matches.Count > 0
                ? matches[0]
                : await CreateAsync(knownFolders, segment, parentId, cancellationToken);

            parentId = folder.Id;
        }

        return parentId;
    }

    private static IEnumerable<string> ValidSegmentsOf(string pathText)
    {
        return pathText
            .Split(SegmentSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(segment => ItemNameRules.FindViolations(segment).Count == 0)
            .Take(MaximumDepth);
    }

    private static IReadOnlyList<Folder> ChildrenNamed(IEnumerable<Folder> folders, Guid? parentId, string name)
    {
        return folders
            .Where(folder =>
                folder.ParentFolderId == parentId && string.Equals(folder.Name, name, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private async Task<Folder> CreateAsync(
        List<Folder> knownFolders,
        string name,
        Guid? parentId,
        CancellationToken cancellationToken)
    {
        var folder = Folder.Create(name, parentId, _currentUser.UserId, _clock.GetUtcNow().UtcDateTime);

        await _folders.AddAsync(folder, cancellationToken);
        knownFolders.Add(folder);

        return folder;
    }
}
