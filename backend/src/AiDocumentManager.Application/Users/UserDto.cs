using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Users;

public sealed record UserDto(
    Guid Id,
    string Email,
    string DisplayName,
    UserRole Role,
    bool IsActive,
    bool TwoFactorEnabled,
    DateTime CreatedAtUtc);
