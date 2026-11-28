using DocuVault.Api.Contracts;
using DocuVault.Application.Abstractions;
using DocuVault.Application.Assistant;

namespace DocuVault.Api.Endpoints;

internal static class AssistantEndpoints
{
    public static IEndpointRouteBuilder MapAssistantEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/assistant/ask", AskAsync);

        return routes;
    }

    private static async Task<IResult> AskAsync(
        AskAssistantRequest request,
        IQueryHandler<AskAssistantQuery, AssistantAnswerDto> handler,
        CancellationToken cancellationToken)
    {
        var conversation = request.Messages
            .Select(message => new ChatTurn(message.Role, message.Content))
            .ToList();

        var answer = await handler.HandleAsync(new AskAssistantQuery(conversation), cancellationToken);

        return Results.Ok(answer);
    }
}
