using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Security;

namespace AiDocumentManager.Application.Documents.DeleteDocument;

public sealed class DeleteDocumentCommandHandler : ICommandHandler<DeleteDocumentCommand, Unit>
{
    private readonly IDocumentRepository _documents;
    private readonly IDocumentFileStore _files;
    private readonly IDocumentAccess _access;

    public DeleteDocumentCommandHandler(IDocumentRepository documents, IDocumentFileStore files, IDocumentAccess access)
    {
        _documents = documents;
        _files = files;
        _access = access;
    }

    public async Task<Unit> HandleAsync(DeleteDocumentCommand command, CancellationToken cancellationToken)
    {
        await _access.EnsureAsync(command.DocumentId, DocumentPermission.Delete, cancellationToken);

        var document = await _documents.GetAsync(command.DocumentId, cancellationToken);

        await _documents.RemoveAsync(document.Id, cancellationToken);
        await _files.DeleteAsync(document.StorageKey, cancellationToken);

        return Unit.Value;
    }
}
