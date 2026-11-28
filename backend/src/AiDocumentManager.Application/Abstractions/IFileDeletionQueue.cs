namespace AiDocumentManager.Application.Abstractions;

public interface IFileDeletionQueue
{
    Task EnqueueAsync(IReadOnlyCollection<string> storageKeys, CancellationToken cancellationToken);
}
