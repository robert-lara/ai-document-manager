using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Users;

public sealed record CurrentUserDto(Guid Id, string Email, string DisplayName, UserRole Role, bool MustSetUpTwoFactor)
{
    public static CurrentUserDto From(UserSummary user, bool mustSetUpTwoFactor)
    {
        return new CurrentUserDto(user.Id, user.Email, user.DisplayName, user.Role, mustSetUpTwoFactor);
    }
}
