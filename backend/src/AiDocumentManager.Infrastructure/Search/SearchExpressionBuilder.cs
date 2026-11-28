using System.Text.RegularExpressions;

namespace AiDocumentManager.Infrastructure.Search;

internal static partial class SearchExpressionBuilder
{
    private const int MaximumTermCount = 20;

    public static IReadOnlyList<string> Terms(string searchText)
    {
        return NonWordPattern()
            .Split(searchText)
            .Where(term => term.Length > 0)
            .Take(MaximumTermCount)
            .ToList();
    }

    public static string Build(string searchText)
    {
        return string.Join(" AND ", Terms(searchText).Select(term => $"\"{term}*\""));
    }

    [GeneratedRegex(@"[^\p{L}\p{N}]+")]
    private static partial Regex NonWordPattern();
}
