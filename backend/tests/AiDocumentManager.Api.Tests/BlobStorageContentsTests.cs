using Azure.Storage.Blobs;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class BlobStorageContentsTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public BlobStorageContentsTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Blob_storage_holds_only_the_uploaded_documents_and_the_sign_in_keys_live_in_the_keys_folder()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var documentId = await TestPeople.UploadAsync(admin, "only-document.txt", "one uploaded document");
        var blobs = new BlobServiceClient(TestEnvironment.Blob);

        var containers = blobs.GetBlobContainers().Where(container => container.Name.Contains(_factory.Suffix)).ToList();
        var stored = blobs.GetBlobContainerClient(_factory.DocumentsContainer).GetBlobs().Select(blob => blob.Name).ToList();

        var keyFiles = Directory.GetFiles(_factory.KeysDirectory, "key-*.xml");

        Assert.Equal([_factory.DocumentsContainer], containers.Select(container => container.Name));
        Assert.Equal([documentId.ToString("N")], stored);
        Assert.NotEmpty(keyFiles);
    }
}
