using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class McpTests : IClassFixture<AiDocumentManagerFactory>
{
    private const string InitializeRequest =
        """{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2025-06-18","capabilities":{},"clientInfo":{"name":"test","version":"1"}}}""";

    private readonly AiDocumentManagerFactory _factory;

    public McpTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Without_a_token_Claude_is_told_where_to_sign_in()
    {
        var anonymous = new ApiSession(_factory);

        var refused = await PostToMcpAsync(null);
        var challenge = refused.Headers.WwwAuthenticate.ToString();
        var resource = await ApiSession.JsonOf(await anonymous.GetAsync("/.well-known/oauth-protected-resource/mcp"));
        var server = await ApiSession.JsonOf(await anonymous.GetAsync("/.well-known/oauth-authorization-server"));

        Assert.Equal(HttpStatusCode.Unauthorized, refused.StatusCode);
        Assert.Contains("resource_metadata=\"http://localhost/.well-known/oauth-protected-resource/mcp\"", challenge);
        Assert.Equal("http://localhost/mcp", resource.GetProperty("resource").GetString());
        Assert.Equal(server.GetProperty("issuer").GetString(), resource.GetProperty("authorization_servers")[0].GetString());
        Assert.Equal(["documents.read", "documents.write"], resource.GetProperty("scopes_supported").EnumerateArray().Select(scope => scope.GetString()));
    }

    [Fact]
    public async Task A_signed_in_browser_session_cannot_use_the_endpoint()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);

        var response = await admin.PostAsync("/mcp", JsonDocument.Parse(InitializeRequest).RootElement);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Claude_gets_three_read_only_tools()
    {
        var user = await ConnectedUserAsync("read");
        await using var client = await McpConnection.OpenAsync(_factory, user.AccessToken);

        var tools = await client.ListToolsAsync();

        Assert.Equal(["list_folder", "read_document", "search_documents"], tools.Select(tool => tool.Name).Order());
        Assert.All(tools, tool => Assert.True(tool.ProtocolTool.Annotations?.ReadOnlyHint));
    }

    [Fact]
    public async Task Claude_only_sees_the_documents_of_the_person_who_connected_it()
    {
        var owner = await ConnectedUserAsync("change");
        var stranger = await ConnectedUserAsync("change");
        var documentId = await TestPeople.UploadAsync(owner.Session, "mcp-private.txt", "the quillfeather budget is private");
        await TestPeople.WaitUntilSearchableAsync(owner.Session, "quillfeather");

        await using var asOwner = await McpConnection.OpenAsync(_factory, owner.AccessToken);
        await using var asStranger = await McpConnection.OpenAsync(_factory, stranger.AccessToken);

        var ownerSearch = McpConnection.TextOf(await McpConnection.CallAsync(asOwner, "search_documents", new() { ["keywords"] = "quillfeather" }));
        var strangerSearch = McpConnection.TextOf(await McpConnection.CallAsync(asStranger, "search_documents", new() { ["keywords"] = "quillfeather" }));
        var ownerFolder = McpConnection.TextOf(await McpConnection.CallAsync(asOwner, "list_folder", new()));
        var strangerFolder = McpConnection.TextOf(await McpConnection.CallAsync(asStranger, "list_folder", new()));
        var strangerRead = await McpConnection.CallAsync(asStranger, "read_document", new() { ["documentId"] = documentId });

        Assert.Contains(documentId.ToString(), ownerSearch);
        Assert.Contains("**quillfeather**", ownerSearch);
        Assert.DoesNotContain(documentId.ToString(), strangerSearch);
        Assert.Contains("mcp-private.txt", ownerFolder);
        Assert.DoesNotContain("mcp-private.txt", strangerFolder);
        Assert.True(strangerRead.IsError);
        Assert.DoesNotContain("quillfeather", McpConnection.TextOf(strangerRead));
    }

    [Fact]
    public async Task Reading_a_document_returns_its_text_and_is_audited_as_read_by_Claude()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await ConnectedUserAsync("read");
        var documentId = await TestPeople.UploadAsync(user.Session, "mcp-notes.txt", "meeting notes for the otterbridge project");
        await TestPeople.WaitUntilSearchableAsync(user.Session, "otterbridge");
        await using var client = await McpConnection.OpenAsync(_factory, user.AccessToken);

        var text = McpConnection.TextOf(await McpConnection.CallAsync(client, "read_document", new() { ["documentId"] = documentId }));
        var actions = (await ApiSession.JsonOf(await admin.GetAsync("/api/audit?take=50")))
            .EnumerateArray()
            .Where(entry => entry.GetProperty("documentId").GetGuid() == documentId)
            .Select(entry => entry.GetProperty("action").GetString());

        Assert.Equal("meeting notes for the otterbridge project", text);
        Assert.Contains("ReadByClaude", actions);
    }

    [Fact]
    public async Task Disconnecting_or_deactivating_stops_Claude_at_once()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var disconnected = await ConnectedUserAsync("read");
        var deactivated = await ConnectedUserAsync("read");

        Assert.Equal(HttpStatusCode.OK, (await PostToMcpAsync(disconnected.AccessToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await PostToMcpAsync(deactivated.AccessToken)).StatusCode);

        var connection = (await ApiSession.JsonOf(await disconnected.Session.GetAsync("/api/account/connected-apps")))[0].GetProperty("id").GetString();

        Assert.Equal(HttpStatusCode.NoContent, (await disconnected.Session.DeleteAsync($"/api/account/connected-apps/{connection}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PutAsync($"/api/users/{deactivated.Id}/active", new { isActive = false })).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await PostToMcpAsync(disconnected.AccessToken)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await PostToMcpAsync(deactivated.AccessToken)).StatusCode);
    }

    private async Task<HttpResponseMessage> PostToMcpAsync(string? accessToken)
    {
        using var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/mcp")
        {
            Content = new StringContent(InitializeRequest, Encoding.UTF8, "application/json")
        };

        request.Headers.Accept.ParseAdd("application/json");
        request.Headers.Accept.ParseAdd("text/event-stream");

        if (accessToken is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        return await client.SendAsync(request);
    }

    private async Task<ConnectedUser> ConnectedUserAsync(string decision)
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var tokens = await OAuthFlow.ConnectAsync(user.Session, new ApiSession(_factory), OAuthFlow.Claude, OAuthFlow.ClaudeRedirect, decision);

        return new ConnectedUser(user.Session, user.Id, tokens.GetProperty("access_token").GetString()!);
    }
}
