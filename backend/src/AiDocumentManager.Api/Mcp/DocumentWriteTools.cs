using System.ComponentModel;
using System.Text;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Documents.DeleteDocument;
using AiDocumentManager.Application.Documents.MoveDocument;
using AiDocumentManager.Application.Documents.UploadDocument;
using AiDocumentManager.Domain.Documents;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace AiDocumentManager.Api.Mcp;

[McpServerToolType]
[Authorize(Policy = McpServiceCollectionExtensions.WritePolicyName)]
internal sealed class DocumentWriteTools
{
    public const int MaximumUploadBytes = 1024 * 1024;

    private static readonly DocumentKind[] TextKinds = [DocumentKind.Markdown, DocumentKind.PlainText, DocumentKind.Json, DocumentKind.Csv];

    [McpServerTool(Name = "upload_document", ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false)]
    [Description("Save a new text document (.md, .txt, .json or .csv, up to 1 MB) for this person. It is summarised and made searchable in the background. Leave folderId empty for the top level.")]
    public static Task<UploadedDocumentDto> UploadDocumentAsync(
        ICommandHandler<UploadDocumentCommand, UploadedDocumentDto> upload,
        [Description("The file name, ending in .md, .txt, .json or .csv")] string fileName,
        [Description("The full text of the document")] string text,
        CancellationToken cancellationToken,
        [Description("The folder to save it in, or empty for the top level")] Guid? folderId = null)
    {
        return ToolErrors.ExplainAsync(async () =>
        {
            var bytes = Encoding.UTF8.GetBytes(text);

            if (!DocumentKindResolver.IsSupported(fileName) || !TextKinds.Contains(DocumentKindResolver.FromFileName(fileName)))
            {
                throw new McpException("Only .md, .txt, .json and .csv files can be saved from Claude.");
            }

            if (bytes.Length > MaximumUploadBytes)
            {
                throw new McpException("The text is larger than the 1 MB limit for documents saved from Claude.");
            }

            await using var content = new MemoryStream(bytes);

            return await upload.HandleAsync(
                new UploadDocumentCommand(fileName, bytes.Length, content, folderId, UploadPlacement.InChosenFolder),
                cancellationToken);
        });
    }

    [McpServerTool(Name = "move_document", ReadOnly = false, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Move one of this person's documents to another of their folders. Leave folderId empty to move it to the top level.")]
    public static Task<string> MoveDocumentAsync(
        ICommandHandler<MoveDocumentCommand, Unit> move,
        [Description("The documentId to move")] Guid documentId,
        CancellationToken cancellationToken,
        [Description("The destination folder id, or empty for the top level")] Guid? folderId = null)
    {
        return ToolErrors.ExplainAsync(async () =>
        {
            await move.HandleAsync(new MoveDocumentCommand(documentId, folderId), cancellationToken);

            return "The document was moved.";
        });
    }

    [McpServerTool(Name = "delete_document", ReadOnly = false, Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Permanently delete one document and its file. This cannot be undone, so always ask the person to confirm first.")]
    public static Task<string> DeleteDocumentAsync(
        ICommandHandler<DeleteDocumentCommand, Unit> delete,
        [Description("The documentId to delete")] Guid documentId,
        CancellationToken cancellationToken)
    {
        return ToolErrors.ExplainAsync(async () =>
        {
            await delete.HandleAsync(new DeleteDocumentCommand(documentId), cancellationToken);

            return "The document was deleted.";
        });
    }
}
