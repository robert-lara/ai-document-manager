using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using OpenIddict.Abstractions;
using OpenIddict.Validation;
using static OpenIddict.Abstractions.OpenIddictConstants;
using static OpenIddict.Validation.OpenIddictValidationEvents;
using static OpenIddict.Validation.OpenIddictValidationHandlers;

namespace AiDocumentManager.Api.OAuth;

internal sealed class ConnectedAppTokenCheck : IOpenIddictValidationHandler<ProcessAuthenticationContext>
{
    private readonly UserManager<AppUser> _users;
    private readonly ConnectedAppAccess _access;
    private readonly string _securityStampClaimType;

    public ConnectedAppTokenCheck(UserManager<AppUser> users, ConnectedAppAccess access, IOptions<IdentityOptions> identityOptions)
    {
        _users = users;
        _access = access;
        _securityStampClaimType = identityOptions.Value.ClaimsIdentity.SecurityStampClaimType;
    }

    public static OpenIddictValidationHandlerDescriptor Descriptor { get; }
        = OpenIddictValidationHandlerDescriptor.CreateBuilder<ProcessAuthenticationContext>()
            .UseScopedHandler<ConnectedAppTokenCheck>()
            .SetOrder(ValidateAccessToken.Descriptor.Order + 1)
            .SetType(OpenIddictValidationHandlerType.Custom)
            .Build();

    public async ValueTask HandleAsync(ProcessAuthenticationContext context)
    {
        if (context.AccessTokenPrincipal is not { } principal)
        {
            return;
        }

        var user = principal.GetClaim(Claims.Subject) is { } subject ? await _users.FindByIdAsync(subject) : null;

        if (user is null || !await _access.IsStillAllowedAsync(user, principal.GetClaim(_securityStampClaimType), context.CancellationToken))
        {
            context.Reject(Errors.InvalidToken, "Sign in to AI Document Manager again.");
        }
    }
}
