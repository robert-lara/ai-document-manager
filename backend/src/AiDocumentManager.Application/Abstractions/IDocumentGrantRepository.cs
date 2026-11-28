using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Application.Abstractions;

public interface IDocumentGrantRepository
{
    Task<DocumentGrant?> FindAsync(Guid documentId, Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DocumentGrant>> ListForDocumentAsync(Guid documentId, CancellationToken cancellationToken);

    Task AddAsync(DocumentGrant grant, CancellationToken cancellationToken);

    Task UpdateAsync(DocumentGrant grant, CancellationToken cancellationToken);

    Task RemoveAsync(DocumentGrant grant, CancellationToken cancellationToken);
}
