namespace AiDocumentManager.Domain.Users;

public sealed class Invitation
{
    private Invitation()
    {
    }

    public Guid Id { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public UserRole Role { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public Guid CreatedByUserId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime? AcceptedAtUtc { get; private set; }

    public DateTime? RevokedAtUtc { get; private set; }

    public static Invitation Create(
        string email,
        UserRole role,
        string tokenHash,
        Guid createdByUserId,
        DateTime createdAtUtc,
        TimeSpan lifetime)
    {
        return new Invitation
        {
            Id = Guid.CreateVersion7(),
            Email = EmailRules.Normalize(email),
            Role = role,
            TokenHash = tokenHash,
            CreatedByUserId = createdByUserId,
            CreatedAtUtc = createdAtUtc,
            ExpiresAtUtc = createdAtUtc + lifetime
        };
    }

    public bool IsUsable(DateTime nowUtc)
    {
        return AcceptedAtUtc is null && RevokedAtUtc is null && nowUtc < ExpiresAtUtc;
    }

    public void MarkAccepted(DateTime nowUtc)
    {
        AcceptedAtUtc = nowUtc;
    }

    public void Revoke(DateTime nowUtc)
    {
        RevokedAtUtc = nowUtc;
    }
}
