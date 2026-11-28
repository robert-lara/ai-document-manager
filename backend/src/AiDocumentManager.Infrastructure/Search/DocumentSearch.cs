using System.Data;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Search;
using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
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

        var rows = await QueryRows(SearchExpressionBuilder.Build(searchText), terms, maximumResults).ToListAsync(cancellationToken);

        return rows.OrderByDescending(row => row.Rank).Select(row => ToHit(row, terms)).ToList();
    }

    private IQueryable<SearchHitRow> QueryRows(string expression, IReadOnlyList<string> terms, int maximumResults)
    {
        var termParameters = terms
            .Select((term, index) => new SqlParameter($"@term{index}", SqlDbType.NVarChar, -1) { Value = $"%[^0-9a-z]{term}%" })
            .ToList();
        var firstMatches = string.Join(", ", termParameters.Select(parameter => $"(NULLIF(PATINDEX({parameter.ParameterName}, N' ' + d.ExtractedText), 0))"));
        var parameters = new List<SqlParameter>
        {
            new("@expression", SqlDbType.NVarChar, 4000) { Value = expression },
            new("@userId", SqlDbType.UniqueIdentifier) { Value = _user.UserId },
            new("@isAdmin", SqlDbType.Bit) { Value = _user.IsAdmin },
            new("@take", SqlDbType.Int) { Value = maximumResults },
            new("@before", SqlDbType.Int) { Value = SnippetBuilder.WindowBeforeInCharacters },
            new("@length", SqlDbType.Int) { Value = SnippetBuilder.WindowLengthInCharacters }
        };

        parameters.AddRange(termParameters);

        return _context.Database.SqlQueryRaw<SearchHitRow>(
            $"""
            WITH hits AS (
                SELECT TOP (@take) d.Id, CAST(k.[RANK] AS float) AS [Rank]
                FROM CONTAINSTABLE(Documents, (Name, ExtractedText), @expression) AS k
                JOIN Documents d ON d.Id = k.[KEY]
                WHERE (
                    d.OwnerId = @userId
                    OR @isAdmin = 1
                    OR EXISTS (
                        SELECT 1 FROM DocumentGrants g
                        WHERE g.DocumentId = d.Id AND g.UserId = @userId AND g.CanRead = 1))
                ORDER BY k.[RANK] DESC)
            SELECT
                d.Id AS DocumentId,
                d.Name AS Name,
                d.Kind AS Kind,
                d.FolderId AS FolderId,
                d.OwnerId AS OwnerId,
                SUBSTRING(d.ExtractedText, w.Start, @length) AS Snippet,
                CAST(IIF(w.Start > 1, 1, 0) AS bit) AS HasTextBefore,
                CAST(IIF(DATALENGTH(d.ExtractedText) / 2 >= w.Start + @length, 1, 0) AS bit) AS HasTextAfter,
                h.[Rank] AS [Rank]
            FROM hits h
            JOIN Documents d ON d.Id = h.Id
            CROSS APPLY (SELECT MIN(v.Position) AS FirstMatch FROM (VALUES {firstMatches}) AS v(Position)) AS m
            CROSS APPLY (SELECT IIF(m.FirstMatch IS NULL OR m.FirstMatch <= @before, 1, m.FirstMatch - @before) AS Start) AS w
            """,
            parameters.ToArray());
    }

    private static DocumentSearchHit ToHit(SearchHitRow row, IReadOnlyList<string> terms)
    {
        return new DocumentSearchHit(
            row.DocumentId,
            row.Name,
            Enum.Parse<DocumentKind>(row.Kind),
            row.FolderId,
            row.OwnerId,
            SnippetBuilder.FromWindow(row.Snippet, row.HasTextBefore, row.HasTextAfter, terms));
    }
}
