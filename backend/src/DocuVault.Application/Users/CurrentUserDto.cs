using DocuVault.Domain.Users;

namespace DocuVault.Application.Users;

public sealed record CurrentUserDto(Guid Id, string Email, string DisplayName, UserRole Role)
{
    public static CurrentUserDto From(AppUser user)
    {
        return new CurrentUserDto(user.Id, user.Email, user.DisplayName, user.Role);
    }
}
