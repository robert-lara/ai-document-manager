using DocuVault.Domain.Users;

namespace DocuVault.Application.Users;

public sealed record UserDto(
    Guid Id,
    string Email,
    string DisplayName,
    UserRole Role,
    bool IsActive,
    DateTime CreatedAtUtc);
