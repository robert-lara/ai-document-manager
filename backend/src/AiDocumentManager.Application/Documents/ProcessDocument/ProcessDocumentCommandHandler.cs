using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Folders;
using AiDocumentManager.Application.Placement;
using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Domain.Exceptions;

namespace AiDocumentManager.Application.Documents.ProcessDocument;

public sealed class ProcessDocumentCommandHandler : ICommandHandler<ProcessDocumentCommand, Unit>
{
    private readonly IDocumentRepository _documents;
    private readonly IDocumentFileStore _files;
    private readonly IDocumentTextExtractor _extractor;
    private readonly IDocumentSummarizer _summarizer;
    private readonly IFolderSuggester _suggester;
    private readonly IFolderReader _folderReader;
    private readonly FolderPathResolver _pathResolver;
    private readonly ICurrentUser _currentUser;

    public ProcessDocumentCommandHandler(
        IDocumentRepository documents,
        IDocumentFileStore files,
        IDocumentTextExtractor extractor,
        IDocumentSummarizer summarizer,
        IFolderSuggester suggester,
        IFolderReader folderReader,
        FolderPathResolver pathResolver,
        ICurrentUser currentUser)
    {
        _documents = documents;
        _files = files;
        _extractor = extractor;
        _summarizer = summarizer;
        _suggester = suggester;
        _folderReader = folderReader;
        _pathResolver = pathResolver;
        _currentUser = currentUser;
    }

    public async Task<Unit> HandleAsync(ProcessDocumentCommand command, CancellationToken cancellationToken)
    {
        var document = await _documents.GetAsync(command.DocumentId, cancellationToken);

        if (document.OwnerId != _currentUser.UserId)
        {
            throw new AccessDeniedException();
        }

        if (document.ProcessingState != DocumentProcessingState.Processing)
        {
            return Unit.Value;
        }

        var text = await TryExtractTextAsync(document, cancellationToken);

        if (text is null)
        {
            document.MarkUnreadable();
            await _documents.UpdateAsync(document, cancellationToken);

            return Unit.Value;
        }

        var summary = await _summarizer.SummarizeAsync(document.Name, text, cancellationToken);

        if (document.FileWithAssistant)
        {
            await FileAsync(document, text, cancellationToken);
        }

        document.CompleteProcessing(text, summary);
        await _documents.UpdateAsync(document, cancellationToken);

        return Unit.Value;
    }

    private async Task<string?> TryExtractTextAsync(StoredDocument document, CancellationToken cancellationToken)
    {
        await using var stored = await _files.OpenReadAsync(document.StorageKey, cancellationToken);

        try
        {
            return await _extractor.ExtractAsync(document.Kind, stored, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return null;
        }
    }

    private async Task FileAsync(StoredDocument document, string text, CancellationToken cancellationToken)
    {
        var nodes = await _folderReader.ListAllAsync(cancellationToken);
        var paths = new FolderPathBuilder(nodes);
        var existingPaths = nodes.Select(node => paths.PathTextOf(node.Id)).Order().ToList();
        var suggestedPath = await _suggester.SuggestFolderPathAsync(document.Name, text, existingPaths, cancellationToken);
        var folderId = await _pathResolver.EnsurePathAsync(suggestedPath, cancellationToken);

        if (folderId is not null
            && folderId != document.FolderId
            && !await _documents.NameExistsAsync(folderId, document.Name, cancellationToken))
        {
            document.MoveTo(folderId);
        }
    }
}
