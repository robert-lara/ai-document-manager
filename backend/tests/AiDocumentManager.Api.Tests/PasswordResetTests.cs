using System.Net;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class PasswordResetTests : IClassFixture<AiDocumentManagerFactory>
{
    private const string NewPassword = "A-Brand-New-Password-5";

    private readonly AiDocumentManagerFactory _factory;

    public PasswordResetTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task A_forgotten_password_is_reset_through_the_emailed_link_and_the_link_works_once()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var anonymous = new ApiSession(_factory);

        Assert.Equal(HttpStatusCode.NoContent, (await anonymous.PostAsync("/api/auth/forgot-password", new { email = user.Email })).StatusCode);

        var token = _factory.PasswordResets.TokenFor(user.Email);
        var reset = await anonymous.PostAsync("/api/auth/reset-password", new { email = user.Email, token, newPassword = NewPassword });
        var again = await anonymous.PostAsync("/api/auth/reset-password", new { email = user.Email, token, newPassword = "Yet-Another-Password-6" });

        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await user.Session.GetAsync("/api/auth/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Login(user.Email, AiDocumentManagerFactory.UserPassword)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Login(user.Email, NewPassword)).StatusCode);
    }

    [Fact]
    public async Task Unknown_and_deactivated_accounts_get_the_same_answer_and_no_email()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        await admin.PutAsync($"/api/users/{user.Id}/active", new { isActive = false });
        var anonymous = new ApiSession(_factory);

        var unknown = await anonymous.PostAsync("/api/auth/forgot-password", new { email = "nobody-here@example.com" });
        var deactivated = await anonymous.PostAsync("/api/auth/forgot-password", new { email = user.Email });

        Assert.Equal(HttpStatusCode.NoContent, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deactivated.StatusCode);
        Assert.False(_factory.PasswordResets.WasSentTo("nobody-here@example.com"));
        Assert.False(_factory.PasswordResets.WasSentTo(user.Email));
    }

    [Fact]
    public async Task A_made_up_token_is_rejected()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");

        var response = await new ApiSession(_factory).PostAsync("/api/auth/reset-password", new { email = user.Email, token = "made-up", newPassword = NewPassword });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private Task<HttpResponseMessage> Login(string email, string password)
    {
        return new ApiSession(_factory).PostAsync("/api/auth/login", new { email, password });
    }
}
