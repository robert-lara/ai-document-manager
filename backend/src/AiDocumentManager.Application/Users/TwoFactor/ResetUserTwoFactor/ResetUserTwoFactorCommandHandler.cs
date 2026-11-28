using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Security;
using AiDocumentManager.Domain.Exceptions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.TwoFactor.ResetUserTwoFactor;

public sealed class ResetUserTwoFactorCommandHandler : ICommandHandler<ResetUserTwoFactorCommand, Unit>
{
    private readonly UserManager<AppUser> _users;
    private readonly AccessGuard _guard;

    public ResetUserTwoFactorCommandHandler(UserManager<AppUser> users, AccessGuard guard)
    {
        _users = users;
        _guard = guard;
    }

    public async Task<Unit> HandleAsync(ResetUserTwoFactorCommand command, CancellationToken cancellationToken)
    {
        _guard.RequireSystemAdmin();

        var user = await _users.FindByIdAsync(command.UserId.ToString()) ?? throw new UserNotFoundException(command.UserId);

        (await _users.SetTwoFactorEnabledAsync(user, false)).ThrowIfFailed();
        (await _users.ResetAuthenticatorKeyAsync(user)).ThrowIfFailed();

        return Unit.Value;
    }
}
