using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Search;
using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Search;

internal sealed class DocumentSearch : IDocumentSearch
{
    private readonly AiDocumentManagerDbContext _context;
    private readonly ICurrentUser _user;

    public DocumentSearch(AiDocumentManagerDbContext context, ICurrentUser user)
    {
        _context = context;
        _user = user;
    }

    public async Task<IReadOnlyList<DocumentSearchHit>> SearchAsync(
        string searchText,
        int maximumResults,
        CancellationToken cancellationToken)
    {
        var terms = SearchExpressionBuilder.Terms(searchText);

        if (terms.Count == 0)
        {
            return [];
        }

        var rows = await QueryRows(SearchExpressionBuilder.Build(searchText))
            .OrderByDescending(row => row.Rank)
            .Take(maximumResults)
            .ToListAsync(cancellationToken);

        return rows.Select(row => ToHit(row, terms)).ToList();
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
                d.ExtractedText AS Snippet,
                CAST(k.[RANK] AS float) AS [Rank]
            FROM CONTAINSTABLE(Documents, (Name, ExtractedText), {expression}) AS k
            JOIN Documents d ON d.Id = k.[KEY]
            WHERE (
                d.OwnerId = {userId}
                OR {isAdmin} = 1
                OR EXISTS (
                    SELECT 1 FROM DocumentGrants g
                    WHERE g.DocumentId = d.Id AND g.UserId = {userId} AND g.CanRead = 1))
            """);
    }

    private static DocumentSearchHit ToHit(SearchHitRow row, IReadOnlyList<string> terms)
    {
        return new DocumentSearchHit(
            row.DocumentId,
            row.Name,
            Enum.Parse<DocumentKind>(row.Kind),
            row.FolderId,
            row.OwnerId,
            SnippetBuilder.Build(row.Snippet, terms));
    }
}
