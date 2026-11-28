using AiDocumentManager.Api.Security;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Documents.ProcessDocument;

namespace AiDocumentManager.Api.Processing;

internal sealed class DocumentProcessingWorker : BackgroundService
{
    private const int BatchSize = 20;
    private const int DocumentsAtOnce = 3;

    private readonly IServiceScopeFactory _scopes;
    private readonly DocumentProcessingSignal _signal;
    private readonly ILogger<DocumentProcessingWorker> _logger;

    public DocumentProcessingWorker(
        IServiceScopeFactory scopes,
        DocumentProcessingSignal signal,
        ILogger<DocumentProcessingWorker> logger)
    {
        _scopes = scopes;
        _signal = signal;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var pending = await ListPendingAsync(stoppingToken);

                if (pending.Count == 0)
                {
                    await _signal.WaitAsync(stoppingToken);
                    continue;
                }

                await Parallel.ForEachAsync(
                    pending,
                    new ParallelOptions { MaxDegreeOfParallelism = DocumentsAtOnce, CancellationToken = stoppingToken },
                    ProcessAsync);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Document processing stopped unexpectedly; retrying when the next upload arrives.");
                await _signal.WaitAsync(stoppingToken);
            }
        }
    }

    private async Task<IReadOnlyList<PendingDocument>> ListPendingAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopes.CreateAsyncScope();

        return await scope.ServiceProvider.GetRequiredService<IDocumentProcessingQueue>().ListPendingAsync(BatchSize, cancellationToken);
    }

    private async ValueTask ProcessAsync(PendingDocument pending, CancellationToken cancellationToken)
    {
        await using var scope = _scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<DocumentOwnerUser>().ActAs(pending.OwnerId);

        try
        {
            var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<ProcessDocumentCommand, Unit>>();
            await handler.HandleAsync(new ProcessDocumentCommand(pending.DocumentId), cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(exception, "Could not process document {DocumentId}; marking it unreadable.", pending.DocumentId);
            await scope.ServiceProvider.GetRequiredService<IDocumentProcessingQueue>().MarkUnreadableAsync(pending.DocumentId, CancellationToken.None);
        }
    }
}
