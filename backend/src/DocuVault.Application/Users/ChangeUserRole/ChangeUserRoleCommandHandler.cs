using DocuVault.Application.Abstractions;
using DocuVault.Application.Exceptions;
using DocuVault.Application.Security;

namespace DocuVault.Application.Users.ChangeUserRole;

public sealed class ChangeUserRoleCommandHandler : ICommandHandler<ChangeUserRoleCommand, Unit>
{
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;
    private readonly AccessGuard _guard;

    public ChangeUserRoleCommandHandler(IUserRepository users, ICurrentUser currentUser, AccessGuard guard)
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

        var user = await _users.GetAsync(command.UserId, cancellationToken);

        user.ChangeRole(command.Role);
        await _users.UpdateAsync(user, cancellationToken);

        return Unit.Value;
    }
}
