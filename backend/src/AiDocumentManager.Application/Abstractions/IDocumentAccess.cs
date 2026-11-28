using AiDocumentManager.Application.Security;

namespace AiDocumentManager.Application.Abstractions;

public interface IDocumentAccess
{
    Task EnsureAsync(Guid documentId, DocumentPermission permission, CancellationToken cancellationToken);
}
