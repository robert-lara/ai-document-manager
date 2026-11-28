using DocuVault.Api.Contracts;
using DocuVault.Api.Security;
using DocuVault.Application.Abstractions;
using DocuVault.Application.Invitations.AcceptInvitation;
using DocuVault.Application.Users;
using DocuVault.Application.Users.GetCurrentUser;
using DocuVault.Application.Users.Login;
using Microsoft.AspNetCore.Authentication;

namespace DocuVault.Api.Endpoints;

internal static class AuthEndpoints
{
    public const string RateLimitPolicy = "auth";

    private const string RoutePrefix = "/api/auth";

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder routes)
    {
        var auth = routes.MapGroup(RoutePrefix);

        auth.MapPost("/login", LoginAsync).AllowAnonymous().RequireRateLimiting(RateLimitPolicy);
        auth.MapPost("/accept-invitation", AcceptInvitationAsync).AllowAnonymous().RequireRateLimiting(RateLimitPolicy);
        auth.MapPost("/logout", LogoutAsync);
        auth.MapGet("/me", GetCurrentUserAsync);

        return routes;
    }

    private static async Task<IResult> LoginAsync(
        LoginRequest request,
        HttpContext http,
        ICommandHandler<LoginCommand, CurrentUserDto> handler,
        CancellationToken cancellationToken)
    {
        var user = await handler.HandleAsync(new LoginCommand(request.Email, request.Password), cancellationToken);
        await SignInAsync(http, user);

        return Results.Ok(user);
    }

    private static async Task<IResult> AcceptInvitationAsync(
        AcceptInvitationRequest request,
        HttpContext http,
        ICommandHandler<AcceptInvitationCommand, CurrentUserDto> handler,
        CancellationToken cancellationToken)
    {
        var command = new AcceptInvitationCommand(request.Token, request.DisplayName ?? string.Empty, request.Password);
        var user = await handler.HandleAsync(command, cancellationToken);
        await SignInAsync(http, user);

        return Results.Ok(user);
    }

    private static async Task<IResult> LogoutAsync(HttpContext http)
    {
        await http.SignOutAsync();

        return Results.NoContent();
    }

    private static async Task<IResult> GetCurrentUserAsync(
        IQueryHandler<GetCurrentUserQuery, CurrentUserDto> handler,
        CancellationToken cancellationToken)
    {
        return Results.Ok(await handler.HandleAsync(new GetCurrentUserQuery(), cancellationToken));
    }

    private static Task SignInAsync(HttpContext http, CurrentUserDto user)
    {
        var principal = SessionPrincipalFactory.Create(user.Id, user.Email, user.DisplayName, user.Role);

        return http.SignInAsync(principal);
    }
}
