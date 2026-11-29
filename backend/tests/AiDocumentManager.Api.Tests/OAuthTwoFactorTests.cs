using System.Net;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class OAuthTwoFactorTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public OAuthTwoFactorTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task When_two_factor_is_required_people_without_it_cannot_connect_Claude()
    {
        var root = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, root, "User");
        var tokens = await OAuthFlow.ConnectAsync(user.Session, new ApiSession(_factory), OAuthFlow.Claude, OAuthFlow.ClaudeRedirect);
        var setup = await ApiSession.JsonOf(await root.PostAsync("/api/account/two-factor/setup"));

        Assert.Equal(HttpStatusCode.OK, (await root.PostAsync("/api/account/two-factor/enable", new { code = Totp.Code(setup.GetProperty("sharedKey").GetString()!) })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await root.PutAsync("/api/settings/security", new { requireTwoFactor = true })).StatusCode);

        var request = OAuthFlow.AuthorizationRequest(OAuthFlow.Claude, OAuthFlow.ClaudeRedirect, OAuthFlow.NewVerifier());
        var refused = OAuthFlow.RedirectParameters(await OAuthFlow.ApproveAsync(user.Session, request, "change"), OAuthFlow.ClaudeRedirect);
        var refresh = await OAuthFlow.RefreshAsync(new ApiSession(_factory), OAuthFlow.Claude, tokens.GetProperty("refresh_token").GetString()!);

        Assert.Equal("access_denied", refused["error"]);
        Assert.Equal(HttpStatusCode.BadRequest, refresh.StatusCode);
    }
}
