using AiDocumentManager.Api.Contracts;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Exceptions;
using AiDocumentManager.Application.Invitations.AcceptInvitation;
using AiDocumentManager.Application.Users;
using AiDocumentManager.Application.Users.GetCurrentUser;
using AiDocumentManager.Domain.Exceptions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Api.Endpoints;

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
        SignInManager<AppUser> signInManager,
        UserManager<AppUser> userManager,
        IUserDirectory directory,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
        {
            throw new RequestValidationException(["Enter your email and password."]);
        }

        var result = await signInManager.PasswordSignInAsync(
            EmailRules.Normalize(request.Email),
            request.Password,
            isPersistent: false,
            lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            throw new AccountLockedException();
        }

        if (result.IsNotAllowed)
        {
            throw new EmailNotVerifiedException();
        }

        if (!result.Succeeded)
        {
            throw new InvalidCredentialsException();
        }

        var user = await userManager.FindByNameAsync(EmailRules.Normalize(request.Email)) ?? throw new InvalidCredentialsException();
        var summary = await directory.FindAsync(user.Id, cancellationToken) ?? throw new InvalidCredentialsException();

        return Results.Ok(CurrentUserDto.From(summary));
    }

    private static async Task<IResult> AcceptInvitationAsync(
        AcceptInvitationRequest request,
        SignInManager<AppUser> signInManager,
        UserManager<AppUser> userManager,
        ICommandHandler<AcceptInvitationCommand, CurrentUserDto> handler,
        CancellationToken cancellationToken)
    {
        var command = new AcceptInvitationCommand(request.Token, request.DisplayName ?? string.Empty, request.Password);
        var dto = await handler.HandleAsync(command, cancellationToken);
        var user = await userManager.FindByIdAsync(dto.Id.ToString()) ?? throw new UserNotFoundException(dto.Id);

        await signInManager.SignInAsync(user, isPersistent: false);

        return Results.Ok(dto);
    }

    private static async Task<IResult> LogoutAsync(SignInManager<AppUser> signInManager)
    {
        await signInManager.SignOutAsync();

        return Results.NoContent();
    }

    private static async Task<IResult> GetCurrentUserAsync(
        IQueryHandler<GetCurrentUserQuery, CurrentUserDto> handler,
        CancellationToken cancellationToken)
    {
        return Results.Ok(await handler.HandleAsync(new GetCurrentUserQuery(), cancellationToken));
    }
}
