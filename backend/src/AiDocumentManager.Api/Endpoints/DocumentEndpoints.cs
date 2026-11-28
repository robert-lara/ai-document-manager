using AiDocumentManager.Api.Contracts;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Documents;
using AiDocumentManager.Application.Documents.DeleteDocument;
using AiDocumentManager.Application.Documents.DownloadDocument;
using AiDocumentManager.Application.Documents.ListAllDocuments;
using AiDocumentManager.Application.Documents.ListDocumentGrants;
using AiDocumentManager.Application.Documents.ListSharedDocuments;
using AiDocumentManager.Application.Documents.SetDocumentGrant;
using AiDocumentManager.Application.Documents.MoveDocument;
using AiDocumentManager.Application.Documents.UploadDocument;
using AiDocumentManager.Application.Paging;
using AiDocumentManager.Application.Search;
using Microsoft.AspNetCore.Mvc;

namespace AiDocumentManager.Api.Endpoints;

internal static class DocumentEndpoints
{
    private const string RoutePrefix = "/api/documents";

    public static IEndpointRouteBuilder MapDocumentEndpoints(this IEndpointRouteBuilder routes)
    {
        var documents = routes.MapGroup(RoutePrefix);

        documents.MapGet("/search", SearchAsync);
        documents.MapGet("/shared", ListSharedAsync);
        documents.MapGet("/all", ListAllAsync);
        documents.MapGet("/{documentId:guid}/grants", ListGrantsAsync);
        documents.MapPut("/{documentId:guid}/grants/{userId:guid}", SetGrantAsync);
        documents.MapGet("/{documentId:guid}/content", DownloadAsync);
        documents.MapPost("/", UploadAsync).DisableAntiforgery();
        documents.MapPut("/{documentId:guid}/folder", MoveAsync);
        documents.MapDelete("/{documentId:guid}", DeleteAsync);

        return routes;
    }

    private static async Task<IResult> SearchAsync(
        string? text,
        IQueryHandler<SearchDocumentsQuery, IReadOnlyList<SearchResultDto>> handler,
        CancellationToken cancellationToken)
    {
        var results = await handler.HandleAsync(new SearchDocumentsQuery(text ?? string.Empty), cancellationToken);

        return Results.Ok(results);
    }

    private static async Task<IResult> ListSharedAsync(
        string? after,
        string? before,
        int? pageSize,
        IQueryHandler<ListSharedDocumentsQuery, PagedList<SharedDocumentDto>> handler,
        CancellationToken cancellationToken)
    {
        var query = new ListSharedDocumentsQuery(PageRequests.From(after, before, pageSize));

        return Results.Ok(await handler.HandleAsync(query, cancellationToken));
    }

    private static async Task<IResult> ListAllAsync(
        string? after,
        string? before,
        int? pageSize,
        IQueryHandler<ListAllDocumentsQuery, PagedList<AdminDocumentDto>> handler,
        CancellationToken cancellationToken)
    {
        var query = new ListAllDocumentsQuery(PageRequests.From(after, before, pageSize));

        return Results.Ok(await handler.HandleAsync(query, cancellationToken));
    }

    private static async Task<IResult> ListGrantsAsync(
        Guid documentId,
        IQueryHandler<ListDocumentGrantsQuery, IReadOnlyList<DocumentGrantDto>> handler,
        CancellationToken cancellationToken)
    {
        return Results.Ok(await handler.HandleAsync(new ListDocumentGrantsQuery(documentId), cancellationToken));
    }

    private static async Task<IResult> SetGrantAsync(
        Guid documentId,
        Guid userId,
        SetDocumentGrantRequest request,
        ICommandHandler<SetDocumentGrantCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        var command = new SetDocumentGrantCommand(documentId, userId, request.CanView, request.CanRead, request.CanDelete);
        await handler.HandleAsync(command, cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> DownloadAsync(
        Guid documentId,
        IQueryHandler<DownloadDocumentQuery, DocumentDownloadDto> handler,
        CancellationToken cancellationToken)
    {
        var download = await handler.HandleAsync(new DownloadDocumentQuery(documentId), cancellationToken);

        return Results.File(download.Content, download.MediaType, download.FileName, enableRangeProcessing: true);
    }

    private static async Task<IResult> UploadAsync(
        [FromForm] IFormFile file,
        [FromForm] Guid? folderId,
        [FromForm] UploadPlacement? placement,
        ICommandHandler<UploadDocumentCommand, UploadedDocumentDto> handler,
        CancellationToken cancellationToken)
    {
        await using var content = file.OpenReadStream();
        var command = new UploadDocumentCommand(
            Path.GetFileName(file.FileName),
            file.Length,
            content,
            folderId,
            placement ?? UploadPlacement.InChosenFolder);
        var uploaded = await handler.HandleAsync(command, cancellationToken);

        return Results.Created($"{RoutePrefix}/{uploaded.DocumentId}", uploaded);
    }

    private static async Task<IResult> MoveAsync(
        Guid documentId,
        MoveDocumentRequest request,
        ICommandHandler<MoveDocumentCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new MoveDocumentCommand(documentId, request.FolderId), cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> DeleteAsync(
        Guid documentId,
        ICommandHandler<DeleteDocumentCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new DeleteDocumentCommand(documentId), cancellationToken);

        return Results.NoContent();
    }
}
