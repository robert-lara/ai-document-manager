using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.TwoFactor.DisableTwoFactor;

public sealed class DisableTwoFactorCommandHandler : ICommandHandler<DisableTwoFactorCommand, Unit>
{
    private readonly UserManager<AppUser> _users;
    private readonly ICurrentUser _currentUser;

    public DisableTwoFactorCommandHandler(UserManager<AppUser> users, ICurrentUser currentUser)
    {
        _users = users;
        _currentUser = currentUser;
    }

    public async Task<Unit> HandleAsync(DisableTwoFactorCommand command, CancellationToken cancellationToken)
    {
        var user = await TwoFactorCodes.FindCurrentAsync(_users, _currentUser);

        (await _users.SetTwoFactorEnabledAsync(user, false)).ThrowIfFailed();
        (await _users.ResetAuthenticatorKeyAsync(user)).ThrowIfFailed();

        return Unit.Value;
    }
}
