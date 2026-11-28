using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Exceptions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.TwoFactor.StartTwoFactorSetup;

public sealed class StartTwoFactorSetupCommandHandler : ICommandHandler<StartTwoFactorSetupCommand, TwoFactorSetupDto>
{
    private const int KeyGroupSize = 4;

    private readonly UserManager<AppUser> _users;
    private readonly ICurrentUser _currentUser;

    public StartTwoFactorSetupCommandHandler(UserManager<AppUser> users, ICurrentUser currentUser)
    {
        _users = users;
        _currentUser = currentUser;
    }

    public async Task<TwoFactorSetupDto> HandleAsync(StartTwoFactorSetupCommand command, CancellationToken cancellationToken)
    {
        var user = await TwoFactorCodes.FindCurrentAsync(_users, _currentUser);

        if (await _users.GetTwoFactorEnabledAsync(user))
        {
            throw new RequestValidationException(["Two-factor sign-in is already on."]);
        }

        (await _users.ResetAuthenticatorKeyAsync(user)).ThrowIfFailed();

        var key = await _users.GetAuthenticatorKeyAsync(user) ?? throw new InvalidOperationException("Identity did not create an authenticator key.");
        var issuer = Uri.EscapeDataString(TwoFactorCodes.Issuer);
        var account = Uri.EscapeDataString(user.Email!);
        var uri = $"otpauth://totp/{issuer}:{account}?secret={key}&issuer={issuer}&digits=6";

        return new TwoFactorSetupDto(FormatKey(key), uri);
    }

    private static string FormatKey(string key)
    {
        return string.Join(' ', key.ToLowerInvariant().Chunk(KeyGroupSize).Select(group => new string(group)));
    }
}
