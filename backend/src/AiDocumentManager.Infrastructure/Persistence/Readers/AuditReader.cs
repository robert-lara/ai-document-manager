using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Audit;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Persistence.Readers;

internal sealed class AuditReader : IAuditReader
{
    private const string UnknownUser = "(unknown)";

    private readonly AiDocumentManagerDbContext _context;

    public AuditReader(AiDocumentManagerDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AuditEntryDto>> ListAsync(int take, DateTime? beforeUtc, CancellationToken cancellationToken)
    {
        return await (
                from entry in _context.AuditEntries.AsNoTracking()
                where beforeUtc == null || entry.OccurredAtUtc < beforeUtc
                join user in _context.Users.AsNoTracking() on entry.UserId equals user.Id into users
                from user in users.DefaultIfEmpty()
                orderby entry.OccurredAtUtc descending, entry.Id descending
                select new AuditEntryDto(
                    entry.Id,
                    entry.OccurredAtUtc,
                    user == null ? UnknownUser : user.Email!,
                    user == null ? UnknownUser : user.DisplayName,
                    entry.Action,
                    entry.DocumentId,
                    entry.DocumentName))
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}
