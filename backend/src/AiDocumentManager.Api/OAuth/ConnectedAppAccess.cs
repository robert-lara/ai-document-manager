using AiDocumentManager.Application.Users.TwoFactor;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Api.OAuth;

internal sealed class ConnectedAppAccess
{
    private readonly UserManager<AppUser> _users;
    private readonly SignInManager<AppUser> _signIn;
    private readonly TwoFactorRequirement _twoFactor;

    public ConnectedAppAccess(UserManager<AppUser> users, SignInManager<AppUser> signIn, TwoFactorRequirement twoFactor)
    {
        _users = users;
        _signIn = signIn;
        _twoFactor = twoFactor;
    }

    public async Task<bool> IsAllowedAsync(AppUser user, CancellationToken cancellationToken)
    {
        return !await _users.IsLockedOutAsync(user)
            && await _signIn.CanSignInAsync(user)
            && !await _twoFactor.MustSetUpAsync(await _users.GetTwoFactorEnabledAsync(user), cancellationToken);
    }

    public async Task<bool> IsStillAllowedAsync(AppUser user, string? securityStamp, CancellationToken cancellationToken)
    {
        return securityStamp == await _users.GetSecurityStampAsync(user) && await IsAllowedAsync(user, cancellationToken);
    }
}
