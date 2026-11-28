using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Folders;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Persistence.Readers;

internal sealed class FolderReader : IFolderReader
{
    private readonly AiDocumentManagerDbContext _context;
    private readonly ICurrentUser _user;

    public FolderReader(AiDocumentManagerDbContext context, ICurrentUser user)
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
