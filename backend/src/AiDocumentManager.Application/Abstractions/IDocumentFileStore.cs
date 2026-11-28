namespace AiDocumentManager.Application.Abstractions;

public interface IDocumentFileStore
{
    Task<string> SaveAsync(Guid documentId, Stream content, CancellationToken cancellationToken);

    Task<Stream> OpenReadAsync(string storageKey, CancellationToken cancellationToken);

    Task DeleteAsync(string storageKey, CancellationToken cancellationToken);
}
