using System.Net;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class ConnectedAppTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public ConnectedAppTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task The_approval_page_can_name_only_registered_apps()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);

        var claude = await admin.GetAsync($"/api/account/connected-apps/app-name?clientId={Uri.EscapeDataString(OAuthFlow.Claude)}");
        var claudeCode = await admin.GetAsync($"/api/account/connected-apps/app-name?clientId={Uri.EscapeDataString(OAuthFlow.ClaudeCode)}");
        var unknown = await admin.GetAsync("/api/account/connected-apps/app-name?clientId=https%3A%2F%2Fevil.example%2Fclient");

        Assert.Equal("Claude", (await ApiSession.JsonOf(claude)).GetProperty("name").GetString());
        Assert.Equal("Claude Code", (await ApiSession.JsonOf(claudeCode)).GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task A_person_sees_their_connected_apps_and_can_disconnect_them()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var other = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var tokens = await OAuthFlow.ConnectAsync(user.Session, new ApiSession(_factory), OAuthFlow.Claude, OAuthFlow.ClaudeRedirect, "read");

        var apps = await ApiSession.JsonOf(await user.Session.GetAsync("/api/account/connected-apps"));
        var app = apps.EnumerateArray().Single();
        var id = app.GetProperty("id").GetString();

        Assert.Equal("Claude", app.GetProperty("appName").GetString());
        Assert.Equal(["documents.read", "offline_access"], app.GetProperty("scopes").EnumerateArray().Select(scope => scope.GetString()));
        Assert.Equal(0, (await ApiSession.JsonOf(await other.Session.GetAsync("/api/account/connected-apps"))).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, (await other.Session.DeleteAsync($"/api/account/connected-apps/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await user.Session.DeleteAsync("/api/account/connected-apps/not-an-id")).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await user.Session.DeleteAsync($"/api/account/connected-apps/{id}")).StatusCode);
        Assert.Equal(0, (await ApiSession.JsonOf(await user.Session.GetAsync("/api/account/connected-apps"))).GetArrayLength());

        var refresh = await OAuthFlow.RefreshAsync(new ApiSession(_factory), OAuthFlow.Claude, tokens.GetProperty("refresh_token").GetString()!);

        Assert.Equal(HttpStatusCode.BadRequest, refresh.StatusCode);
    }

    [Fact]
    public async Task Only_the_approval_page_may_send_the_browser_back_to_Claude()
    {
        var session = new ApiSession(_factory);

        var approval = await session.GetAsync("/connect/approve?client_id=x");
        var library = await session.GetAsync("/library");

        Assert.Contains("form-action 'self' https://claude.ai http://localhost:* http://127.0.0.1:*", approval.Headers.GetValues("Content-Security-Policy").Single());
        Assert.DoesNotContain("claude.ai", library.Headers.GetValues("Content-Security-Policy").Single());
    }
}
