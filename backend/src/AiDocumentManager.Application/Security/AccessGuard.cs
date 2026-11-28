using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Exceptions;

namespace AiDocumentManager.Application.Security;

public sealed class AccessGuard
{
    private readonly ICurrentUser _currentUser;

    public AccessGuard(ICurrentUser currentUser)
    {
        _currentUser = currentUser;
    }

    public void RequireAdmin()
    {
        if (!_currentUser.IsAdmin)
        {
            throw new AccessDeniedException();
        }
    }

    public void RequireSystemAdmin()
    {
        if (!_currentUser.IsSystemAdmin)
        {
            throw new AccessDeniedException();
        }
    }
}
