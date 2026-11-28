using System.Net;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class AuthenticationTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public AuthenticationTests(AiDocumentManagerFactory factory)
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
        await _factory.EnsureAdministratorAsync();

        var anonymous = new ApiSession(_factory);
        var wrongPassword = await anonymous.PostAsync("/api/auth/login", new { email = AiDocumentManagerFactory.AdminEmail, password = "not-the-password-1" });
        var unknownUser = await anonymous.PostAsync("/api/auth/login", new { email = "nobody@example.com", password = "not-the-password-1" });

        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownUser.StatusCode);
        Assert.Equal(await wrongPassword.Content.ReadAsStringAsync(), await unknownUser.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Session_cookie_is_http_only_and_same_site_strict()
    {
        await _factory.EnsureAdministratorAsync();

        var anonymous = new ApiSession(_factory);
        var response = await anonymous.PostAsync("/api/auth/login", new { email = AiDocumentManagerFactory.AdminEmail, password = AiDocumentManagerFactory.AdminPassword });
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
        var login = await retry.PostAsync("/api/auth/login", new { email = user.Email, password = AiDocumentManagerFactory.UserPassword });

        Assert.Equal(HttpStatusCode.Locked, login.StatusCode);
    }

    [Fact]
    public async Task Repeated_wrong_passwords_lock_the_account()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var attacker = new ApiSession(_factory);

        for (var attempt = 0; attempt < 4; attempt++)
        {
            var wrong = await attacker.PostAsync("/api/auth/login", new { email = user.Email, password = "not-the-password-1" });

            Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        }

        await attacker.PostAsync("/api/auth/login", new { email = user.Email, password = "not-the-password-1" });
        var correct = await attacker.PostAsync("/api/auth/login", new { email = user.Email, password = AiDocumentManagerFactory.UserPassword });

        Assert.Equal(HttpStatusCode.Locked, correct.StatusCode);
    }
}
