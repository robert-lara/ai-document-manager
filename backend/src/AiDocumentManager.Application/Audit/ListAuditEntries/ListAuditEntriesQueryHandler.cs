using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Security;

namespace AiDocumentManager.Application.Audit.ListAuditEntries;

public sealed class ListAuditEntriesQueryHandler : IQueryHandler<ListAuditEntriesQuery, IReadOnlyList<AuditEntryDto>>
{
    private readonly IAuditReader _audit;
    private readonly AccessGuard _guard;

    public ListAuditEntriesQueryHandler(IAuditReader audit, AccessGuard guard)
    {
        _audit = audit;
        _guard = guard;
    }

    public Task<IReadOnlyList<AuditEntryDto>> HandleAsync(ListAuditEntriesQuery query, CancellationToken cancellationToken)
    {
        _guard.RequireAdmin();

        var before = query.Before is { } value ? DateTime.SpecifyKind(value.ToUniversalTime(), DateTimeKind.Utc) : (DateTime?)null;

        return _audit.ListAsync(query.Take, before, cancellationToken);
    }
}
