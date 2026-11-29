using System.Security.Claims;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AiDocumentManager.Api.OAuth;

internal sealed class ConnectedAppIdentityFactory
{
    private readonly UserManager<AppUser> _users;
    private readonly IOpenIddictApplicationManager _applications;
    private readonly IOpenIddictAuthorizationManager _authorizations;
    private readonly string _securityStampClaimType;

    public ConnectedAppIdentityFactory(
        UserManager<AppUser> users,
        IOpenIddictApplicationManager applications,
        IOpenIddictAuthorizationManager authorizations,
        IOptions<IdentityOptions> identityOptions)
    {
        _users = users;
        _applications = applications;
        _authorizations = authorizations;
        _securityStampClaimType = identityOptions.Value.ClaimsIdentity.SecurityStampClaimType;
    }

    public string SecurityStampClaimType => _securityStampClaimType;

    public async Task<ClaimsPrincipal> CreateAsync(
        AppUser user,
        string clientId,
        IEnumerable<string> scopes,
        IEnumerable<string> resources,
        CancellationToken cancellationToken)
    {
        var subject = user.Id.ToString();
        var identity = new ClaimsIdentity(TokenValidationParameters.DefaultAuthenticationType, Claims.Name, Claims.Role);

        identity.SetClaim(Claims.Subject, subject)
            .SetClaim(Claims.Name, await _users.GetEmailAsync(user))
            .SetClaim(_securityStampClaimType, await _users.GetSecurityStampAsync(user))
            .SetClaims(Claims.Role, [.. await _users.GetRolesAsync(user)]);
        identity.SetScopes(scopes);
        identity.SetResources(resources);

        var application = await _applications.FindByClientIdAsync(clientId, cancellationToken)
            ?? throw new InvalidOperationException($"The client {clientId} is not registered.");
        var authorization = await _authorizations.CreateAsync(
            identity,
            subject,
            await _applications.GetIdAsync(application, cancellationToken) ?? string.Empty,
            AuthorizationTypes.Permanent,
            identity.GetScopes(),
            cancellationToken);

        identity.SetAuthorizationId(await _authorizations.GetIdAsync(authorization, cancellationToken));
        identity.SetDestinations(_ => [Destinations.AccessToken]);

        return new ClaimsPrincipal(identity);
    }
}
