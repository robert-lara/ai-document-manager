using System.Security.Claims;
using DocuVault.Domain.Users;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace DocuVault.Api.Security;

internal static class SessionPrincipalFactory
{
    public static ClaimsPrincipal Create(Guid id, string email, string displayName, UserRole role)
    {
        var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, displayName),
                new Claim(ClaimTypes.Role, role.ToString())
            ],
            CookieAuthenticationDefaults.AuthenticationScheme);

        return new ClaimsPrincipal(identity);
    }
}
