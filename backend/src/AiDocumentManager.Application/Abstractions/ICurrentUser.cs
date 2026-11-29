using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Abstractions;

public interface ICurrentUser
{
    Guid UserId { get; }

    UserRole Role { get; }

    bool IsAdmin { get; }

    bool IsSystemAdmin { get; }

    bool IsConnectedApp { get; }
}
