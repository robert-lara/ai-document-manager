using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Folders.GetFolderTree;

public sealed class GetFolderTreeQueryHandler : IQueryHandler<GetFolderTreeQuery, IReadOnlyList<FolderNodeDto>>
{
    private readonly IFolderReader _folders;

    public GetFolderTreeQueryHandler(IFolderReader folders)
    {
        _folders = folders;
    }

    public async Task<IReadOnlyList<FolderNodeDto>> HandleAsync(
        GetFolderTreeQuery query,
        CancellationToken cancellationToken)
    {
        var nodes = await _folders.ListAllAsync(cancellationToken);

        return nodes.OrderBy(node => node.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }
}
