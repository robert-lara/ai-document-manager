using Azure.Storage.Blobs;
using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Infrastructure.Storage;

internal sealed class AzureBlobDocumentFileStore : IDocumentFileStore
{
    private const string StorageKeyFormat = "N";

    private readonly BlobContainerClient _container;

    public AzureBlobDocumentFileStore(BlobContainerClient container)
    {
        _container = container;
    }

    public async Task<string> SaveAsync(Guid documentId, Stream content, CancellationToken cancellationToken)
    {
        var storageKey = documentId.ToString(StorageKeyFormat);

        await _container.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
        await _container.GetBlobClient(storageKey).UploadAsync(content, overwrite: false, cancellationToken);

        return storageKey;
    }

    public async Task<Stream> OpenReadAsync(string storageKey, CancellationToken cancellationToken)
    {
        return await _container.GetBlobClient(storageKey).OpenReadAsync(cancellationToken: cancellationToken);
    }

    public async Task DeleteAsync(string storageKey, CancellationToken cancellationToken)
    {
        await _container.GetBlobClient(storageKey).DeleteIfExistsAsync(cancellationToken: cancellationToken);
    }
}
