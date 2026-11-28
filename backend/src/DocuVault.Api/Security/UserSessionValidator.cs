using System.Security.Claims;
using DocuVault.Application.Abstractions;
using DocuVault.Domain.Exceptions;
using DocuVault.Domain.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace DocuVault.Api.Security;

internal static class UserSessionValidator
{
    public static async Task ValidateAsync(CookieValidatePrincipalContext context)
    {
        var user = await FindUserAsync(context);

        if (user is null || !user.IsActive)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync();

            return;
        }

        if (context.Principal?.FindFirstValue(ClaimTypes.Role) != user.Role.ToString())
        {
            context.ReplacePrincipal(SessionPrincipalFactory.Create(user.Id, user.Email, user.DisplayName, user.Role));
            context.ShouldRenew = true;
        }
    }

    private static async Task<AppUser?> FindUserAsync(CookieValidatePrincipalContext context)
    {
        if (!Guid.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return null;
        }

        var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();

        try
        {
            return await users.GetAsync(userId, context.HttpContext.RequestAborted);
        }
        catch (UserNotFoundException)
        {
            return null;
        }
    }
}
