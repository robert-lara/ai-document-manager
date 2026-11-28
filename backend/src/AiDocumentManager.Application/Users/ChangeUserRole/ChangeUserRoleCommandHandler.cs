using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Exceptions;
using AiDocumentManager.Application.Security;
using AiDocumentManager.Domain.Exceptions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.ChangeUserRole;

public sealed class ChangeUserRoleCommandHandler : ICommandHandler<ChangeUserRoleCommand, Unit>
{
    private readonly UserManager<AppUser> _users;
    private readonly ICurrentUser _currentUser;
    private readonly AccessGuard _guard;

    public ChangeUserRoleCommandHandler(UserManager<AppUser> users, ICurrentUser currentUser, AccessGuard guard)
    {
        _users = users;
        _currentUser = currentUser;
        _guard = guard;
    }

    public async Task<Unit> HandleAsync(ChangeUserRoleCommand command, CancellationToken cancellationToken)
    {
        _guard.RequireSystemAdmin();

        if (command.UserId == _currentUser.UserId)
        {
            throw new RequestValidationException(["You cannot change your own role."]);
        }

        var user = await _users.FindByIdAsync(command.UserId.ToString()) ?? throw new UserNotFoundException(command.UserId);

        (await _users.RemoveFromRolesAsync(user, await _users.GetRolesAsync(user))).ThrowIfFailed();
        (await _users.AddToRoleAsync(user, command.Role.ToString())).ThrowIfFailed();
        (await _users.UpdateSecurityStampAsync(user)).ThrowIfFailed();

        return Unit.Value;
    }
}
