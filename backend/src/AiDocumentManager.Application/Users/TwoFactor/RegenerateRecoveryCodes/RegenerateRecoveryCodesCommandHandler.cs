using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Exceptions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.TwoFactor.RegenerateRecoveryCodes;

public sealed class RegenerateRecoveryCodesCommandHandler : ICommandHandler<RegenerateRecoveryCodesCommand, RecoveryCodesDto>
{
    private readonly UserManager<AppUser> _users;
    private readonly ICurrentUser _currentUser;

    public RegenerateRecoveryCodesCommandHandler(UserManager<AppUser> users, ICurrentUser currentUser)
    {
        _users = users;
        _currentUser = currentUser;
    }

    public async Task<RecoveryCodesDto> HandleAsync(RegenerateRecoveryCodesCommand command, CancellationToken cancellationToken)
    {
        var user = await TwoFactorCodes.FindCurrentAsync(_users, _currentUser);

        if (!await _users.GetTwoFactorEnabledAsync(user))
        {
            throw new RequestValidationException(["Turn on two-factor sign-in first."]);
        }

        var codes = await _users.GenerateNewTwoFactorRecoveryCodesAsync(user, TwoFactorCodes.RecoveryCodeCount);

        return new RecoveryCodesDto(codes?.ToList() ?? []);
    }
}
