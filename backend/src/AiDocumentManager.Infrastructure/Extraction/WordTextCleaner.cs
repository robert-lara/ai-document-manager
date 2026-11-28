using System.Text.RegularExpressions;

namespace AiDocumentManager.Infrastructure.Extraction;

internal static partial class WordTextCleaner
{
    public static string Clean(string rawText)
    {
        var withoutFieldCodes = FieldInstructionPattern().Replace(rawText, string.Empty);
        var withLineBreaks = withoutFieldCodes
            .Replace('\r', '\n')
            .Replace('\u000B', '\n')
            .Replace('\u0007', '\t');

        return ControlCharacterPattern().Replace(withLineBreaks, string.Empty);
    }

    [GeneratedRegex(@"\u0013[^\u0014\u0015]*\u0014")]
    private static partial Regex FieldInstructionPattern();

    [GeneratedRegex(@"[\u0000-\u0008\u000C-\u001F]")]
    private static partial Regex ControlCharacterPattern();
}
