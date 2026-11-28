using AiDocumentManager.Api.Contracts;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Folders;
using AiDocumentManager.Application.Folders.CreateFolder;
using AiDocumentManager.Application.Folders.DeleteFolder;
using AiDocumentManager.Application.Folders.GetFolderContents;
using AiDocumentManager.Application.Folders.GetFolderTree;
using AiDocumentManager.Application.Folders.MoveFolder;

namespace AiDocumentManager.Api.Endpoints;

internal static class FolderEndpoints
{
    private const string RoutePrefix = "/api/folders";

    public static IEndpointRouteBuilder MapFolderEndpoints(this IEndpointRouteBuilder routes)
    {
        var folders = routes.MapGroup(RoutePrefix);

        folders.MapGet("/tree", GetTreeAsync);
        folders.MapGet("/contents", GetContentsAsync);
        folders.MapPost("/", CreateAsync);
        folders.MapPut("/{folderId:guid}/parent", MoveAsync);
        folders.MapDelete("/{folderId:guid}", DeleteAsync);

        return routes;
    }

    private static async Task<IResult> GetTreeAsync(
        IQueryHandler<GetFolderTreeQuery, IReadOnlyList<FolderNodeDto>> handler,
        CancellationToken cancellationToken)
    {
        var tree = await handler.HandleAsync(new GetFolderTreeQuery(), cancellationToken);

        return Results.Ok(tree);
    }

    private static async Task<IResult> GetContentsAsync(
        Guid? folderId,
        string? after,
        string? before,
        int? pageSize,
        IQueryHandler<GetFolderContentsQuery, FolderContentsDto> handler,
        CancellationToken cancellationToken)
    {
        var query = new GetFolderContentsQuery(folderId, PageRequests.From(after, before, pageSize));
        var contents = await handler.HandleAsync(query, cancellationToken);

        return Results.Ok(contents);
    }

    private static async Task<IResult> CreateAsync(
        CreateFolderRequest request,
        ICommandHandler<CreateFolderCommand, Guid> handler,
        CancellationToken cancellationToken)
    {
        var command = new CreateFolderCommand(request.Name, request.ParentFolderId);
        var folderId = await handler.HandleAsync(command, cancellationToken);

        return Results.Created($"{RoutePrefix}/{folderId}", new IdResponse(folderId));
    }

    private static async Task<IResult> MoveAsync(
        Guid folderId,
        MoveFolderRequest request,
        ICommandHandler<MoveFolderCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new MoveFolderCommand(folderId, request.ParentFolderId), cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> DeleteAsync(
        Guid folderId,
        ICommandHandler<DeleteFolderCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new DeleteFolderCommand(folderId), cancellationToken);

        return Results.NoContent();
    }
}
