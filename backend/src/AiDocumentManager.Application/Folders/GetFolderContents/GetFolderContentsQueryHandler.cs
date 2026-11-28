using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Folders.GetFolderContents;

public sealed class GetFolderContentsQueryHandler : IQueryHandler<GetFolderContentsQuery, FolderContentsDto>
{
    private readonly IFolderReader _folders;
    private readonly IDocumentReader _documents;

    public GetFolderContentsQueryHandler(IFolderReader folders, IDocumentReader documents)
    {
        _folders = folders;
        _documents = documents;
    }

    public async Task<FolderContentsDto> HandleAsync(
        GetFolderContentsQuery query,
        CancellationToken cancellationToken)
    {
        var nodes = await _folders.ListAllAsync(cancellationToken);
        var breadcrumbs = new FolderPathBuilder(nodes).BreadcrumbsTo(query.FolderId);
        var subfolders = nodes
            .Where(node => node.ParentFolderId == query.FolderId)
            .OrderBy(node => node.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        var documents = await _documents.ListInFolderAsync(query.FolderId, query.Page, cancellationToken);
        var totalSize = await _documents.TotalSizeInFolderAsync(query.FolderId, cancellationToken);

        return new FolderContentsDto(query.FolderId, breadcrumbs, subfolders, documents, totalSize);
    }
}
