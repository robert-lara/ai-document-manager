using System.ComponentModel;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Documents;
using AiDocumentManager.Application.Documents.ReadDocumentText;
using AiDocumentManager.Application.Folders;
using AiDocumentManager.Application.Folders.GetFolderContents;
using AiDocumentManager.Application.Paging;
using AiDocumentManager.Application.Search;
using AiDocumentManager.Infrastructure.Search;
using ModelContextProtocol.Server;

namespace AiDocumentManager.Api.Mcp;

[McpServerToolType]
internal sealed class DocumentReadTools
{
    private const string NoTextYet =
        "This document has no readable text. It may still be processing, or it may be a file whose text cannot be read, such as a scanned image.";

    [McpServerTool(Name = "search_documents", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Full-text search across the documents this person can read. Every keyword must appear in a match. Returns up to 50 matches with a short snippet and the folder path.")]
    public static Task<List<SearchResultDto>> SearchDocumentsAsync(
        IQueryHandler<SearchDocumentsQuery, IReadOnlyList<SearchResultDto>> search,
        [Description("Keywords to look for, for example: lease renewal deadline")] string keywords,
        CancellationToken cancellationToken)
    {
        return ToolErrors.ExplainAsync(async () =>
        {
            var results = await search.HandleAsync(new SearchDocumentsQuery(keywords), cancellationToken);

            return results.Select(result => result with { Snippet = AsBold(result.Snippet) }).ToList();
        });
    }

    [McpServerTool(Name = "list_folder", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("List the subfolders and documents in one of this person's folders, 50 documents at a time. Leave folderId empty for the top level. Pass nextCursor from the result to get the next page.")]
    public static Task<FolderContentsDto> ListFolderAsync(
        IQueryHandler<GetFolderContentsQuery, FolderContentsDto> contents,
        CancellationToken cancellationToken,
        [Description("The folder id, or empty for the top level")] Guid? folderId = null,
        [Description("The nextCursor from the previous page, or empty for the first page")] string? cursor = null)
    {
        var page = new PageRequest(string.IsNullOrWhiteSpace(cursor) ? null : cursor, null, PageRequest.DefaultPageSize);

        return ToolErrors.ExplainAsync(() => contents.HandleAsync(new GetFolderContentsQuery(folderId, page), cancellationToken));
    }

    [McpServerTool(Name = "read_document", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Read the text of one document. Very long documents are cut off after 100,000 characters.")]
    public static Task<string> ReadDocumentAsync(
        IQueryHandler<ReadDocumentTextQuery, DocumentTextDto> read,
        [Description("The documentId from search_documents or list_folder")] Guid documentId,
        CancellationToken cancellationToken)
    {
        return ToolErrors.ExplainAsync(async () =>
        {
            var document = await read.HandleAsync(new ReadDocumentTextQuery(documentId), cancellationToken);

            return string.IsNullOrWhiteSpace(document.Text) ? NoTextYet : document.Text;
        });
    }

    private static string AsBold(string snippet)
    {
        return snippet.Replace(SnippetMarkers.Start, "**").Replace(SnippetMarkers.End, "**");
    }
}
