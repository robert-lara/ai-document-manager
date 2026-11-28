using AiDocumentManager.Api.Contracts;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Users.TwoFactor;
using AiDocumentManager.Application.Users.TwoFactor.DisableTwoFactor;
using AiDocumentManager.Application.Users.TwoFactor.EnableTwoFactor;
using AiDocumentManager.Application.Users.TwoFactor.GetTwoFactorStatus;
using AiDocumentManager.Application.Users.TwoFactor.RegenerateRecoveryCodes;
using AiDocumentManager.Application.Users.TwoFactor.StartTwoFactorSetup;
using AiDocumentManager.Domain.Exceptions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Api.Endpoints;

internal static class AccountEndpoints
{
    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder routes)
    {
        var twoFactor = routes.MapGroup("/api/account/two-factor");

        twoFactor.MapGet("/", GetStatusAsync);
        twoFactor.MapPost("/setup", StartSetupAsync);
        twoFactor.MapPost("/enable", EnableAsync);
        twoFactor.MapPost("/disable", DisableAsync);
        twoFactor.MapPost("/recovery-codes", RegenerateRecoveryCodesAsync);

        return routes;
    }

    private static async Task<IResult> GetStatusAsync(
        IQueryHandler<GetTwoFactorStatusQuery, TwoFactorStatusDto> handler,
        CancellationToken cancellationToken)
    {
        return Results.Ok(await handler.HandleAsync(new GetTwoFactorStatusQuery(), cancellationToken));
    }

    private static async Task<IResult> StartSetupAsync(
        ICommandHandler<StartTwoFactorSetupCommand, TwoFactorSetupDto> handler,
        SignInManager<AppUser> signInManager,
        ICurrentUser currentUser,
        CancellationToken cancellationToken)
    {
        var setup = await handler.HandleAsync(new StartTwoFactorSetupCommand(), cancellationToken);
        await RefreshSessionAsync(signInManager, currentUser);

        return Results.Ok(setup);
    }

    private static async Task<IResult> EnableAsync(
        EnableTwoFactorRequest request,
        ICommandHandler<EnableTwoFactorCommand, RecoveryCodesDto> handler,
        SignInManager<AppUser> signInManager,
        ICurrentUser currentUser,
        CancellationToken cancellationToken)
    {
        var codes = await handler.HandleAsync(new EnableTwoFactorCommand(request.Code ?? string.Empty), cancellationToken);
        await RefreshSessionAsync(signInManager, currentUser);

        return Results.Ok(codes);
    }

    private static async Task<IResult> DisableAsync(
        ICommandHandler<DisableTwoFactorCommand, Unit> handler,
        SignInManager<AppUser> signInManager,
        ICurrentUser currentUser,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new DisableTwoFactorCommand(), cancellationToken);
        await RefreshSessionAsync(signInManager, currentUser);

        return Results.NoContent();
    }

    private static async Task<IResult> RegenerateRecoveryCodesAsync(
        ICommandHandler<RegenerateRecoveryCodesCommand, RecoveryCodesDto> handler,
        CancellationToken cancellationToken)
    {
        return Results.Ok(await handler.HandleAsync(new RegenerateRecoveryCodesCommand(), cancellationToken));
    }

    private static async Task RefreshSessionAsync(SignInManager<AppUser> signInManager, ICurrentUser currentUser)
    {
        var user = await signInManager.UserManager.FindByIdAsync(currentUser.UserId.ToString())
            ?? throw new UserNotFoundException(currentUser.UserId);

        await signInManager.RefreshSignInAsync(user);
    }
}
