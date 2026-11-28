using DocuVault.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace DocuVault.Infrastructure.Storage;

internal sealed class LocalDocumentFileStore : IDocumentFileStore
{
    private const string StorageKeyFormat = "N";

    private readonly string _rootDirectory;

    public LocalDocumentFileStore(IOptions<DocumentStorageOptions> options)
    {
        _rootDirectory = options.Value.RootDirectory;
    }

    public async Task<string> SaveAsync(Guid documentId, Stream content, CancellationToken cancellationToken)
    {
        var storageKey = documentId.ToString(StorageKeyFormat);

        Directory.CreateDirectory(_rootDirectory);
        await using var file = new FileStream(PathOf(storageKey), FileMode.CreateNew, FileAccess.Write);
        await content.CopyToAsync(file, cancellationToken);

        return storageKey;
    }

    public Task<Stream> OpenReadAsync(string storageKey, CancellationToken cancellationToken)
    {
        Stream file = new FileStream(PathOf(storageKey), FileMode.Open, FileAccess.Read, FileShare.Read);

        return Task.FromResult(file);
    }

    public Task DeleteAsync(string storageKey, CancellationToken cancellationToken)
    {
        File.Delete(PathOf(storageKey));

        return Task.CompletedTask;
    }

    private string PathOf(string storageKey)
    {
        return Path.Combine(_rootDirectory, Path.GetFileName(storageKey));
    }
}
