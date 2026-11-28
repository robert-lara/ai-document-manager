using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Exceptions;

namespace AiDocumentManager.Application.Placement;

public sealed class PlacementGuard
{
    private readonly IFolderRepository _folders;
    private readonly IDocumentRepository _documents;

    public PlacementGuard(IFolderRepository folders, IDocumentRepository documents)
    {
        _folders = folders;
        _documents = documents;
    }

    public async Task EnsureFolderExistsAsync(Guid? folderId, CancellationToken cancellationToken)
    {
        if (folderId is not Guid id)
        {
            return;
        }

        if (!await _folders.ExistsAsync(id, cancellationToken))
        {
            throw new FolderNotFoundException(id);
        }
    }

    public async Task EnsureFolderNameIsAvailableAsync(
        Guid? parentFolderId,
        string name,
        CancellationToken cancellationToken)
    {
        if (await _folders.NameExistsAsync(parentFolderId, name, cancellationToken))
        {
            throw new DuplicateItemNameException(name);
        }
    }

    public async Task EnsureDocumentNameIsAvailableAsync(
        Guid? folderId,
        string name,
        CancellationToken cancellationToken)
    {
        if (await _documents.NameExistsAsync(folderId, name, cancellationToken))
        {
            throw new DuplicateItemNameException(name);
        }
    }
}
