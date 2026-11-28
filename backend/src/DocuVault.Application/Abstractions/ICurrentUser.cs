using DocuVault.Domain.Users;

namespace DocuVault.Application.Abstractions;

public interface ICurrentUser
{
    Guid UserId { get; }

    UserRole Role { get; }

    bool IsAdmin { get; }

    bool IsSystemAdmin { get; }
}
