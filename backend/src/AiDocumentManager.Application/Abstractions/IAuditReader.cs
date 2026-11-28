using AiDocumentManager.Application.Audit;

namespace AiDocumentManager.Application.Abstractions;

public interface IAuditReader
{
    Task<IReadOnlyList<AuditEntryDto>> ListAsync(int take, DateTime? beforeUtc, CancellationToken cancellationToken);
}
