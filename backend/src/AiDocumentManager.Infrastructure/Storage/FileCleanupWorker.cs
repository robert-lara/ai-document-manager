using System.Collections.Concurrent;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AiDocumentManager.Infrastructure.Storage;

internal sealed class FileCleanupWorker : BackgroundService
{
    private const int BatchSize = 500;
    private const int DeletionsAtOnce = 16;

    private readonly IServiceScopeFactory _scopes;
    private readonly IDocumentFileStore _files;
    private readonly FileCleanupSignal _signal;
    private readonly ILogger<FileCleanupWorker> _logger;

    public FileCleanupWorker(
        IServiceScopeFactory scopes,
        IDocumentFileStore files,
        FileCleanupSignal signal,
        ILogger<FileCleanupWorker> logger)
    {
        _scopes = scopes;
        _files = files;
        _signal = signal;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!await DeleteBatchAsync(stoppingToken))
                {
                    await _signal.WaitAsync(stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Deleting stored files stopped unexpectedly; retrying when the next delete arrives.");
                await _signal.WaitAsync(stoppingToken);
            }
        }
    }

    private async Task<bool> DeleteBatchAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopes.CreateAsyncScope();
        var queue = scope.ServiceProvider.GetRequiredService<FileDeletionQueue>();
        var pending = await queue.ListAsync(BatchSize, cancellationToken);
        var deleted = new ConcurrentBag<long>();

        await Parallel.ForEachAsync(
            pending,
            new ParallelOptions { MaxDegreeOfParallelism = DeletionsAtOnce, CancellationToken = cancellationToken },
            async (deletion, token) =>
            {
                try
                {
                    await _files.DeleteAsync(deletion.StorageKey, token);
                    deleted.Add(deletion.Id);
                }
                catch (Exception exception) when (!token.IsCancellationRequested)
                {
                    _logger.LogWarning(exception, "Could not delete stored file {StorageKey}; it will be retried.", deletion.StorageKey);
                }
            });

        await queue.RemoveAsync(deleted.ToList(), cancellationToken);

        return pending.Count == BatchSize && deleted.Count == pending.Count;
    }
}
