using Azure.Storage.Blobs;
using AiDocumentManager.Api.Tests.Support;
using AiDocumentManager.Infrastructure.Storage;

namespace AiDocumentManager.Api.Tests;

public sealed class AzureBlobDocumentFileStoreTests
{
    [Fact]
    public async Task Saves_reads_and_deletes_a_blob()
    {
        var connectionString = TestEnvironment.Blob;
        var container = new BlobContainerClient(connectionString, $"store-{Guid.NewGuid():N}");
        var store = new AzureBlobDocumentFileStore(container);
        var documentId = Guid.NewGuid();

        var key = await store.SaveAsync(documentId, new MemoryStream("hello"u8.ToArray()), CancellationToken.None);

        await using (var stream = await store.OpenReadAsync(key, CancellationToken.None))
        {
            using var reader = new StreamReader(stream);
            Assert.Equal("hello", await reader.ReadToEndAsync());
        }

        await store.DeleteAsync(key, CancellationToken.None);

        Assert.False(await container.GetBlobClient(key).ExistsAsync());
        await container.DeleteIfExistsAsync();
    }
}
