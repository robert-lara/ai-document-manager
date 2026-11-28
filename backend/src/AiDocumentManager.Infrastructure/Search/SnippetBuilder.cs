using System.Text;
using System.Text.RegularExpressions;

namespace AiDocumentManager.Infrastructure.Search;

internal static partial class SnippetBuilder
{
    private const int LeadingTokenCount = 8;
    public const int WindowBeforeInCharacters = 120;
    public const int WindowLengthInCharacters = 480;

    public static string Build(string text, IReadOnlyList<string> terms)
    {
        var matchIndex = FirstMatchIndex(text, terms);
        var windowStart = matchIndex < 0 ? 0 : Math.Max(0, matchIndex - WindowBeforeInCharacters);
        var windowEnd = Math.Min(text.Length, windowStart + WindowLengthInCharacters);

        return FromWindow(text[windowStart..windowEnd], windowStart > 0, windowEnd < text.Length, terms);
    }

    public static string FromWindow(string window, bool hasTextBefore, bool hasTextAfter, IReadOnlyList<string> terms)
    {
        var tokens = WordPattern().Matches(window).ToList();

        if (hasTextBefore && tokens.Count > 0)
        {
            tokens.RemoveAt(0);
        }

        if (hasTextAfter && tokens.Count > 0)
        {
            tokens.RemoveAt(tokens.Count - 1);
        }

        if (tokens.Count == 0)
        {
            return string.Empty;
        }

        var first = tokens.FindIndex(token => IsMatch(token.Value, terms));
        var start = first < 0 ? 0 : Math.Max(0, first - LeadingTokenCount);
        var end = Math.Min(tokens.Count, start + SnippetMarkers.TokenCount);

        return Assemble(window, tokens, start, end, terms, hasTextBefore || start > 0, hasTextAfter || end < tokens.Count);
    }

    private static string Assemble(
        string window,
        List<Match> tokens,
        int start,
        int end,
        IReadOnlyList<string> terms,
        bool leadingEllipsis,
        bool trailingEllipsis)
    {
        var builder = new StringBuilder();
        var position = tokens[start].Index;

        if (leadingEllipsis)
        {
            builder.Append(SnippetMarkers.Ellipsis);
        }

        for (var index = start; index < end; index++)
        {
            var token = tokens[index];
            builder.Append(window, position, token.Index - position);
            builder.Append(IsMatch(token.Value, terms) ? SnippetMarkers.Start + token.Value + SnippetMarkers.End : token.Value);
            position = token.Index + token.Length;
        }

        if (trailingEllipsis)
        {
            builder.Append(SnippetMarkers.Ellipsis);
        }

        return builder.ToString();
    }

    private static int FirstMatchIndex(string text, IReadOnlyList<string> terms)
    {
        var best = -1;

        foreach (var term in terms)
        {
            var from = 0;

            while (from < text.Length)
            {
                var index = text.IndexOf(term, from, StringComparison.OrdinalIgnoreCase);

                if (index < 0)
                {
                    break;
                }

                if (index == 0 || !char.IsLetterOrDigit(text[index - 1]))
                {
                    best = best < 0 ? index : Math.Min(best, index);
                    break;
                }

                from = index + 1;
            }
        }

        return best;
    }

    private static bool IsMatch(string token, IReadOnlyList<string> terms)
    {
        return terms.Any(term => token.StartsWith(term, StringComparison.OrdinalIgnoreCase));
    }

    [GeneratedRegex(@"[\p{L}\p{N}]+")]
    private static partial Regex WordPattern();
}
