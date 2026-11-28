using DocuVault.Domain.Users;

namespace DocuVault.Infrastructure.Security;

public sealed class BootstrapOptions
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public bool IsConfigured =>
        EmailRules.FindViolations(Email).Count == 0 && PasswordRules.FindViolations(Password).Count == 0;
}
