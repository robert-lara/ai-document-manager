using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Exceptions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.ResetPassword;

public sealed class ResetPasswordCommandHandler : ICommandHandler<ResetPasswordCommand, Unit>
{
    private const string InvalidTokenCode = "InvalidToken";

    private readonly UserManager<AppUser> _users;

    public ResetPasswordCommandHandler(UserManager<AppUser> users)
    {
        _users = users;
    }

    public async Task<Unit> HandleAsync(ResetPasswordCommand command, CancellationToken cancellationToken)
    {
        var user = await _users.FindByEmailAsync(command.Email.Trim());

        if (user is null || UserLockout.IsDeactivated(user.LockoutEnd))
        {
            throw new InvalidPasswordResetException();
        }

        var result = await _users.ResetPasswordAsync(user, command.Token, command.NewPassword);

        if (result.Errors.Any(error => error.Code == InvalidTokenCode))
        {
            throw new InvalidPasswordResetException();
        }

        result.ThrowIfFailed();
        (await _users.ResetAccessFailedCountAsync(user)).ThrowIfFailed();
        (await _users.SetLockoutEndDateAsync(user, null)).ThrowIfFailed();

        return Unit.Value;
    }
}
