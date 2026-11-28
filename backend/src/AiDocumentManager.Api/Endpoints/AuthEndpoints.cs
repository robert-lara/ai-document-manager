using AiDocumentManager.Api.Contracts;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Exceptions;
using AiDocumentManager.Application.Invitations.AcceptInvitation;
using AiDocumentManager.Application.Users;
using AiDocumentManager.Application.Users.ForgotPassword;
using AiDocumentManager.Application.Users.GetCurrentUser;
using AiDocumentManager.Application.Users.ResetPassword;
using AiDocumentManager.Application.Users.TwoFactor;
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
        auth.MapPost("/login-2fa", LoginTwoFactorAsync).AllowAnonymous().RequireRateLimiting(RateLimitPolicy);
        auth.MapPost("/forgot-password", ForgotPasswordAsync).AllowAnonymous().RequireRateLimiting(RateLimitPolicy);
        auth.MapPost("/reset-password", ResetPasswordAsync).AllowAnonymous().RequireRateLimiting(RateLimitPolicy);
        auth.MapPost("/logout", LogoutAsync);
        auth.MapGet("/me", GetCurrentUserAsync);

        return routes;
    }

    private static async Task<IResult> LoginAsync(
        LoginRequest request,
        SignInManager<AppUser> signInManager,
        UserManager<AppUser> userManager,
        IUserDirectory directory,
        TwoFactorRequirement requirement,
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

        if (result.RequiresTwoFactor)
        {
            return Results.Accepted(value: new { requiresTwoFactor = true });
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

        return Results.Ok(CurrentUserDto.From(summary, await requirement.MustSetUpAsync(summary.TwoFactorEnabled, cancellationToken)));
    }

    private static async Task<IResult> LoginTwoFactorAsync(
        TwoFactorLoginRequest request,
        SignInManager<AppUser> signInManager,
        IUserDirectory directory,
        TwoFactorRequirement requirement,
        CancellationToken cancellationToken)
    {
        var user = await signInManager.GetTwoFactorAuthenticationUserAsync() ?? throw new TwoFactorSignInExpiredException();
        var result = string.IsNullOrWhiteSpace(request.RecoveryCode)
            ? await signInManager.TwoFactorAuthenticatorSignInAsync(TwoFactorCodes.Normalize(request.Code ?? string.Empty), isPersistent: false, rememberClient: false)
            : await signInManager.TwoFactorRecoveryCodeSignInAsync(TwoFactorCodes.NormalizeRecoveryCode(request.RecoveryCode));

        if (result.IsLockedOut)
        {
            throw new AccountLockedException();
        }

        if (!result.Succeeded)
        {
            throw new InvalidTwoFactorCodeException();
        }

        var summary = await directory.FindAsync(user.Id, cancellationToken) ?? throw new InvalidCredentialsException();

        return Results.Ok(CurrentUserDto.From(summary, await requirement.MustSetUpAsync(summary.TwoFactorEnabled, cancellationToken)));
    }

    private static async Task<IResult> ForgotPasswordAsync(
        ForgotPasswordRequest request,
        ICommandHandler<ForgotPasswordCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new ForgotPasswordCommand(request.Email ?? string.Empty), cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> ResetPasswordAsync(
        ResetPasswordRequest request,
        ICommandHandler<ResetPasswordCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        var command = new ResetPasswordCommand(request.Email ?? string.Empty, request.Token ?? string.Empty, request.NewPassword ?? string.Empty);

        await handler.HandleAsync(command, cancellationToken);

        return Results.NoContent();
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
