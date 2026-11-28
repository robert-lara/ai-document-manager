using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Folders;
using AiDocumentManager.Application.Placement;
using AiDocumentManager.Domain.Audit;
using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Application.Documents.UploadDocument;

public sealed class UploadDocumentCommandHandler : ICommandHandler<UploadDocumentCommand, UploadedDocumentDto>
{
    private readonly IDocumentRepository _documents;
    private readonly IFolderReader _folderReader;
    private readonly IDocumentFileStore _files;
    private readonly PlacementGuard _placement;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditLog _audit;
    private readonly IDocumentProcessingSignal _processing;
    private readonly TimeProvider _clock;

    public UploadDocumentCommandHandler(
        IDocumentRepository documents,
        IFolderReader folderReader,
        IDocumentFileStore files,
        PlacementGuard placement,
        ICurrentUser currentUser,
        IAuditLog audit,
        IDocumentProcessingSignal processing,
        TimeProvider clock)
    {
        _documents = documents;
        _folderReader = folderReader;
        _files = files;
        _placement = placement;
        _currentUser = currentUser;
        _audit = audit;
        _processing = processing;
        _clock = clock;
    }

    public async Task<UploadedDocumentDto> HandleAsync(
        UploadDocumentCommand command,
        CancellationToken cancellationToken)
    {
        var name = ItemNameRules.Normalize(command.FileName);

        await _placement.EnsureFolderExistsAsync(command.FolderId, cancellationToken);
        await _placement.EnsureDocumentNameIsAvailableAsync(command.FolderId, name, cancellationToken);

        var documentId = Guid.CreateVersion7();
        var storageKey = await _files.SaveAsync(documentId, command.Content, cancellationToken);

        try
        {
            await RegisterAsync(documentId, name, storageKey, command, cancellationToken);
        }
        catch
        {
            await _files.DeleteAsync(storageKey, CancellationToken.None);
            throw;
        }

        _processing.Notify();

        var paths = new FolderPathBuilder(await _folderReader.ListAllAsync(cancellationToken));

        return new UploadedDocumentDto(documentId, command.FolderId, paths.PathTextOf(command.FolderId));
    }

    private async Task RegisterAsync(
        Guid documentId,
        string name,
        string storageKey,
        UploadDocumentCommand command,
        CancellationToken cancellationToken)
    {
        var upload = new DocumentUpload(
            documentId,
            name,
            command.SizeInBytes,
            storageKey,
            command.FolderId,
            command.Placement == UploadPlacement.SuggestedByAssistant,
            _currentUser.UserId,
            _clock.GetUtcNow().UtcDateTime);

        await _documents.AddAsync(StoredDocument.Create(upload), cancellationToken);
        await _audit.RecordAsync(AuditAction.Uploaded, documentId, name, cancellationToken);
    }
}
