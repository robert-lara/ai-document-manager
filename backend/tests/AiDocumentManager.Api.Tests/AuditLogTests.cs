using System.Net;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class AuditLogTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public AuditLogTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Uploads_downloads_and_deletes_are_recorded_with_who_did_them()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var documentId = await TestPeople.UploadAsync(user.Session, "audited.txt", "audited content");

        await user.Session.GetAsync($"/api/documents/{documentId}/content");
        await user.Session.DeleteAsync($"/api/documents/{documentId}");

        var entries = (await ApiSession.JsonOf(await admin.GetAsync("/api/audit?take=50")))
            .EnumerateArray()
            .Where(entry => entry.GetProperty("documentId").GetGuid() == documentId)
            .ToList();

        Assert.Equal(["Deleted", "Downloaded", "Uploaded"], entries.Select(entry => entry.GetProperty("action").GetString()));
        Assert.All(entries, entry => Assert.Equal(user.Email, entry.GetProperty("userEmail").GetString()));
        Assert.All(entries, entry => Assert.Equal("audited.txt", entry.GetProperty("documentName").GetString()));
    }

    [Fact]
    public async Task Deleting_a_folder_records_every_document_inside_it()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var folder = await ApiSession.JsonOf(await admin.PostAsync("/api/folders", new { name = $"audit-{Guid.NewGuid():N}" }));
        var folderId = folder.GetProperty("id").GetGuid();
        var upload = await admin.UploadIntoAsync(folderId, "inside.txt", "inside a folder");
        var documentId = (await ApiSession.JsonOf(upload)).GetProperty("documentId").GetGuid();

        await admin.DeleteAsync($"/api/folders/{folderId}");

        var actions = (await ApiSession.JsonOf(await admin.GetAsync("/api/audit?take=50")))
            .EnumerateArray()
            .Where(entry => entry.GetProperty("documentId").GetGuid() == documentId)
            .Select(entry => entry.GetProperty("action").GetString());

        Assert.Contains("Deleted", actions);
    }

    [Fact]
    public async Task Only_admins_can_read_the_audit_log_and_paging_moves_backwards_in_time()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        await TestPeople.UploadAsync(admin, "page-one.txt", "one");
        await TestPeople.UploadAsync(admin, "page-two.txt", "two");

        var firstPage = (await ApiSession.JsonOf(await admin.GetAsync("/api/audit?take=1"))).EnumerateArray().ToList();
        var before = Uri.EscapeDataString(firstPage[0].GetProperty("occurredAtUtc").GetString()!);
        var secondPage = (await ApiSession.JsonOf(await admin.GetAsync($"/api/audit?take=1&before={before}"))).EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.Forbidden, (await user.Session.GetAsync("/api/audit")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.GetAsync("/api/audit?take=500")).StatusCode);
        Assert.Equal("page-two.txt", firstPage[0].GetProperty("documentName").GetString());
        Assert.Equal("page-one.txt", secondPage[0].GetProperty("documentName").GetString());
    }
}
