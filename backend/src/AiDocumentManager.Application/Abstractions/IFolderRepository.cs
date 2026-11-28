using AiDocumentManager.Domain.Folders;

namespace AiDocumentManager.Application.Abstractions;

public interface IFolderRepository
{
    Task<Folder> GetAsync(Guid folderId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Folder>> ListAllAsync(CancellationToken cancellationToken);

    Task<bool> ExistsAsync(Guid folderId, CancellationToken cancellationToken);

    Task<bool> NameExistsAsync(Guid? parentFolderId, string name, CancellationToken cancellationToken);

    Task AddAsync(Folder folder, CancellationToken cancellationToken);

    Task UpdateAsync(Folder folder, CancellationToken cancellationToken);

    Task RemoveAsync(Guid folderId, CancellationToken cancellationToken);
}
