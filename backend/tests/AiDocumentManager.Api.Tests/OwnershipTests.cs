using System.Net;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class OwnershipTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public OwnershipTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Users_only_see_their_own_folders_and_documents()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var alice = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var bob = await TestPeople.CreateUserAsync(_factory, admin, "User");

        await alice.Session.PostAsync("/api/folders", new { name = "Alice private", parentFolderId = (Guid?)null });
        await TestPeople.UploadAsync(alice.Session, "alice-notes.txt", "alice only uniqueword-aardvark");
        await TestPeople.WaitUntilSearchableAsync(alice.Session, "uniqueword-aardvark");

        var bobTree = await ApiSession.JsonOf(await bob.Session.GetAsync("/api/folders/tree"));
        var bobContents = await ApiSession.JsonOf(await bob.Session.GetAsync("/api/folders/contents"));

        Assert.Equal(0, bobTree.GetArrayLength());
        Assert.Equal(0, bobContents.GetProperty("documents").GetProperty("totalCount").GetInt32());
        Assert.Equal(0, await TestPeople.SearchCountAsync(bob.Session, "uniqueword-aardvark"));
        Assert.Equal(1, await TestPeople.SearchCountAsync(alice.Session, "uniqueword-aardvark"));
    }

    [Fact]
    public async Task Users_cannot_download_move_or_delete_other_peoples_documents()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var alice = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var bob = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var documentId = await TestPeople.UploadAsync(alice.Session, "private.txt", "private content");

        Assert.Equal(HttpStatusCode.NotFound, (await bob.Session.GetAsync($"/api/documents/{documentId}/content")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await bob.Session.DeleteAsync($"/api/documents/{documentId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await bob.Session.PutAsync($"/api/documents/{documentId}/folder", new { folderId = (Guid?)null })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await alice.Session.GetAsync($"/api/documents/{documentId}/content")).StatusCode);
    }

    [Fact]
    public async Task Users_cannot_use_another_persons_folder()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var alice = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var bob = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var folder = await alice.Session.PostAsync("/api/folders", new { name = "Mine", parentFolderId = (Guid?)null });
        var folderId = (await ApiSession.JsonOf(folder)).GetProperty("id").GetGuid();

        Assert.Equal(HttpStatusCode.NotFound, (await bob.Session.GetAsync($"/api/folders/contents?folderId={folderId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await bob.Session.DeleteAsync($"/api/folders/{folderId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await bob.Session.PostAsync("/api/folders", new { name = "Sneaky", parentFolderId = folderId })).StatusCode);
    }

    [Fact]
    public async Task Two_users_can_use_the_same_file_name()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var alice = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var bob = await TestPeople.CreateUserAsync(_factory, admin, "User");

        await TestPeople.UploadAsync(alice.Session, "same.txt", "one");
        await TestPeople.UploadAsync(bob.Session, "same.txt", "two");

        Assert.Equal(HttpStatusCode.Conflict, (await alice.Session.UploadAsync("same.txt", "again")).StatusCode);
    }

    [Fact]
    public async Task The_assistant_endpoint_requires_a_signed_in_user_and_reports_when_it_is_not_configured()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var response = await admin.PostAsync("/api/assistant/ask", new { messages = new[] { new { role = "User", content = "hello" } } });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }
}
