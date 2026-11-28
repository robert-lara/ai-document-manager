using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Security;
using AiDocumentManager.Domain.Audit;

namespace AiDocumentManager.Application.Documents.DeleteDocument;

public sealed class DeleteDocumentCommandHandler : ICommandHandler<DeleteDocumentCommand, Unit>
{
    private readonly IDocumentRepository _documents;
    private readonly IDocumentFileStore _files;
    private readonly IDocumentAccess _access;
    private readonly IAuditLog _audit;

    public DeleteDocumentCommandHandler(IDocumentRepository documents, IDocumentFileStore files, IDocumentAccess access, IAuditLog audit)
    {
        _documents = documents;
        _files = files;
        _access = access;
        _audit = audit;
    }

    public async Task<Unit> HandleAsync(DeleteDocumentCommand command, CancellationToken cancellationToken)
    {
        await _access.EnsureAsync(command.DocumentId, DocumentPermission.Delete, cancellationToken);

        var document = await _documents.GetAsync(command.DocumentId, cancellationToken);

        await _documents.RemoveAsync(document.Id, cancellationToken);
        await _files.DeleteAsync(document.StorageKey, cancellationToken);
        await _audit.RecordAsync(AuditAction.Deleted, document.Id, document.Name, cancellationToken);

        return Unit.Value;
    }
}
