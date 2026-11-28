using AiDocumentManager.Api.Contracts;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Settings;
using AiDocumentManager.Application.Settings.GetSecurityPolicy;
using AiDocumentManager.Application.Settings.SetSecurityPolicy;

namespace AiDocumentManager.Api.Endpoints;

internal static class SettingsEndpoints
{
    public static IEndpointRouteBuilder MapSettingsEndpoints(this IEndpointRouteBuilder routes)
    {
        var settings = routes.MapGroup("/api/settings");

        settings.MapGet("/security", GetSecurityAsync);
        settings.MapPut("/security", SetSecurityAsync);

        return routes;
    }

    private static async Task<IResult> GetSecurityAsync(
        IQueryHandler<GetSecurityPolicyQuery, SecurityPolicyDto> handler,
        CancellationToken cancellationToken)
    {
        return Results.Ok(await handler.HandleAsync(new GetSecurityPolicyQuery(), cancellationToken));
    }

    private static async Task<IResult> SetSecurityAsync(
        SetSecurityPolicyRequest request,
        ICommandHandler<SetSecurityPolicyCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new SetSecurityPolicyCommand(request.RequireTwoFactor), cancellationToken);

        return Results.NoContent();
    }
}
