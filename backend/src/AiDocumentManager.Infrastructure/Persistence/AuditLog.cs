using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Documents;
using AiDocumentManager.Domain.Audit;

namespace AiDocumentManager.Infrastructure.Persistence;

internal sealed class AuditLog : IAuditLog
{
    private readonly AiDocumentManagerDbContext _context;
    private readonly ICurrentUser _user;
    private readonly TimeProvider _clock;

    public AuditLog(AiDocumentManagerDbContext context, ICurrentUser user, TimeProvider clock)
    {
        _context = context;
        _user = user;
        _clock = clock;
    }

    public async Task RecordAsync(AuditAction action, Guid documentId, string documentName, CancellationToken cancellationToken)
    {
        _context.AuditEntries.Add(AuditEntry.Create(_user.UserId, ActionFor(action), documentId, documentName, _clock.GetUtcNow().UtcDateTime));
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RecordManyAsync(
        AuditAction action,
        IReadOnlyCollection<DocumentFileReference> documents,
        CancellationToken cancellationToken)
    {
        var now = _clock.GetUtcNow().UtcDateTime;

        _context.AuditEntries.AddRange(documents.Select(document => AuditEntry.Create(_user.UserId, ActionFor(action), document.Id, document.Name, now)));
        await _context.SaveChangesAsync(cancellationToken);
    }

    private AuditAction ActionFor(AuditAction action)
    {
        return _user.IsConnectedApp ? AuditActionRules.ThroughClaude(action) : action;
    }
}
