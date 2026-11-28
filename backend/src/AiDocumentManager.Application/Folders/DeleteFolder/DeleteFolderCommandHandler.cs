using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Audit;
using AiDocumentManager.Domain.Folders;

namespace AiDocumentManager.Application.Folders.DeleteFolder;

public sealed class DeleteFolderCommandHandler : ICommandHandler<DeleteFolderCommand, Unit>
{
    private readonly IFolderRepository _folders;
    private readonly IDocumentRepository _documents;
    private readonly IDocumentFileStore _files;
    private readonly IAuditLog _audit;

    public DeleteFolderCommandHandler(
        IFolderRepository folders,
        IDocumentRepository documents,
        IDocumentFileStore files,
        IAuditLog audit)
    {
        _folders = folders;
        _documents = documents;
        _files = files;
        _audit = audit;
    }

    public async Task<Unit> HandleAsync(DeleteFolderCommand command, CancellationToken cancellationToken)
    {
        var folder = await _folders.GetAsync(command.FolderId, cancellationToken);
        var hierarchy = new FolderHierarchy(await _folders.ListAllAsync(cancellationToken));
        var documents = await _documents.ListInFoldersAsync(hierarchy.SubtreeIdsOf(folder.Id), cancellationToken);

        await _folders.RemoveAsync(folder.Id, cancellationToken);

        foreach (var document in documents)
        {
            await _files.DeleteAsync(document.StorageKey, cancellationToken);
            await _audit.RecordAsync(AuditAction.Deleted, document.Id, document.Name, cancellationToken);
        }

        return Unit.Value;
    }
}
