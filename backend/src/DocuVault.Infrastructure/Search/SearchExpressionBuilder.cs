using System.Text.RegularExpressions;

namespace DocuVault.Infrastructure.Search;

internal static partial class SearchExpressionBuilder
{
    private const int MaximumTermCount = 20;

    public static string Build(string searchText)
    {
        var terms = NonWordPattern()
            .Split(searchText)
            .Where(term => term.Length > 0)
            .Take(MaximumTermCount)
            .Select(term => $"\"{term}\"*");

        return string.Join(' ', terms);
    }

    [GeneratedRegex(@"[^\p{L}\p{N}]+")]
    private static partial Regex NonWordPattern();
}
