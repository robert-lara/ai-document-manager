using System.Security.Claims;
using AiDocumentManager.Api.OAuth;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AiDocumentManager.Api.Endpoints;

internal static class OAuthEndpoints
{
    public const string ApprovalPagePath = "/connect/approve";

    public static IEndpointRouteBuilder MapOAuthEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet(OAuthServiceCollectionExtensions.AuthorizationPath, ShowApprovalPage).AllowAnonymous();
        routes.MapPost(OAuthServiceCollectionExtensions.AuthorizationPath, ApproveAsync).AllowAnonymous();
        routes.MapPost(OAuthServiceCollectionExtensions.TokenPath, IssueTokensAsync).AllowAnonymous();

        return routes;
    }

    private static IResult ShowApprovalPage(HttpContext context)
    {
        return Results.Redirect(ApprovalPagePath + context.Request.QueryString);
    }

    private static async Task<IResult> ApproveAsync(
        HttpContext context,
        UserManager<AppUser> users,
        ConnectedAppAccess access,
        ConnectedAppIdentityFactory identities,
        CancellationToken cancellationToken)
    {
        var request = context.GetOpenIddictServerRequest() ?? throw new InvalidOperationException("The authorization request is missing.");

        if (await users.GetUserAsync(context.User) is not { } user)
        {
            return Refuse(Errors.LoginRequired, "Sign in to AI Document Manager first.");
        }

        if (!await access.IsAllowedAsync(user, cancellationToken))
        {
            return Refuse(Errors.AccessDenied, "This account cannot connect apps right now.");
        }

        var allowed = ApprovalDecision.AllowedScopes(request.GetParameter(ApprovalDecision.ParameterName)?.ToString());
        var requested = request.GetScopes();
        var granted = (requested.IsEmpty ? [OAuthScopes.Read] : requested).Where(allowed.Contains).ToList();

        if (!granted.Contains(OAuthScopes.Read) && !granted.Contains(OAuthScopes.Write))
        {
            return Refuse(Errors.AccessDenied, "Access was not allowed.");
        }

        var principal = await identities.CreateAsync(user, request.ClientId!, granted, request.GetResources(), cancellationToken);

        return Results.SignIn(principal, authenticationScheme: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    private static async Task<IResult> IssueTokensAsync(
        HttpContext context,
        UserManager<AppUser> users,
        ConnectedAppAccess access,
        ConnectedAppIdentityFactory identities,
        CancellationToken cancellationToken)
    {
        var result = await context.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        var principal = result.Principal;
        var user = principal?.GetClaim(Claims.Subject) is { } subject ? await users.FindByIdAsync(subject) : null;

        if (principal is null || user is null
            || !await access.IsStillAllowedAsync(user, principal.GetClaim(identities.SecurityStampClaimType), cancellationToken))
        {
            return Refuse(Errors.InvalidGrant, "Sign in to AI Document Manager again.");
        }

        return Results.SignIn(new ClaimsPrincipal(principal.Identity!), authenticationScheme: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    private static IResult Refuse(string error, string description)
    {
        var properties = new AuthenticationProperties(new Dictionary<string, string?>
        {
            [OpenIddictServerAspNetCoreConstants.Properties.Error] = error,
            [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] = description
        });

        return Results.Forbid(properties, [OpenIddictServerAspNetCoreDefaults.AuthenticationScheme]);
    }
}
