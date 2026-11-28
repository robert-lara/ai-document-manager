using DocuVault.Application.Abstractions;
using DocuVault.Domain.Exceptions;
using DocuVault.Domain.Folders;
using Microsoft.EntityFrameworkCore;

namespace DocuVault.Infrastructure.Persistence.Repositories;

internal sealed class FolderRepository : IFolderRepository
{
    private readonly DocuVaultDbContext _context;
    private readonly ICurrentUser _user;

    public FolderRepository(DocuVaultDbContext context, ICurrentUser user)
    {
        _context = context;
        _user = user;
    }

    public async Task<Folder> GetAsync(Guid folderId, CancellationToken cancellationToken)
    {
        var folder = await _context.Folders.FirstOrDefaultAsync(item => item.Id == folderId && item.OwnerId == _user.UserId, cancellationToken);

        return folder ?? throw new FolderNotFoundException(folderId);
    }

    public async Task<IReadOnlyList<Folder>> ListAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Folders.AsNoTracking().Where(item => item.OwnerId == _user.UserId).ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(Guid folderId, CancellationToken cancellationToken)
    {
        return _context.Folders.AnyAsync(item => item.Id == folderId && item.OwnerId == _user.UserId, cancellationToken);
    }

    public Task<bool> NameExistsAsync(Guid? parentFolderId, string name, CancellationToken cancellationToken)
    {
        return _context.Folders.AnyAsync(
            item => item.ParentFolderId == parentFolderId && item.Name == name && item.OwnerId == _user.UserId,
            cancellationToken);
    }

    public async Task AddAsync(Folder folder, CancellationToken cancellationToken)
    {
        _context.Folders.Add(folder);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Folder folder, CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(Guid folderId, CancellationToken cancellationToken)
    {
        await _context.Folders.Where(item => item.Id == folderId && item.OwnerId == _user.UserId).ExecuteDeleteAsync(cancellationToken);
    }
}
