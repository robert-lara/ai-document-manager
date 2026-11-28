using System.Net;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class DocumentGrantTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public DocumentGrantTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task View_alone_lists_the_document_but_does_not_open_or_search_it()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var documentId = await TestPeople.UploadAsync(admin, "view-only.txt", "content with viewonlyword");
        await TestPeople.WaitUntilSearchableAsync(admin, "viewonlyword");

        await TestPeople.GrantAsync(admin, documentId, user.Id, view: true, read: false, delete: false);

        var shared = (await ApiSession.JsonOf(await user.Session.GetAsync("/api/documents/shared"))).GetProperty("items");

        Assert.Equal(1, shared.GetArrayLength());
        Assert.False(shared[0].GetProperty("canRead").GetBoolean());
        Assert.Equal(string.Empty, shared[0].GetProperty("summary").GetString());
        Assert.Equal(HttpStatusCode.NotFound, (await user.Session.GetAsync($"/api/documents/{documentId}/content")).StatusCode);
        Assert.Equal(0, await TestPeople.SearchCountAsync(user.Session, "viewonlyword"));
        Assert.Equal(HttpStatusCode.Forbidden, (await user.Session.DeleteAsync($"/api/documents/{documentId}")).StatusCode);
    }

    [Fact]
    public async Task Read_lets_the_user_open_and_search_the_document_but_not_delete_it()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var documentId = await TestPeople.UploadAsync(admin, "readable.txt", "content with readableword");
        await TestPeople.WaitUntilSearchableAsync(admin, "readableword");

        await TestPeople.GrantAsync(admin, documentId, user.Id, view: true, read: true, delete: false);

        Assert.Equal(HttpStatusCode.OK, (await user.Session.GetAsync($"/api/documents/{documentId}/content")).StatusCode);
        Assert.Equal(1, await TestPeople.SearchCountAsync(user.Session, "readableword"));
        Assert.Equal(HttpStatusCode.Forbidden, (await user.Session.DeleteAsync($"/api/documents/{documentId}")).StatusCode);
    }

    [Fact]
    public async Task Read_works_without_View_because_each_permission_is_independent()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var documentId = await TestPeople.UploadAsync(admin, "read-no-view.txt", "content with silentreadword");

        await TestPeople.GrantAsync(admin, documentId, user.Id, view: false, read: true, delete: false);

        Assert.Equal(0, (await ApiSession.JsonOf(await user.Session.GetAsync("/api/documents/shared"))).GetProperty("totalCount").GetInt32());
        Assert.Equal(HttpStatusCode.OK, (await user.Session.GetAsync($"/api/documents/{documentId}/content")).StatusCode);
    }

    [Fact]
    public async Task Delete_alone_lets_the_user_delete_and_revoking_removes_access()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var documentId = await TestPeople.UploadAsync(admin, "deletable.txt", "to be removed");

        await TestPeople.GrantAsync(admin, documentId, user.Id, view: false, read: false, delete: true);
        Assert.Equal(HttpStatusCode.NoContent, (await user.Session.DeleteAsync($"/api/documents/{documentId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/documents/{documentId}/content")).StatusCode);
    }

    [Fact]
    public async Task Revoking_every_permission_hides_the_document_again()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var documentId = await TestPeople.UploadAsync(admin, "revocable.txt", "content with revokeword");
        await TestPeople.WaitUntilSearchableAsync(admin, "revokeword");

        await TestPeople.GrantAsync(admin, documentId, user.Id, view: true, read: true, delete: false);
        await TestPeople.GrantAsync(admin, documentId, user.Id, view: false, read: false, delete: false);

        Assert.Equal(HttpStatusCode.NotFound, (await user.Session.GetAsync($"/api/documents/{documentId}/content")).StatusCode);
        Assert.Equal(0, await TestPeople.SearchCountAsync(user.Session, "revokeword"));
        Assert.Equal(0, (await ApiSession.JsonOf(await admin.GetAsync($"/api/documents/{documentId}/grants"))).GetArrayLength());
    }

    [Fact]
    public async Task Only_system_admins_can_manage_permissions()
    {
        var systemAdmin = await TestPeople.SignInAdministratorAsync(_factory);
        var admin = await TestPeople.CreateUserAsync(_factory, systemAdmin, "Admin");
        var user = await TestPeople.CreateUserAsync(_factory, systemAdmin, "User");
        var documentId = await TestPeople.UploadAsync(systemAdmin, "managed.txt", "managed content");

        Assert.Equal(HttpStatusCode.Forbidden, (await TestPeople.GrantAsync(admin.Session, documentId, user.Id, true, true, true)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await user.Session.GetAsync($"/api/documents/{documentId}/grants")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await TestPeople.GrantAsync(systemAdmin, documentId, user.Id, true, true, false)).StatusCode);
    }

    [Fact]
    public async Task Admins_can_read_and_search_everything_but_cannot_delete_without_a_grant()
    {
        var systemAdmin = await TestPeople.SignInAdministratorAsync(_factory);
        var admin = await TestPeople.CreateUserAsync(_factory, systemAdmin, "Admin");
        var owner = await TestPeople.CreateUserAsync(_factory, systemAdmin, "User");
        var documentId = await TestPeople.UploadAsync(owner.Session, "owned.txt", "content with adminvisibleword");
        await TestPeople.WaitUntilSearchableAsync(owner.Session, "adminvisibleword");

        Assert.Equal(1, await TestPeople.SearchCountAsync(admin.Session, "adminvisibleword"));
        Assert.Equal(HttpStatusCode.OK, (await admin.Session.GetAsync($"/api/documents/{documentId}/content")).StatusCode);

        var everything = (await ApiSession.JsonOf(await admin.Session.GetAsync("/api/documents/all?pageSize=200"))).GetProperty("items");

        Assert.Contains(everything.EnumerateArray(), item => item.GetProperty("id").GetGuid() == documentId);
        Assert.Equal(HttpStatusCode.Forbidden, (await admin.Session.DeleteAsync($"/api/documents/{documentId}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await admin.Session.GetAsync($"/api/documents/{documentId}/grants")).StatusCode);
    }

    [Fact]
    public async Task Normal_users_cannot_list_every_document()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");

        Assert.Equal(HttpStatusCode.Forbidden, (await user.Session.GetAsync("/api/documents/all")).StatusCode);
    }

    [Fact]
    public async Task Role_changes_sign_the_user_out_and_apply_after_signing_in_again()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");

        Assert.Equal(HttpStatusCode.Forbidden, (await user.Session.GetAsync("/api/users")).StatusCode);

        await admin.PutAsync($"/api/users/{user.Id}/role", new { role = "Admin" });

        Assert.Equal(HttpStatusCode.Unauthorized, (await user.Session.GetAsync("/api/users")).StatusCode);

        var again = new ApiSession(_factory);
        await again.PostAsync("/api/auth/login", new { email = user.Email, password = AiDocumentManagerFactory.UserPassword });

        Assert.Equal(HttpStatusCode.OK, (await again.GetAsync("/api/users")).StatusCode);
    }
}
