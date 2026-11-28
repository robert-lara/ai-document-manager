using System.Net;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class InvitationTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public InvitationTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task An_invitation_can_only_be_used_once()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var invitation = await admin.PostAsync("/api/invitations", new { email = $"once-{Guid.NewGuid():N}@example.com", role = "User" });
        var token = (await ApiSession.JsonOf(invitation)).GetProperty("token").GetString();

        var first = await new ApiSession(_factory).PostAsync("/api/auth/accept-invitation", new { token, displayName = "One", password = AiDocumentManagerFactory.UserPassword });
        var second = await new ApiSession(_factory).PostAsync("/api/auth/accept-invitation", new { token, displayName = "Two", password = AiDocumentManagerFactory.UserPassword });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
    }

    [Fact]
    public async Task A_revoked_invitation_cannot_be_used()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var invitation = await admin.PostAsync("/api/invitations", new { email = $"revoked-{Guid.NewGuid():N}@example.com", role = "User" });
        var body = await ApiSession.JsonOf(invitation);

        await admin.DeleteAsync($"/api/invitations/{body.GetProperty("id").GetGuid()}");

        var attempt = await new ApiSession(_factory).PostAsync(
            "/api/auth/accept-invitation",
            new { token = body.GetProperty("token").GetString(), displayName = "Late", password = AiDocumentManagerFactory.UserPassword });

        Assert.Equal(HttpStatusCode.BadRequest, attempt.StatusCode);
    }

    [Fact]
    public async Task Weak_passwords_are_rejected()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var invitation = await admin.PostAsync("/api/invitations", new { email = $"weak-{Guid.NewGuid():N}@example.com", role = "User" });
        var token = (await ApiSession.JsonOf(invitation)).GetProperty("token").GetString();

        var attempt = await new ApiSession(_factory).PostAsync("/api/auth/accept-invitation", new { token, displayName = "Weak", password = "short" });

        Assert.Equal(HttpStatusCode.BadRequest, attempt.StatusCode);
    }

    [Fact]
    public async Task Only_system_admins_can_invite_admins()
    {
        var systemAdmin = await TestPeople.SignInAdministratorAsync(_factory);
        var admin = await TestPeople.CreateUserAsync(_factory, systemAdmin, "Admin");

        var inviteAdmin = await admin.Session.PostAsync("/api/invitations", new { email = $"x-{Guid.NewGuid():N}@example.com", role = "Admin" });
        var inviteUser = await admin.Session.PostAsync("/api/invitations", new { email = $"y-{Guid.NewGuid():N}@example.com", role = "User" });

        Assert.Equal(HttpStatusCode.Forbidden, inviteAdmin.StatusCode);
        Assert.Equal(HttpStatusCode.Created, inviteUser.StatusCode);
    }

    [Fact]
    public async Task Normal_users_cannot_invite_or_manage_people()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");

        Assert.Equal(HttpStatusCode.Forbidden, (await user.Session.GetAsync("/api/users")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await user.Session.GetAsync("/api/invitations")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await user.Session.PostAsync("/api/invitations", new { email = "a@example.com", role = "User" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await user.Session.PutAsync($"/api/users/{user.Id}/role", new { role = "SystemAdmin" })).StatusCode);
    }

    [Fact]
    public async Task System_admins_cannot_demote_or_deactivate_themselves()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var me = (await ApiSession.JsonOf(await admin.GetAsync("/api/auth/me"))).GetProperty("id").GetGuid();

        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PutAsync($"/api/users/{me}/role", new { role = "User" })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PutAsync($"/api/users/{me}/active", new { isActive = false })).StatusCode);
    }
}
