using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Exceptions;
using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Api.Security;

internal sealed class DocumentOwnerUser : ICurrentUser
{
    private Guid? _ownerId;

    public bool IsActing => _ownerId is not null;

    public Guid UserId => _ownerId ?? throw new AccessDeniedException();

    public UserRole Role => UserRole.User;

    public bool IsAdmin => false;

    public bool IsSystemAdmin => false;

    public bool IsConnectedApp => false;

    public void ActAs(Guid ownerId)
    {
        _ownerId = ownerId;
    }
}
