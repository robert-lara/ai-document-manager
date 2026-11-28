using DocuVault.Application.Security;

namespace DocuVault.Application.Abstractions;

public interface IDocumentAccess
{
    Task EnsureAsync(Guid documentId, DocumentPermission permission, CancellationToken cancellationToken);
}
