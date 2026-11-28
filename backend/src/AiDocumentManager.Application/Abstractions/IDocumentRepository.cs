using AiDocumentManager.Application.Documents;
using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Application.Abstractions;

public interface IDocumentRepository
{
    Task<StoredDocument> GetAsync(Guid documentId, CancellationToken cancellationToken);

    Task<bool> NameExistsAsync(Guid? folderId, string name, CancellationToken cancellationToken);

    Task<IReadOnlyList<DocumentFileReference>> ListFilesInFoldersAsync(IReadOnlyCollection<Guid> folderIds, CancellationToken cancellationToken);

    Task AddAsync(StoredDocument document, CancellationToken cancellationToken);

    Task UpdateAsync(StoredDocument document, CancellationToken cancellationToken);

    Task RemoveAsync(Guid documentId, CancellationToken cancellationToken);
}
