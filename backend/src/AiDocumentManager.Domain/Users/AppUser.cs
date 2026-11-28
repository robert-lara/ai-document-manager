using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Domain.Users;

public sealed class AppUser : IdentityUser<Guid>
{
    public const int MaximumDisplayNameLength = 100;

    public string DisplayName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public static AppUser Create(string email, string displayName, DateTime createdAtUtc)
    {
        var normalizedEmail = EmailRules.Normalize(email);

        return new AppUser
        {
            Id = Guid.CreateVersion7(),
            UserName = normalizedEmail,
            Email = normalizedEmail,
            DisplayName = ShortenDisplayName(displayName, normalizedEmail),
            CreatedAtUtc = createdAtUtc
        };
    }

    private static string ShortenDisplayName(string displayName, string email)
    {
        var name = string.IsNullOrWhiteSpace(displayName) ? email : displayName.Trim();

        return name.Length <= MaximumDisplayNameLength ? name : name[..MaximumDisplayNameLength];
    }
}
