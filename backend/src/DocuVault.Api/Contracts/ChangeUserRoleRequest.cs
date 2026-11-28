using DocuVault.Domain.Users;

namespace DocuVault.Api.Contracts;

public sealed record ChangeUserRoleRequest(UserRole Role);
