using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Audit;
using AiDocumentManager.Application.Audit.ListAuditEntries;

namespace AiDocumentManager.Api.Endpoints;

internal static class AuditEndpoints
{
    private const int DefaultTake = 50;

    public static IEndpointRouteBuilder MapAuditEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/audit", ListAsync);

        return routes;
    }

    private static async Task<IResult> ListAsync(
        int? take,
        DateTime? before,
        IQueryHandler<ListAuditEntriesQuery, IReadOnlyList<AuditEntryDto>> handler,
        CancellationToken cancellationToken)
    {
        return Results.Ok(await handler.HandleAsync(new ListAuditEntriesQuery(take ?? DefaultTake, before), cancellationToken));
    }
}
