using System.Net;
using AiDocumentManager.Api.Tests.Support;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Setup.InviteAdministrator;
using Microsoft.Extensions.DependencyInjection;

namespace AiDocumentManager.Api.Tests;

public sealed class AdministratorInvitationTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public AdministratorInvitationTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task The_first_administrator_is_invited_by_email_and_a_restart_replaces_the_link()
    {
        var anonymous = new ApiSession(_factory);
        var before = await ApiSession.JsonOf(await anonymous.GetAsync("/api/setup/status"));
        var firstToken = _factory.Invitations.LatestTokenFor(AiDocumentManagerFactory.AdminEmail);

        Assert.Equal("NeedsAdministrator", before.GetProperty("stage").GetString());

        await InviteAgainAsync();
        var secondToken = _factory.Invitations.LatestTokenFor(AiDocumentManagerFactory.AdminEmail);
        var oldLink = await anonymous.PostAsync("/api/auth/accept-invitation", Accept(firstToken));
        var newLink = await new ApiSession(_factory).PostAsync("/api/auth/accept-invitation", Accept(secondToken));

        Assert.NotEqual(firstToken, secondToken);
        Assert.Equal(HttpStatusCode.BadRequest, oldLink.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newLink.StatusCode);
        Assert.Equal("SystemAdmin", (await ApiSession.JsonOf(newLink)).GetProperty("role").GetString());

        var sentSoFar = _factory.Invitations.CountFor(AiDocumentManagerFactory.AdminEmail);
        await InviteAgainAsync();
        var after = await ApiSession.JsonOf(await anonymous.GetAsync("/api/setup/status"));

        Assert.Equal(sentSoFar, _factory.Invitations.CountFor(AiDocumentManagerFactory.AdminEmail));
        Assert.Equal("Ready", after.GetProperty("stage").GetString());
    }

    private async Task InviteAgainAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<InviteAdministratorCommand, Unit>>();

        await handler.HandleAsync(new InviteAdministratorCommand(AiDocumentManagerFactory.AdminEmail), CancellationToken.None);
    }

    private static object Accept(string token)
    {
        return new { token, displayName = "Owner", password = AiDocumentManagerFactory.AdminPassword };
    }
}
