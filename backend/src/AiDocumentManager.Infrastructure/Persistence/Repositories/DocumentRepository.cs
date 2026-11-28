using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Documents;
using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Persistence.Repositories;

internal sealed class DocumentRepository : IDocumentRepository
{
    private readonly AiDocumentManagerDbContext _context;
    private readonly ICurrentUser _user;

    public DocumentRepository(AiDocumentManagerDbContext context, ICurrentUser user)
    {
        _context = context;
        _user = user;
    }

    public async Task<StoredDocument> GetAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var document = await _context.Documents.FirstOrDefaultAsync(item => item.Id == documentId, cancellationToken);

        return document ?? throw new DocumentNotFoundException(documentId);
    }

    public Task<bool> NameExistsAsync(Guid? folderId, string name, CancellationToken cancellationToken)
    {
        return _context.Documents.AnyAsync(
            item => item.FolderId == folderId && item.Name == name && item.OwnerId == _user.UserId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<DocumentFileReference>> ListFilesInFoldersAsync(
        IReadOnlyCollection<Guid> folderIds,
        CancellationToken cancellationToken)
    {
        var folderIdList = folderIds.ToList();

        return await _context.Documents
            .AsNoTracking()
            .Where(item => item.OwnerId == _user.UserId && item.FolderId != null && folderIdList.Contains(item.FolderId.Value))
            .Select(item => new DocumentFileReference(item.Id, item.Name, item.StorageKey))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(StoredDocument document, CancellationToken cancellationToken)
    {
        _context.Documents.Add(document);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(StoredDocument document, CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(Guid documentId, CancellationToken cancellationToken)
    {
        await _context.Documents.Where(item => item.Id == documentId).ExecuteDeleteAsync(cancellationToken);
    }
}
