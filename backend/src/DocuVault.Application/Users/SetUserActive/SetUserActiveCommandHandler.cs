using DocuVault.Application.Abstractions;
using DocuVault.Application.Exceptions;
using DocuVault.Application.Security;

namespace DocuVault.Application.Users.SetUserActive;

public sealed class SetUserActiveCommandHandler : ICommandHandler<SetUserActiveCommand, Unit>
{
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;
    private readonly AccessGuard _guard;

    public SetUserActiveCommandHandler(IUserRepository users, ICurrentUser currentUser, AccessGuard guard)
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

        var user = await _users.GetAsync(command.UserId, cancellationToken);

        user.SetActive(command.IsActive);
        await _users.UpdateAsync(user, cancellationToken);

        return Unit.Value;
    }
}
