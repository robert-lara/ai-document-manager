using AiDocumentManager.Domain.Exceptions;

namespace AiDocumentManager.Domain.Documents;

public static class ItemNameRules
{
    public const int MaximumLength = 255;

    private const string ForbiddenCharacters = "/\\";

    public static IReadOnlyList<string> FindViolations(string name)
    {
        var trimmed = name.Trim();
        var violations = new List<string>();

        if (trimmed.Length == 0)
        {
            violations.Add("A name is required.");
        }

        if (trimmed.Length > MaximumLength)
        {
            violations.Add($"A name cannot be longer than {MaximumLength} characters.");
        }

        if (trimmed.Any(IsForbidden))
        {
            violations.Add("A name cannot contain slashes or control characters.");
        }

        return violations;
    }

    public static string Normalize(string name)
    {
        var violations = FindViolations(name);

        if (violations.Count > 0)
        {
            throw new InvalidItemNameException(violations);
        }

        return name.Trim();
    }

    private static bool IsForbidden(char character)
    {
        return char.IsControl(character) || ForbiddenCharacters.Contains(character);
    }
}
