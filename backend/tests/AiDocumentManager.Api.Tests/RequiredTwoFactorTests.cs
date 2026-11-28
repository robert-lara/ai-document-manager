using System.Net;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class RequiredTwoFactorTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public RequiredTwoFactorTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task A_system_admin_can_require_two_factor_and_people_without_it_must_set_it_up_first()
    {
        var root = await TestPeople.SignInAdministratorAsync(_factory);
        var admin = await TestPeople.CreateUserAsync(_factory, root, "Admin");
        var user = await TestPeople.CreateUserAsync(_factory, root, "User");

        Assert.False((await ApiSession.JsonOf(await root.GetAsync("/api/settings/security"))).GetProperty("requireTwoFactor").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, (await user.Session.GetAsync("/api/settings/security")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await admin.Session.PutAsync("/api/settings/security", new { requireTwoFactor = true })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await root.PutAsync("/api/settings/security", new { requireTwoFactor = true })).StatusCode);

        await EnableTwoFactorAsync(root);

        Assert.Equal(HttpStatusCode.NoContent, (await root.PutAsync("/api/settings/security", new { requireTwoFactor = true })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await root.GetAsync("/api/folders/tree")).StatusCode);

        var me = await ApiSession.JsonOf(await user.Session.GetAsync("/api/auth/me"));
        var blocked = await user.Session.GetAsync("/api/folders/tree");
        var status = await ApiSession.JsonOf(await user.Session.GetAsync("/api/account/two-factor"));

        Assert.True(me.GetProperty("mustSetUpTwoFactor").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);
        Assert.Equal("TwoFactorSetupRequired", (await ApiSession.JsonOf(blocked)).GetProperty("title").GetString());
        Assert.True(status.GetProperty("required").GetBoolean());

        await EnableTwoFactorAsync(user);

        Assert.False((await ApiSession.JsonOf(await user.Session.GetAsync("/api/auth/me"))).GetProperty("mustSetUpTwoFactor").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, (await user.Session.GetAsync("/api/folders/tree")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await user.Session.PostAsync("/api/account/two-factor/disable")).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await root.PostAsync($"/api/users/{user.Id}/two-factor/reset")).StatusCode);

        var again = new ApiSession(_factory);
        var signIn = await again.PostAsync("/api/auth/login", new { email = user.Email, password = AiDocumentManagerFactory.UserPassword });

        Assert.Equal(HttpStatusCode.OK, signIn.StatusCode);
        Assert.True((await ApiSession.JsonOf(signIn)).GetProperty("mustSetUpTwoFactor").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, (await again.GetAsync("/api/folders/tree")).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await root.PutAsync("/api/settings/security", new { requireTwoFactor = false })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await again.GetAsync("/api/folders/tree")).StatusCode);
    }

    private static async Task EnableTwoFactorAsync(ApiSession session)
    {
        var setup = await ApiSession.JsonOf(await session.PostAsync("/api/account/two-factor/setup"));
        var enabled = await session.PostAsync("/api/account/two-factor/enable", new { code = Totp.Code(setup.GetProperty("sharedKey").GetString()!) });

        Assert.Equal(HttpStatusCode.OK, enabled.StatusCode);
    }

    private static Task EnableTwoFactorAsync(TestUser user)
    {
        return EnableTwoFactorAsync(user.Session);
    }
}
