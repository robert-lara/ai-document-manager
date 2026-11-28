using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Exceptions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.TwoFactor.DisableTwoFactor;

public sealed class DisableTwoFactorCommandHandler : ICommandHandler<DisableTwoFactorCommand, Unit>
{
    private readonly UserManager<AppUser> _users;
    private readonly ICurrentUser _currentUser;
    private readonly TwoFactorRequirement _requirement;

    public DisableTwoFactorCommandHandler(UserManager<AppUser> users, ICurrentUser currentUser, TwoFactorRequirement requirement)
    {
        _users = users;
        _currentUser = currentUser;
        _requirement = requirement;
    }

    public async Task<Unit> HandleAsync(DisableTwoFactorCommand command, CancellationToken cancellationToken)
    {
        if (await _requirement.IsRequiredAsync(cancellationToken))
        {
            throw new RequestValidationException(["Your organization requires two-factor sign-in, so it can't be turned off."]);
        }

        var user = await TwoFactorCodes.FindCurrentAsync(_users, _currentUser);

        (await _users.SetTwoFactorEnabledAsync(user, false)).ThrowIfFailed();
        (await _users.ResetAuthenticatorKeyAsync(user)).ThrowIfFailed();

        return Unit.Value;
    }
}
