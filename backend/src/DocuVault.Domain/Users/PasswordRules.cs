namespace DocuVault.Domain.Users;

public static class PasswordRules
{
    public const int MinimumLength = 12;
    public const int MaximumLength = 128;

    public static IReadOnlyList<string> FindViolations(string password)
    {
        var violations = new List<string>();

        if (password.Length < MinimumLength)
        {
            violations.Add($"A password needs at least {MinimumLength} characters.");
        }

        if (password.Length > MaximumLength)
        {
            violations.Add($"A password cannot be longer than {MaximumLength} characters.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            violations.Add("A password cannot be blank.");
        }

        return violations;
    }
}
