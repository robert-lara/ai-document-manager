using DocuVault.Application.Abstractions;
using DocuVault.Application.Search;
using DocuVault.Domain.Documents;
using DocuVault.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DocuVault.Infrastructure.Search;

internal sealed class DocumentSearch : IDocumentSearch
{
    private readonly DocuVaultDbContext _context;
    private readonly ICurrentUser _user;

    public DocumentSearch(DocuVaultDbContext context, ICurrentUser user)
    {
        _context = context;
        _user = user;
    }

    public async Task<IReadOnlyList<DocumentSearchHit>> SearchAsync(
        string searchText,
        int maximumResults,
        CancellationToken cancellationToken)
    {
        var expression = SearchExpressionBuilder.Build(searchText);

        if (expression.Length == 0)
        {
            return [];
        }

        var rows = await QueryRows(expression)
            .OrderBy(row => row.Rank)
            .Take(maximumResults)
            .ToListAsync(cancellationToken);

        return rows.Select(ToHit).ToList();
    }

    private IQueryable<SearchHitRow> QueryRows(string expression)
    {
        var userId = _user.UserId;
        var isAdmin = _user.IsAdmin ? 1 : 0;

        return _context.Database.SqlQuery<SearchHitRow>($"""
            SELECT
                d.Id AS DocumentId,
                d.Name AS Name,
                d.Kind AS Kind,
                d.FolderId AS FolderId,
                d.OwnerId AS OwnerId,
                snippet(DocumentSearchIndex, -1, {SnippetMarkers.Start}, {SnippetMarkers.End}, {SnippetMarkers.Ellipsis}, {SnippetMarkers.TokenCount}) AS Snippet,
                DocumentSearchIndex.rank AS Rank
            FROM DocumentSearchIndex
            JOIN Documents d ON d.Id = DocumentSearchIndex.DocumentId
            WHERE DocumentSearchIndex MATCH {expression}
              AND (
                d.OwnerId = {userId}
                OR {isAdmin} = 1
                OR EXISTS (
                    SELECT 1 FROM DocumentGrants g
                    WHERE g.DocumentId = d.Id AND g.UserId = {userId} AND g.CanRead = 1))
            """);
    }

    private static DocumentSearchHit ToHit(SearchHitRow row)
    {
        return new DocumentSearchHit(
            row.DocumentId,
            row.Name,
            Enum.Parse<DocumentKind>(row.Kind),
            row.FolderId,
            row.OwnerId,
            row.Snippet);
    }
}
