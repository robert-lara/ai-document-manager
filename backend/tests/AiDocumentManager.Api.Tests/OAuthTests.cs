using System.Net;
using System.Text.Json;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class OAuthTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public OAuthTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task The_server_tells_Claude_it_accepts_its_published_identity()
    {
        var metadata = await ApiSession.JsonOf(await new ApiSession(_factory).GetAsync("/.well-known/oauth-authorization-server"));

        Assert.True(metadata.GetProperty("client_id_metadata_document_supported").GetBoolean());
        Assert.Contains("none", Strings(metadata, "token_endpoint_auth_methods_supported"));
        Assert.Contains("S256", Strings(metadata, "code_challenge_methods_supported"));
        Assert.Equal(["documents.read", "documents.write", "offline_access"], Strings(metadata, "scopes_supported").Order());
    }

    [Fact]
    public async Task Claude_is_sent_to_the_approval_page_and_gets_tokens_after_the_person_allows_it()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var request = OAuthFlow.AuthorizationRequest(OAuthFlow.Claude, OAuthFlow.ClaudeRedirect, OAuthFlow.NewVerifier());

        var shown = await OAuthFlow.ShowAsync(new ApiSession(_factory), request);

        Assert.Equal(HttpStatusCode.Redirect, shown.StatusCode);
        Assert.StartsWith("/connect/approve?", shown.Headers.Location!.ToString());

        var tokens = await OAuthFlow.ConnectAsync(user.Session, new ApiSession(_factory), OAuthFlow.Claude, OAuthFlow.ClaudeRedirect);

        Assert.Equal("documents.read documents.write offline_access", tokens.GetProperty("scope").GetString());
        Assert.True(tokens.GetProperty("expires_in").GetInt32() <= 15 * 60);

        var refreshed = await OAuthFlow.RefreshAsync(new ApiSession(_factory), OAuthFlow.Claude, tokens.GetProperty("refresh_token").GetString()!);
        var renewed = await ApiSession.JsonOf(refreshed);

        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
        Assert.NotEqual(tokens.GetProperty("refresh_token").GetString(), renewed.GetProperty("refresh_token").GetString());
    }

    [Theory]
    [InlineData("http://127.0.0.1:53123/callback")]
    [InlineData("http://localhost:6111/callback")]
    public async Task Claude_Code_can_sign_in_on_any_local_port(string redirectUri)
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");

        var tokens = await OAuthFlow.ConnectAsync(user.Session, new ApiSession(_factory), OAuthFlow.ClaudeCode, redirectUri);

        Assert.False(string.IsNullOrEmpty(tokens.GetProperty("access_token").GetString()));
    }

    [Theory]
    [InlineData("https://evil.example/client", OAuthFlow.ClaudeRedirect)]
    [InlineData(OAuthFlow.Claude, "https://evil.example/callback")]
    [InlineData(OAuthFlow.ClaudeCode, "http://evil.example/callback")]
    public async Task Unknown_apps_and_unknown_return_addresses_are_refused(string clientId, string redirectUri)
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var request = OAuthFlow.AuthorizationRequest(clientId, redirectUri, OAuthFlow.NewVerifier());

        Assert.Equal(HttpStatusCode.BadRequest, (await OAuthFlow.ShowAsync(admin, request)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await OAuthFlow.ApproveAsync(admin, request, "change")).StatusCode);
    }

    [Fact]
    public async Task A_person_can_allow_read_only_access_or_refuse()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");

        var readOnly = await OAuthFlow.ConnectAsync(user.Session, new ApiSession(_factory), OAuthFlow.Claude, OAuthFlow.ClaudeRedirect, "read");

        Assert.Equal("documents.read offline_access", readOnly.GetProperty("scope").GetString());

        var request = OAuthFlow.AuthorizationRequest(OAuthFlow.Claude, OAuthFlow.ClaudeRedirect, OAuthFlow.NewVerifier());
        var refused = OAuthFlow.RedirectParameters(await OAuthFlow.ApproveAsync(user.Session, request, "deny"), OAuthFlow.ClaudeRedirect);

        Assert.Equal("access_denied", refused["error"]);
        Assert.False(refused.ContainsKey("code"));
    }

    [Fact]
    public async Task Claude_never_gets_an_identity_token()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");

        var tokens = await OAuthFlow.ConnectAsync(
            user.Session, new ApiSession(_factory), OAuthFlow.Claude, OAuthFlow.ClaudeRedirect, scope: "openid documents.read");

        Assert.Equal("documents.read", tokens.GetProperty("scope").GetString());
        Assert.False(tokens.TryGetProperty("id_token", out _));
    }

    [Fact]
    public async Task Approving_needs_a_signed_in_person()
    {
        var request = OAuthFlow.AuthorizationRequest(OAuthFlow.Claude, OAuthFlow.ClaudeRedirect, OAuthFlow.NewVerifier());

        var refused = OAuthFlow.RedirectParameters(await OAuthFlow.ApproveAsync(new ApiSession(_factory), request, "change"), OAuthFlow.ClaudeRedirect);

        Assert.Equal("login_required", refused["error"]);
        Assert.False(refused.ContainsKey("code"));
    }

    [Fact]
    public async Task Deactivating_a_person_or_changing_their_role_stops_Claude_from_renewing_access()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var deactivated = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var promoted = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var first = await OAuthFlow.ConnectAsync(deactivated.Session, new ApiSession(_factory), OAuthFlow.Claude, OAuthFlow.ClaudeRedirect);
        var second = await OAuthFlow.ConnectAsync(promoted.Session, new ApiSession(_factory), OAuthFlow.Claude, OAuthFlow.ClaudeRedirect);

        Assert.Equal(HttpStatusCode.NoContent, (await admin.PutAsync($"/api/users/{deactivated.Id}/active", new { isActive = false })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PutAsync($"/api/users/{promoted.Id}/role", new { role = "Admin" })).StatusCode);

        await AssertRefreshRefusedAsync(first);
        await AssertRefreshRefusedAsync(second);
    }

    [Fact]
    public async Task Tokens_keep_working_after_the_app_restarts()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var tokens = await OAuthFlow.ConnectAsync(user.Session, new ApiSession(_factory), OAuthFlow.Claude, OAuthFlow.ClaudeRedirect);

        using var restarted = _factory.WithWebHostBuilder(_ => { });

        var refreshed = await OAuthFlow.RefreshAsync(new ApiSession(restarted), OAuthFlow.Claude, tokens.GetProperty("refresh_token").GetString()!);

        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
    }

    private async Task AssertRefreshRefusedAsync(JsonElement tokens)
    {
        var response = await OAuthFlow.RefreshAsync(new ApiSession(_factory), OAuthFlow.Claude, tokens.GetProperty("refresh_token").GetString()!);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_grant", (await ApiSession.JsonOf(response)).GetProperty("error").GetString());
    }

    private static IEnumerable<string> Strings(JsonElement json, string property)
    {
        return json.GetProperty(property).EnumerateArray().Select(item => item.GetString()!);
    }
}
