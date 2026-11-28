using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Users;

public sealed record CurrentUserDto(Guid Id, string Email, string DisplayName, UserRole Role)
{
    public static CurrentUserDto From(UserSummary user)
    {
        return new CurrentUserDto(user.Id, user.Email, user.DisplayName, user.Role);
    }
}
