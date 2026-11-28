using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Exceptions;
using AiDocumentManager.Application.Security;
using AiDocumentManager.Domain.Exceptions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.SetUserActive;

public sealed class SetUserActiveCommandHandler : ICommandHandler<SetUserActiveCommand, Unit>
{
    private readonly UserManager<AppUser> _users;
    private readonly ICurrentUser _currentUser;
    private readonly AccessGuard _guard;

    public SetUserActiveCommandHandler(UserManager<AppUser> users, ICurrentUser currentUser, AccessGuard guard)
    {
        _users = users;
        _currentUser = currentUser;
        _guard = guard;
    }

    public async Task<Unit> HandleAsync(SetUserActiveCommand command, CancellationToken cancellationToken)
    {
        _guard.RequireSystemAdmin();

        if (command.UserId == _currentUser.UserId)
        {
            throw new RequestValidationException(["You cannot deactivate your own account."]);
        }

        var user = await _users.FindByIdAsync(command.UserId.ToString()) ?? throw new UserNotFoundException(command.UserId);

        if (command.IsActive)
        {
            (await _users.SetLockoutEndDateAsync(user, null)).ThrowIfFailed();
            (await _users.ResetAccessFailedCountAsync(user)).ThrowIfFailed();
        }
        else
        {
            (await _users.SetLockoutEnabledAsync(user, true)).ThrowIfFailed();
            (await _users.SetLockoutEndDateAsync(user, UserLockout.DeactivatedUntil)).ThrowIfFailed();
        }

        (await _users.UpdateSecurityStampAsync(user)).ThrowIfFailed();

        return Unit.Value;
    }
}
