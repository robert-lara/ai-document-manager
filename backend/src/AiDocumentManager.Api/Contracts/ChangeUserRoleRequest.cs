using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Api.Contracts;

public sealed record ChangeUserRoleRequest(UserRole Role);
