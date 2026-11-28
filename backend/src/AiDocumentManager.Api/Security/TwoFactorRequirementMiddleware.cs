using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Users;
using AiDocumentManager.Application.Users.GetCurrentUser;
using Microsoft.AspNetCore.Mvc;

namespace AiDocumentManager.Api.Security;

internal sealed class TwoFactorRequirementMiddleware
{
    private static readonly string[] AllowedPrefixes = ["/api/auth", "/api/account/two-factor", "/api/setup/status"];

    private readonly RequestDelegate _next;

    public TwoFactorRequirementMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IQueryHandler<GetCurrentUserQuery, CurrentUserDto> currentUser)
    {
        if (IsGuarded(context) && (await currentUser.HandleAsync(new GetCurrentUserQuery(), context.RequestAborted)).MustSetUpTwoFactor)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "TwoFactorSetupRequired",
                Detail = "Your organization requires two-factor sign-in. Set it up on the Security page to continue."
            });

            return;
        }

        await _next(context);
    }

    private static bool IsGuarded(HttpContext context)
    {
        var path = context.Request.Path;

        return context.User.Identity?.IsAuthenticated == true
            && path.StartsWithSegments("/api")
            && !AllowedPrefixes.Any(prefix => path.StartsWithSegments(prefix));
    }
}
