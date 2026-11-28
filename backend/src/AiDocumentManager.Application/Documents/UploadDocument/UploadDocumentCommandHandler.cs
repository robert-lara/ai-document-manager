using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Exceptions;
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
    private readonly IDocumentTextExtractor _extractor;
    private readonly IDocumentSummarizer _summarizer;
    private readonly IFolderSuggester _suggester;
    private readonly PlacementGuard _placement;
    private readonly FolderPathResolver _pathResolver;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditLog _audit;
    private readonly TimeProvider _clock;

    public UploadDocumentCommandHandler(
        IDocumentRepository documents,
        IFolderReader folderReader,
        IDocumentFileStore files,
        IDocumentTextExtractor extractor,
        IDocumentSummarizer summarizer,
        IFolderSuggester suggester,
        PlacementGuard placement,
        FolderPathResolver pathResolver,
        ICurrentUser currentUser,
        IAuditLog audit,
        TimeProvider clock)
    {
        _documents = documents;
        _folderReader = folderReader;
        _files = files;
        _extractor = extractor;
        _summarizer = summarizer;
        _suggester = suggester;
        _placement = placement;
        _pathResolver = pathResolver;
        _currentUser = currentUser;
        _audit = audit;
        _clock = clock;
    }

    public async Task<UploadedDocumentDto> HandleAsync(
        UploadDocumentCommand command,
        CancellationToken cancellationToken)
    {
        var name = ItemNameRules.Normalize(command.FileName);

        await EnsureChosenFolderAcceptsAsync(command, name, cancellationToken);

        var documentId = Guid.CreateVersion7();
        var storageKey = await _files.SaveAsync(documentId, command.Content, cancellationToken);

        try
        {
            var folderId = await RegisterAsync(documentId, name, storageKey, command, cancellationToken);

            return await DescribeAsync(documentId, folderId, cancellationToken);
        }
        catch
        {
            await _files.DeleteAsync(storageKey, CancellationToken.None);
            throw;
        }
    }

    private async Task EnsureChosenFolderAcceptsAsync(
        UploadDocumentCommand command,
        string name,
        CancellationToken cancellationToken)
    {
        if (command.Placement != UploadPlacement.InChosenFolder)
        {
            return;
        }

        await _placement.EnsureFolderExistsAsync(command.FolderId, cancellationToken);
        await _placement.EnsureDocumentNameIsAvailableAsync(command.FolderId, name, cancellationToken);
    }

    private async Task<Guid?> RegisterAsync(
        Guid documentId,
        string name,
        string storageKey,
        UploadDocumentCommand command,
        CancellationToken cancellationToken)
    {
        var text = await ExtractTextAsync(name, storageKey, cancellationToken);
        var summary = await _summarizer.SummarizeAsync(name, text, cancellationToken);
        var folderId = await ChooseFolderAsync(command, name, text, cancellationToken);
        var upload = new DocumentUpload(
            documentId,
            name,
            command.SizeInBytes,
            storageKey,
            text,
            summary,
            folderId,
            _currentUser.UserId,
            _clock.GetUtcNow().UtcDateTime);

        await _documents.AddAsync(StoredDocument.Create(upload), cancellationToken);
        await _audit.RecordAsync(AuditAction.Uploaded, documentId, name, cancellationToken);

        return folderId;
    }

    private async Task<Guid?> ChooseFolderAsync(
        UploadDocumentCommand command,
        string name,
        string text,
        CancellationToken cancellationToken)
    {
        if (command.Placement == UploadPlacement.InChosenFolder)
        {
            return command.FolderId;
        }

        var existingPaths = await ListExistingFolderPathsAsync(cancellationToken);
        var suggestedPath = await _suggester.SuggestFolderPathAsync(name, text, existingPaths, cancellationToken);
        var folderId = await _pathResolver.EnsurePathAsync(suggestedPath, cancellationToken);

        await _placement.EnsureDocumentNameIsAvailableAsync(folderId, name, cancellationToken);

        return folderId;
    }

    private async Task<IReadOnlyList<string>> ListExistingFolderPathsAsync(CancellationToken cancellationToken)
    {
        var nodes = await _folderReader.ListAllAsync(cancellationToken);
        var paths = new FolderPathBuilder(nodes);

        return nodes.Select(node => paths.PathTextOf(node.Id)).Order().ToList();
    }

    private async Task<UploadedDocumentDto> DescribeAsync(
        Guid documentId,
        Guid? folderId,
        CancellationToken cancellationToken)
    {
        var paths = new FolderPathBuilder(await _folderReader.ListAllAsync(cancellationToken));

        return new UploadedDocumentDto(documentId, folderId, paths.PathTextOf(folderId));
    }

    private async Task<string> ExtractTextAsync(string name, string storageKey, CancellationToken cancellationToken)
    {
        var kind = DocumentKindResolver.FromFileName(name);
        await using var stored = await _files.OpenReadAsync(storageKey, cancellationToken);

        try
        {
            return await _extractor.ExtractAsync(kind, stored, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new DocumentTextExtractionFailedException(name, exception);
        }
    }
}
