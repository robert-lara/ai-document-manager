using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Security;
using AiDocumentManager.Domain.Audit;

namespace AiDocumentManager.Application.Documents.DeleteDocument;

public sealed class DeleteDocumentCommandHandler : ICommandHandler<DeleteDocumentCommand, Unit>
{
    private readonly IDocumentRepository _documents;
    private readonly IFileDeletionQueue _fileDeletions;
    private readonly IFileCleanupSignal _cleanup;
    private readonly ITransactionRunner _transactions;
    private readonly IDocumentAccess _access;
    private readonly IAuditLog _audit;

    public DeleteDocumentCommandHandler(
        IDocumentRepository documents,
        IFileDeletionQueue fileDeletions,
        IFileCleanupSignal cleanup,
        ITransactionRunner transactions,
        IDocumentAccess access,
        IAuditLog audit)
    {
        _documents = documents;
        _fileDeletions = fileDeletions;
        _cleanup = cleanup;
        _transactions = transactions;
        _access = access;
        _audit = audit;
    }

    public async Task<Unit> HandleAsync(DeleteDocumentCommand command, CancellationToken cancellationToken)
    {
        await _access.EnsureAsync(command.DocumentId, DocumentPermission.Delete, cancellationToken);

        var document = await _documents.GetAsync(command.DocumentId, cancellationToken);

        await _transactions.RunAsync(
            async token =>
            {
                await _documents.RemoveAsync(document.Id, token);
                await _fileDeletions.EnqueueAsync([document.StorageKey], token);
                await _audit.RecordAsync(AuditAction.Deleted, document.Id, document.Name, token);
            },
            cancellationToken);

        _cleanup.Notify();

        return Unit.Value;
    }
}
