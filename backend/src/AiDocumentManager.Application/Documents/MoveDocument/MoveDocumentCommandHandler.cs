using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Placement;
using AiDocumentManager.Application.Security;

namespace AiDocumentManager.Application.Documents.MoveDocument;

public sealed class MoveDocumentCommandHandler : ICommandHandler<MoveDocumentCommand, Unit>
{
    private readonly IDocumentRepository _documents;
    private readonly PlacementGuard _placement;
    private readonly IDocumentAccess _access;

    public MoveDocumentCommandHandler(IDocumentRepository documents, PlacementGuard placement, IDocumentAccess access)
    {
        _documents = documents;
        _placement = placement;
        _access = access;
    }

    public async Task<Unit> HandleAsync(MoveDocumentCommand command, CancellationToken cancellationToken)
    {
        await _access.EnsureAsync(command.DocumentId, DocumentPermission.Manage, cancellationToken);

        var document = await _documents.GetAsync(command.DocumentId, cancellationToken);

        if (document.FolderId == command.DestinationFolderId)
        {
            return Unit.Value;
        }

        await _placement.EnsureFolderExistsAsync(command.DestinationFolderId, cancellationToken);
        await _placement.EnsureDocumentNameIsAvailableAsync(command.DestinationFolderId, document.Name, cancellationToken);

        document.MoveTo(command.DestinationFolderId);
        await _documents.UpdateAsync(document, cancellationToken);

        return Unit.Value;
    }
}
