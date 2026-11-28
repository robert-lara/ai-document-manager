using System.Net;
using System.Text.Json;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class DocumentProcessingTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public DocumentProcessingTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task An_upload_is_processed_in_the_background_and_becomes_searchable()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");

        await TestPeople.UploadAsync(user.Session, "background.txt", "processed by the worker zebracorn");

        Assert.Equal("Ready", await WaitForStateAsync(user.Session, "background.txt"));

        await TestPeople.WaitUntilSearchableAsync(user.Session, "zebracorn");

        Assert.Equal(1, await TestPeople.SearchCountAsync(user.Session, "zebracorn"));
    }

    [Fact]
    public async Task A_file_that_cannot_be_read_is_kept_and_marked_unreadable()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var documentId = await TestPeople.UploadAsync(user.Session, "broken.docx", "this is not a real Word file");

        Assert.Equal("Unreadable", await WaitForStateAsync(user.Session, "broken.docx"));
        Assert.Equal(HttpStatusCode.OK, (await user.Session.GetAsync($"/api/documents/{documentId}/content")).StatusCode);
    }

    [Fact]
    public async Task Without_an_assistant_an_auto_filed_upload_stays_in_the_folder_it_was_dropped_in()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var created = await user.Session.PostAsync("/api/folders", new { name = "Inbox", parentFolderId = (Guid?)null });
        var folderId = (await ApiSession.JsonOf(created)).GetProperty("id").GetGuid();

        var response = await user.Session.UploadIntoAsync(folderId, "auto.txt", "file me", "SuggestedByAssistant");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Ready", await WaitForStateAsync(user.Session, "auto.txt", folderId));
    }

    private static async Task<string> WaitForStateAsync(ApiSession session, string name, Guid? folderId = null)
    {
        var deadline = DateTime.UtcNow.AddSeconds(30);
        var path = folderId is null ? "/api/folders/contents" : $"/api/folders/contents?folderId={folderId}";
        var state = "Missing";

        while (DateTime.UtcNow < deadline)
        {
            var contents = await ApiSession.JsonOf(await session.GetAsync(path));
            var document = contents.GetProperty("documents").GetProperty("items").EnumerateArray()
                .Cast<JsonElement?>()
                .FirstOrDefault(item => item!.Value.GetProperty("name").GetString() == name);

            state = document?.GetProperty("processingState").GetString() ?? "Missing";

            if (state is not "Processing")
            {
                return state;
            }

            await Task.Delay(200);
        }

        return state;
    }
}
