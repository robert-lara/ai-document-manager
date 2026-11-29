using AiDocumentManager.Api.Contracts;
using AiDocumentManager.Api.OAuth;
using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Api.Endpoints;

internal static class ConnectedAppEndpoints
{
    public static IEndpointRouteBuilder MapConnectedAppEndpoints(this IEndpointRouteBuilder routes)
    {
        var apps = routes.MapGroup("/api/account/connected-apps");

        apps.MapGet("/", ListAsync);
        apps.MapGet("/app-name", GetAppNameAsync);
        apps.MapDelete("/{authorizationId}", DisconnectAsync);

        return routes;
    }

    private static async Task<IResult> ListAsync(
        ConnectedAppDirectory directory,
        ICurrentUser currentUser,
        CancellationToken cancellationToken)
    {
        return Results.Ok(await directory.ListAsync(currentUser.UserId, cancellationToken));
    }

    private static async Task<IResult> GetAppNameAsync(
        string? clientId,
        ConnectedAppDirectory directory,
        CancellationToken cancellationToken)
    {
        var name = string.IsNullOrWhiteSpace(clientId) ? null : await directory.FindAppNameAsync(clientId, cancellationToken);

        return name is null ? Results.NotFound() : Results.Ok(new AppNameResponse(name));
    }

    private static async Task<IResult> DisconnectAsync(
        string authorizationId,
        ConnectedAppDirectory directory,
        ICurrentUser currentUser,
        CancellationToken cancellationToken)
    {
        return await directory.DisconnectAsync(currentUser.UserId, authorizationId, cancellationToken)
            ? Results.NoContent()
            : Results.NotFound();
    }
}
