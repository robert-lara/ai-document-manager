using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Security;
using AiDocumentManager.Domain.Exceptions;
using AiDocumentManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Security;

internal sealed class DocumentAccess : IDocumentAccess
{
    private readonly AiDocumentManagerDbContext _context;
    private readonly ICurrentUser _user;

    public DocumentAccess(AiDocumentManagerDbContext context, ICurrentUser user)
    {
        _context = context;
        _user = user;
    }

    public async Task EnsureAsync(Guid documentId, DocumentPermission permission, CancellationToken cancellationToken)
    {
        var ownerId = await _context.Documents
            .AsNoTracking()
            .Where(document => document.Id == documentId)
            .Select(document => (Guid?)document.OwnerId)
            .FirstOrDefaultAsync(cancellationToken);

        if (ownerId is null)
        {
            throw new DocumentNotFoundException(documentId);
        }

        if (ownerId == _user.UserId)
        {
            return;
        }

        var grant = await _context.DocumentGrants
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.DocumentId == documentId && item.UserId == _user.UserId, cancellationToken);

        if (grant is null && !_user.IsAdmin)
        {
            throw new DocumentNotFoundException(documentId);
        }

        var allowed = permission switch
        {
            DocumentPermission.View => _user.IsAdmin || grant is { CanView: true },
            DocumentPermission.Read => _user.IsAdmin || grant is { CanRead: true },
            DocumentPermission.Delete => grant is { CanDelete: true },
            _ => false
        };

        if (!allowed)
        {
            throw new AccessDeniedException();
        }
    }
}
