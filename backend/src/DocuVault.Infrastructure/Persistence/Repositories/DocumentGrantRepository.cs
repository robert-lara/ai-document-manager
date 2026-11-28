using DocuVault.Application.Abstractions;
using DocuVault.Domain.Documents;
using Microsoft.EntityFrameworkCore;

namespace DocuVault.Infrastructure.Persistence.Repositories;

internal sealed class DocumentGrantRepository : IDocumentGrantRepository
{
    private readonly DocuVaultDbContext _context;

    public DocumentGrantRepository(DocuVaultDbContext context)
    {
        _context = context;
    }

    public Task<DocumentGrant?> FindAsync(Guid documentId, Guid userId, CancellationToken cancellationToken)
    {
        return _context.DocumentGrants.FirstOrDefaultAsync(
            item => item.DocumentId == documentId && item.UserId == userId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<DocumentGrant>> ListForDocumentAsync(Guid documentId, CancellationToken cancellationToken)
    {
        return await _context.DocumentGrants
            .AsNoTracking()
            .Where(item => item.DocumentId == documentId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(DocumentGrant grant, CancellationToken cancellationToken)
    {
        _context.DocumentGrants.Add(grant);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(DocumentGrant grant, CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(DocumentGrant grant, CancellationToken cancellationToken)
    {
        _context.DocumentGrants.Remove(grant);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
