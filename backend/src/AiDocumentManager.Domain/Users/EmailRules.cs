using System.Text.RegularExpressions;

namespace AiDocumentManager.Domain.Users;

public static partial class EmailRules
{
    public const int MaximumLength = 254;

    public static IReadOnlyList<string> FindViolations(string email)
    {
        var trimmed = email.Trim();

        if (trimmed.Length == 0)
        {
            return ["An email address is required."];
        }

        if (trimmed.Length > MaximumLength || !AddressPattern().IsMatch(trimmed))
        {
            return ["The email address is not valid."];
        }

        return [];
    }

    public static string Normalize(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex AddressPattern();
}
