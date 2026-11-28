using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Folders;

namespace AiDocumentManager.Application.Folders.DeleteFolder;

public sealed class DeleteFolderCommandHandler : ICommandHandler<DeleteFolderCommand, Unit>
{
    private readonly IFolderRepository _folders;
    private readonly IDocumentRepository _documents;
    private readonly IDocumentFileStore _files;

    public DeleteFolderCommandHandler(
        IFolderRepository folders,
        IDocumentRepository documents,
        IDocumentFileStore files)
    {
        _folders = folders;
        _documents = documents;
        _files = files;
    }

    public async Task<Unit> HandleAsync(DeleteFolderCommand command, CancellationToken cancellationToken)
    {
        var folder = await _folders.GetAsync(command.FolderId, cancellationToken);
        var hierarchy = new FolderHierarchy(await _folders.ListAllAsync(cancellationToken));
        var storageKeys = await _documents.ListStorageKeysInFoldersAsync(
            hierarchy.SubtreeIdsOf(folder.Id),
            cancellationToken);

        await _folders.RemoveAsync(folder.Id, cancellationToken);

        foreach (var storageKey in storageKeys)
        {
            await _files.DeleteAsync(storageKey, cancellationToken);
        }

        return Unit.Value;
    }
}
