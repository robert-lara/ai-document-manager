using System.Net;
using System.Text.Json;
using AiDocumentManager.Api.Tests.Support;
using ModelContextProtocol;
using ModelContextProtocol.Client;

namespace AiDocumentManager.Api.Tests;

public sealed class McpWriteToolTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public McpWriteToolTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task A_read_only_connection_cannot_see_or_use_the_write_tools()
    {
        var user = await ConnectedUserAsync("read");
        var documentId = await TestPeople.UploadAsync(user.Session, "keep-me.txt", "stays put");
        await using var client = await McpConnection.OpenAsync(_factory, user.AccessToken);

        var tools = await client.ListToolsAsync();
        var refused = await RefusalAsync(client, "delete_document", new() { ["documentId"] = documentId });

        Assert.Equal(["list_folder", "read_document", "search_documents"], tools.Select(tool => tool.Name).Order());
        Assert.Contains("requires authorization", refused);
        Assert.Equal(HttpStatusCode.OK, (await user.Session.GetAsync($"/api/documents/{documentId}/content")).StatusCode);
    }

    [Fact]
    public async Task A_read_and_change_connection_gets_the_write_tools_and_only_delete_is_marked_destructive()
    {
        var user = await ConnectedUserAsync("change");
        await using var client = await McpConnection.OpenAsync(_factory, user.AccessToken);

        var tools = (await client.ListToolsAsync()).ToDictionary(tool => tool.Name, tool => tool.ProtocolTool.Annotations);

        Assert.Equal(
            ["delete_document", "list_folder", "move_document", "read_document", "search_documents", "upload_document"],
            tools.Keys.Order());
        Assert.True(tools["delete_document"]?.DestructiveHint);
        Assert.False(tools["move_document"]?.DestructiveHint);
        Assert.False(tools["upload_document"]?.DestructiveHint);
    }

    [Fact]
    public async Task Claude_can_save_a_text_document_and_it_is_audited_as_uploaded_by_Claude()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await ConnectedUserAsync("change");
        await using var client = await McpConnection.OpenAsync(_factory, user.AccessToken);

        var saved = await McpConnection.CallAsync(client, "upload_document", new() { ["fileName"] = "claude-notes.md", ["text"] = "# Plan\nThe pelicanstone launch is in May." });
        var documentId = JsonDocument.Parse(McpConnection.TextOf(saved)).RootElement.GetProperty("documentId").GetGuid();

        await TestPeople.WaitUntilSearchableAsync(user.Session, "pelicanstone");

        Assert.Equal(1, await TestPeople.SearchCountAsync(user.Session, "pelicanstone"));
        Assert.Contains("UploadedByClaude", await ActionsForAsync(admin, documentId));
    }

    [Theory]
    [InlineData("report.pdf", "not really a pdf")]
    [InlineData("script.exe", "nope")]
    public async Task Claude_can_only_save_text_files(string fileName, string text)
    {
        var user = await ConnectedUserAsync("change");
        await using var client = await McpConnection.OpenAsync(_factory, user.AccessToken);

        Assert.Contains("Only .md, .txt, .json and .csv", await RefusalAsync(client, "upload_document", new() { ["fileName"] = fileName, ["text"] = text }));
    }

    [Fact]
    public async Task Claude_cannot_save_more_than_one_megabyte()
    {
        var user = await ConnectedUserAsync("change");
        await using var client = await McpConnection.OpenAsync(_factory, user.AccessToken);

        var tooLarge = new string('a', 1024 * 1024 + 1);

        Assert.Contains("1 MB limit", await RefusalAsync(client, "upload_document", new() { ["fileName"] = "big.txt", ["text"] = tooLarge }));
    }

    [Fact]
    public async Task Claude_can_move_and_delete_only_the_persons_own_documents()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await ConnectedUserAsync("change");
        var stranger = await ConnectedUserAsync("change");
        var mine = await TestPeople.UploadAsync(user.Session, "mine.txt", "my document");
        var theirs = await TestPeople.UploadAsync(stranger.Session, "theirs.txt", "their document");
        var folder = await ApiSession.JsonOf(await user.Session.PostAsync("/api/folders", new { name = "Archive", parentFolderId = (Guid?)null }));
        var folderId = folder.GetProperty("id").GetGuid();
        await using var client = await McpConnection.OpenAsync(_factory, user.AccessToken);

        await McpConnection.CallAsync(client, "move_document", new() { ["documentId"] = mine, ["folderId"] = folderId });

        var archive = McpConnection.TextOf(await McpConnection.CallAsync(client, "list_folder", new() { ["folderId"] = folderId }));

        Assert.Contains("mine.txt", archive);
        var moveRefusal = await RefusalAsync(client, "move_document", new() { ["documentId"] = theirs, ["folderId"] = folderId });
        var deleteRefusal = await RefusalAsync(client, "delete_document", new() { ["documentId"] = theirs });

        Assert.Contains("does not exist", moveRefusal);
        Assert.Contains("does not exist", deleteRefusal);
        Assert.Equal(HttpStatusCode.OK, (await stranger.Session.GetAsync($"/api/documents/{theirs}/content")).StatusCode);

        await McpConnection.CallAsync(client, "delete_document", new() { ["documentId"] = mine });

        Assert.Equal(HttpStatusCode.NotFound, (await user.Session.GetAsync($"/api/documents/{mine}/content")).StatusCode);
        Assert.Contains("DeletedByClaude", await ActionsForAsync(admin, mine));
    }

    private static async Task<string?> RefusalAsync(McpClient client, string tool, Dictionary<string, object?> arguments)
    {
        try
        {
            var result = await client.CallToolAsync(tool, arguments);

            return result.IsError == true ? McpConnection.TextOf(result) : null;
        }
        catch (McpException exception)
        {
            return exception.Message;
        }
    }

    private static async Task<List<string?>> ActionsForAsync(ApiSession admin, Guid documentId)
    {
        return (await ApiSession.JsonOf(await admin.GetAsync("/api/audit?take=100")))
            .EnumerateArray()
            .Where(entry => entry.GetProperty("documentId").GetGuid() == documentId)
            .Select(entry => entry.GetProperty("action").GetString())
            .ToList();
    }

    private async Task<ConnectedUser> ConnectedUserAsync(string decision)
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var tokens = await OAuthFlow.ConnectAsync(user.Session, new ApiSession(_factory), OAuthFlow.Claude, OAuthFlow.ClaudeRedirect, decision);

        return new ConnectedUser(user.Session, user.Id, tokens.GetProperty("access_token").GetString()!);
    }
}
