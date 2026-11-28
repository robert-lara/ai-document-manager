namespace DocuVault.Domain.Users;

public sealed class AppUser
{
    public const int MaximumDisplayNameLength = 100;

    private AppUser()
    {
    }

    public Guid Id { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public string DisplayName { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public UserRole Role { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public bool IsAdmin => Role >= UserRole.Admin;

    public static AppUser Create(
        string email,
        string displayName,
        string passwordHash,
        UserRole role,
        DateTime createdAtUtc)
    {
        return new AppUser
        {
            Id = Guid.CreateVersion7(),
            Email = EmailRules.Normalize(email),
            DisplayName = ShortenDisplayName(displayName, email),
            PasswordHash = passwordHash,
            Role = role,
            IsActive = true,
            CreatedAtUtc = createdAtUtc
        };
    }

    public void ChangeRole(UserRole role)
    {
        Role = role;
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
    }

    public void ReplacePasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
    }

    private static string ShortenDisplayName(string displayName, string email)
    {
        var name = string.IsNullOrWhiteSpace(displayName) ? email.Trim() : displayName.Trim();

        return name.Length <= MaximumDisplayNameLength ? name : name[..MaximumDisplayNameLength];
    }
}
