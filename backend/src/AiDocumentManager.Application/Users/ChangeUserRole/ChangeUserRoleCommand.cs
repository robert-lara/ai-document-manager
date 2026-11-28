using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Users.ChangeUserRole;

public sealed record ChangeUserRoleCommand(Guid UserId, UserRole Role);
