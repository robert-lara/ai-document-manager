using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Exceptions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.TwoFactor;

public static class TwoFactorCodes
{
    public const int RecoveryCodeCount = 10;
    public const string Issuer = "AI Document Manager";

    public static string Normalize(string code)
    {
        return code.Replace(" ", string.Empty).Replace("-", string.Empty).Trim();
    }

    public static string NormalizeRecoveryCode(string code)
    {
        return code.Replace(" ", string.Empty).Trim().ToUpperInvariant();
    }

    public static async Task<AppUser> FindCurrentAsync(UserManager<AppUser> users, ICurrentUser currentUser)
    {
        return await users.FindByIdAsync(currentUser.UserId.ToString()) ?? throw new UserNotFoundException(currentUser.UserId);
    }
}
