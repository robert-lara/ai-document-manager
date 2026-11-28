using DocuVault.Application.Abstractions;
using DocuVault.Application.Folders;
using Microsoft.EntityFrameworkCore;

namespace DocuVault.Infrastructure.Persistence.Readers;

internal sealed class FolderReader : IFolderReader
{
    private readonly DocuVaultDbContext _context;
    private readonly ICurrentUser _user;

    public FolderReader(DocuVaultDbContext context, ICurrentUser user)
    {
        _context = context;
        _user = user;
    }

    public async Task<IReadOnlyList<FolderNodeDto>> ListAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Folders
            .AsNoTracking()
            .Where(folder => folder.OwnerId == _user.UserId)
            .Select(folder => new FolderNodeDto(folder.Id, folder.ParentFolderId, folder.Name))
            .ToListAsync(cancellationToken);
    }
}
