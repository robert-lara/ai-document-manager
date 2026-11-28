using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Exceptions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.TwoFactor.EnableTwoFactor;

public sealed class EnableTwoFactorCommandHandler : ICommandHandler<EnableTwoFactorCommand, RecoveryCodesDto>
{
    private readonly UserManager<AppUser> _users;
    private readonly ICurrentUser _currentUser;

    public EnableTwoFactorCommandHandler(UserManager<AppUser> users, ICurrentUser currentUser)
    {
        _users = users;
        _currentUser = currentUser;
    }

    public async Task<RecoveryCodesDto> HandleAsync(EnableTwoFactorCommand command, CancellationToken cancellationToken)
    {
        var user = await TwoFactorCodes.FindCurrentAsync(_users, _currentUser);
        var codeIsValid = await _users.VerifyTwoFactorTokenAsync(
            user,
            _users.Options.Tokens.AuthenticatorTokenProvider,
            TwoFactorCodes.Normalize(command.Code));

        if (!codeIsValid)
        {
            throw new RequestValidationException(["The code is not valid. Check the time on your phone and try again."]);
        }

        (await _users.SetTwoFactorEnabledAsync(user, true)).ThrowIfFailed();

        var codes = await _users.GenerateNewTwoFactorRecoveryCodesAsync(user, TwoFactorCodes.RecoveryCodeCount);

        return new RecoveryCodesDto(codes?.ToList() ?? []);
    }
}
