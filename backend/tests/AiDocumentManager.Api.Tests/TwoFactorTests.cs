using System.Net;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class TwoFactorTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public TwoFactorTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task With_two_factor_on_sign_in_needs_the_authenticator_code_or_a_recovery_code()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");
        var setup = await ApiSession.JsonOf(await user.Session.PostAsync("/api/account/two-factor/setup"));
        var sharedKey = setup.GetProperty("sharedKey").GetString()!;

        Assert.StartsWith("otpauth://totp/", setup.GetProperty("authenticatorUri").GetString());
        Assert.Equal(HttpStatusCode.BadRequest, (await user.Session.PostAsync("/api/account/two-factor/enable", new { code = "000000" })).StatusCode);

        var enabled = await user.Session.PostAsync("/api/account/two-factor/enable", new { code = Totp.Code(sharedKey) });
        var recoveryCodes = (await ApiSession.JsonOf(enabled)).GetProperty("recoveryCodes").EnumerateArray().Select(code => code.GetString()!).ToList();

        Assert.Equal(HttpStatusCode.OK, enabled.StatusCode);
        Assert.Equal(10, recoveryCodes.Count);
        Assert.Equal(HttpStatusCode.OK, (await user.Session.GetAsync("/api/auth/me")).StatusCode);

        var withCode = new ApiSession(_factory);
        var firstStep = await withCode.PostAsync("/api/auth/login", new { email = user.Email, password = AiDocumentManagerFactory.UserPassword });

        Assert.Equal(HttpStatusCode.Accepted, firstStep.StatusCode);
        Assert.True((await ApiSession.JsonOf(firstStep)).GetProperty("requiresTwoFactor").GetBoolean());
        Assert.Equal(HttpStatusCode.Unauthorized, (await withCode.GetAsync("/api/auth/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await withCode.PostAsync("/api/auth/login-2fa", new { code = "000000" })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await withCode.PostAsync("/api/auth/login-2fa", new { code = Totp.Code(sharedKey) })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await withCode.GetAsync("/api/auth/me")).StatusCode);

        var withRecovery = new ApiSession(_factory);
        await withRecovery.PostAsync("/api/auth/login", new { email = user.Email, password = AiDocumentManagerFactory.UserPassword });

        Assert.Equal(HttpStatusCode.OK, (await withRecovery.PostAsync("/api/auth/login-2fa", new { recoveryCode = recoveryCodes[0].ToLowerInvariant() })).StatusCode);

        var reused = new ApiSession(_factory);
        await reused.PostAsync("/api/auth/login", new { email = user.Email, password = AiDocumentManagerFactory.UserPassword });

        Assert.Equal(HttpStatusCode.Unauthorized, (await reused.PostAsync("/api/auth/login-2fa", new { recoveryCode = recoveryCodes[0] })).StatusCode);

        var status = await ApiSession.JsonOf(await user.Session.GetAsync("/api/account/two-factor"));

        Assert.True(status.GetProperty("enabled").GetBoolean());
        Assert.Equal(9, status.GetProperty("recoveryCodesLeft").GetInt32());
    }

    [Fact]
    public async Task Turning_two_factor_off_and_an_admin_reset_both_bring_back_password_only_sign_in()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var first = await EnableTwoFactorAsync(await TestPeople.CreateUserAsync(_factory, admin, "User"));
        var second = await EnableTwoFactorAsync(await TestPeople.CreateUserAsync(_factory, admin, "User"));

        Assert.Equal(HttpStatusCode.NoContent, (await first.Session.PostAsync("/api/account/two-factor/disable")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await first.Session.PostAsync($"/api/users/{second.Id}/two-factor/reset")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PostAsync($"/api/users/{second.Id}/two-factor/reset")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Login(first.Email)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Login(second.Email)).StatusCode);
    }

    private async Task<TestUser> EnableTwoFactorAsync(TestUser user)
    {
        var setup = await ApiSession.JsonOf(await user.Session.PostAsync("/api/account/two-factor/setup"));
        var enabled = await user.Session.PostAsync("/api/account/two-factor/enable", new { code = Totp.Code(setup.GetProperty("sharedKey").GetString()!) });

        Assert.Equal(HttpStatusCode.OK, enabled.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, (await Login(user.Email)).StatusCode);

        return user;
    }

    private Task<HttpResponseMessage> Login(string email)
    {
        return new ApiSession(_factory).PostAsync("/api/auth/login", new { email, password = AiDocumentManagerFactory.UserPassword });
    }
}
