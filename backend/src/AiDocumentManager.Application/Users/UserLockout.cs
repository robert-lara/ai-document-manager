namespace AiDocumentManager.Application.Users;

public static class UserLockout
{
    public static readonly DateTimeOffset DeactivatedUntil = DateTimeOffset.MaxValue;

    public static bool IsDeactivated(DateTimeOffset? lockoutEnd)
    {
        return lockoutEnd == DeactivatedUntil;
    }
}
