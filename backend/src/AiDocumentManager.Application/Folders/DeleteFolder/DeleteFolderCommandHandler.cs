using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Audit;
using AiDocumentManager.Domain.Folders;

namespace AiDocumentManager.Application.Folders.DeleteFolder;

public sealed class DeleteFolderCommandHandler : ICommandHandler<DeleteFolderCommand, Unit>
{
    private readonly IFolderRepository _folders;
    private readonly IDocumentRepository _documents;
    private readonly IFileDeletionQueue _fileDeletions;
    private readonly IFileCleanupSignal _cleanup;
    private readonly ITransactionRunner _transactions;
    private readonly IAuditLog _audit;

    public DeleteFolderCommandHandler(
        IFolderRepository folders,
        IDocumentRepository documents,
        IFileDeletionQueue fileDeletions,
        IFileCleanupSignal cleanup,
        ITransactionRunner transactions,
        IAuditLog audit)
    {
        _folders = folders;
        _documents = documents;
        _fileDeletions = fileDeletions;
        _cleanup = cleanup;
        _transactions = transactions;
        _audit = audit;
    }

    public async Task<Unit> HandleAsync(DeleteFolderCommand command, CancellationToken cancellationToken)
    {
        var folder = await _folders.GetAsync(command.FolderId, cancellationToken);
        var hierarchy = new FolderHierarchy(await _folders.ListAllAsync(cancellationToken));
        var documents = await _documents.ListFilesInFoldersAsync(hierarchy.SubtreeIdsOf(folder.Id), cancellationToken);

        await _transactions.RunAsync(
            async token =>
            {
                await _folders.RemoveAsync(folder.Id, token);
                await _fileDeletions.EnqueueAsync(documents.Select(document => document.StorageKey).ToList(), token);
                await _audit.RecordManyAsync(AuditAction.Deleted, documents, token);
            },
            cancellationToken);

        _cleanup.Notify();

        return Unit.Value;
    }
}
