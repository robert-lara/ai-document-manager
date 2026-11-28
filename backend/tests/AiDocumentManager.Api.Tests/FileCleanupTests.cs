using System.Net;
using AiDocumentManager.Api.Tests.Support;
using Azure.Storage.Blobs;

namespace AiDocumentManager.Api.Tests;

public sealed class FileCleanupTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public FileCleanupTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Deleting_a_folder_removes_every_stored_file_inside_it_and_keeps_the_rest()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var parentId = await CreateFolderAsync(admin, "parent", null);
        var childId = await CreateFolderAsync(admin, "child", parentId);
        var inParent = await UploadIntoAsync(admin, parentId, "one.txt");
        var inChild = await UploadIntoAsync(admin, childId, "two.txt");
        var kept = await TestPeople.UploadAsync(admin, "kept.txt", "stays");

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/folders/{parentId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/folders/contents?folderId={parentId}")).StatusCode);

        var stored = await WaitForStoredFilesAsync(names => !names.Contains(Key(inParent)) && !names.Contains(Key(inChild)));

        Assert.DoesNotContain(Key(inParent), stored);
        Assert.DoesNotContain(Key(inChild), stored);
        Assert.Contains(Key(kept), stored);
    }

    [Fact]
    public async Task Deleting_a_document_removes_its_stored_file()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var documentId = await TestPeople.UploadAsync(admin, "single.txt", "goes away");

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/documents/{documentId}")).StatusCode);

        var stored = await WaitForStoredFilesAsync(names => !names.Contains(Key(documentId)));

        Assert.DoesNotContain(Key(documentId), stored);
    }

    private static string Key(Guid documentId)
    {
        return documentId.ToString("N");
    }

    private static async Task<Guid> CreateFolderAsync(ApiSession session, string name, Guid? parentFolderId)
    {
        var response = await session.PostAsync("/api/folders", new { name = $"{name}-{Guid.NewGuid():N}", parentFolderId });

        return (await ApiSession.JsonOf(response)).GetProperty("id").GetGuid();
    }

    private static async Task<Guid> UploadIntoAsync(ApiSession session, Guid folderId, string name)
    {
        var response = await session.UploadIntoAsync(folderId, name, name);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        return (await ApiSession.JsonOf(response)).GetProperty("documentId").GetGuid();
    }

    private async Task<List<string>> WaitForStoredFilesAsync(Func<List<string>, bool> done)
    {
        var container = new BlobServiceClient(TestEnvironment.Blob).GetBlobContainerClient(_factory.DocumentsContainer);
        var deadline = DateTime.UtcNow.AddSeconds(15);
        var names = new List<string>();

        while (DateTime.UtcNow < deadline)
        {
            names = container.GetBlobs().Select(blob => blob.Name).ToList();

            if (done(names))
            {
                break;
            }

            await Task.Delay(200);
        }

        return names;
    }
}
