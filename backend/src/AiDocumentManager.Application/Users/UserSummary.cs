using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Users;

public sealed record UserSummary(
    Guid Id,
    string Email,
    string DisplayName,
    UserRole Role,
    bool IsActive,
    bool TwoFactorEnabled,
    DateTime CreatedAtUtc);
