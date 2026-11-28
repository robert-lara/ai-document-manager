using AiDocumentManager.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Persistence;

internal sealed class FileDeletionQueue : IFileDeletionQueue
{
    private readonly AiDocumentManagerDbContext _context;
    private readonly TimeProvider _clock;

    public FileDeletionQueue(AiDocumentManagerDbContext context, TimeProvider clock)
    {
        _context = context;
        _clock = clock;
    }

    public async Task EnqueueAsync(IReadOnlyCollection<string> storageKeys, CancellationToken cancellationToken)
    {
        var now = _clock.GetUtcNow().UtcDateTime;

        _context.PendingFileDeletions.AddRange(storageKeys.Select(key => new PendingFileDeletion { StorageKey = key, QueuedAtUtc = now }));
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PendingFileDeletion>> ListAsync(int take, CancellationToken cancellationToken)
    {
        return await _context.PendingFileDeletions.AsNoTracking().OrderBy(deletion => deletion.Id).Take(take).ToListAsync(cancellationToken);
    }

    public Task RemoveAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken)
    {
        return _context.PendingFileDeletions.Where(deletion => ids.Contains(deletion.Id)).ExecuteDeleteAsync(cancellationToken);
    }
}
