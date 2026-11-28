namespace AiDocumentManager.Domain.Settings;

public sealed class SecurityPolicy
{
    public const int SingletonId = 1;

    private SecurityPolicy()
    {
    }

    public int Id { get; private set; }

    public bool RequireTwoFactor { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    public Guid? UpdatedByUserId { get; private set; }

    public static SecurityPolicy CreateDefault()
    {
        return new SecurityPolicy { Id = SingletonId };
    }

    public void SetRequireTwoFactor(bool requireTwoFactor, Guid updatedByUserId, DateTime nowUtc)
    {
        RequireTwoFactor = requireTwoFactor;
        UpdatedByUserId = updatedByUserId;
        UpdatedAtUtc = nowUtc;
    }
}
