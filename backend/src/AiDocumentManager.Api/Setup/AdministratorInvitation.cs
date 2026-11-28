using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Setup.InviteAdministrator;

namespace AiDocumentManager.Api.Setup;

internal static class AdministratorInvitation
{
    public static async Task EnsureAsync(IServiceProvider services, string adminEmail)
    {
        await using var scope = services.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<InviteAdministratorCommand, Unit>>();

        await handler.HandleAsync(new InviteAdministratorCommand(adminEmail), CancellationToken.None);
    }
}
