using System.Net;
using DocuVault.Api.Tests.Support;

namespace DocuVault.Api.Tests;

public sealed class AuthenticationTests : IClassFixture<DocuVaultFactory>
{
    private readonly DocuVaultFactory _factory;

    public AuthenticationTests(DocuVaultFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Anonymous_requests_are_rejected()
    {
        var anonymous = new ApiSession(_factory);

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/folders/tree")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync("/api/documents/search?text=a")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.PostAsync("/api/assistant/ask", new { messages = Array.Empty<object>() })).StatusCode);
    }

    [Fact]
    public async Task Health_check_is_public()
    {
        using var client = _factory.CreateClient();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/healthz")).StatusCode);
    }

    [Fact]
    public async Task Writes_without_the_requested_with_header_are_rejected()
    {
        using var client = _factory.CreateClient();
        var response = await client.PostAsync("/api/auth/login", new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Wrong_credentials_are_rejected_the_same_way_for_unknown_and_known_accounts()
    {
        var anonymous = new ApiSession(_factory);
        var wrongPassword = await anonymous.PostAsync("/api/auth/login", new { email = DocuVaultFactory.AdminEmail, password = "not-the-password-1" });
        var unknownUser = await anonymous.PostAsync("/api/auth/login", new { email = "nobody@example.com", password = "not-the-password-1" });

        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownUser.StatusCode);
        Assert.Equal(await wrongPassword.Content.ReadAsStringAsync(), await unknownUser.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Session_cookie_is_http_only_and_same_site_strict()
    {
        var anonymous = new ApiSession(_factory);
        var response = await anonymous.PostAsync("/api/auth/login", new { email = DocuVaultFactory.AdminEmail, password = DocuVaultFactory.AdminPassword });
        var cookie = string.Join(" ", response.Headers.GetValues("Set-Cookie"));

        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Logging_out_ends_the_session()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);

        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/api/auth/me")).StatusCode);

        await admin.PostAsync("/api/auth/logout");

        Assert.Equal(HttpStatusCode.Unauthorized, (await admin.GetAsync("/api/auth/me")).StatusCode);
    }

    [Fact]
    public async Task Deactivated_users_lose_their_session_and_cannot_sign_in()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");

        Assert.Equal(HttpStatusCode.OK, (await user.Session.GetAsync("/api/auth/me")).StatusCode);

        await admin.PutAsync($"/api/users/{user.Id}/active", new { isActive = false });

        Assert.Equal(HttpStatusCode.Unauthorized, (await user.Session.GetAsync("/api/auth/me")).StatusCode);

        var retry = new ApiSession(_factory);
        var login = await retry.PostAsync("/api/auth/login", new { email = user.Email, password = DocuVaultFactory.UserPassword });

        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }
}
