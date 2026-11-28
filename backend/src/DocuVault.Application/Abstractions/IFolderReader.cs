using DocuVault.Application.Folders;

namespace DocuVault.Application.Abstractions;

public interface IFolderReader
{
    Task<IReadOnlyList<FolderNodeDto>> ListAllAsync(CancellationToken cancellationToken);
}
