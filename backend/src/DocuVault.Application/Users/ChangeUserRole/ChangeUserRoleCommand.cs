using DocuVault.Domain.Users;

namespace DocuVault.Application.Users.ChangeUserRole;

public sealed record ChangeUserRoleCommand(Guid UserId, UserRole Role);
