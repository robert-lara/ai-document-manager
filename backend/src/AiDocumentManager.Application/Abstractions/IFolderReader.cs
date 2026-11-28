using AiDocumentManager.Application.Folders;

namespace AiDocumentManager.Application.Abstractions;

public interface IFolderReader
{
    Task<IReadOnlyList<FolderNodeDto>> ListAllAsync(CancellationToken cancellationToken);
}
