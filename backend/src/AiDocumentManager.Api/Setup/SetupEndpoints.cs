using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Setup;
using AiDocumentManager.Application.Setup.GetSetupStatus;

namespace AiDocumentManager.Api.Setup;

internal static class SetupEndpoints
{
    public static IEndpointRouteBuilder MapSetupEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/setup/status", GetStatusAsync).AllowAnonymous();

        return routes;
    }

    private static async Task<IResult> GetStatusAsync(
        IQueryHandler<GetSetupStatusQuery, SetupStatusDto> handler,
        CancellationToken cancellationToken)
    {
        return Results.Ok(await handler.HandleAsync(new GetSetupStatusQuery(), cancellationToken));
    }
}
