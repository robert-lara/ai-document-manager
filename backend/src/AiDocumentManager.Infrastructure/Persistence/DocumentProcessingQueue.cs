using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Documents.ProcessDocument;
using AiDocumentManager.Domain.Documents;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Persistence;

internal sealed class DocumentProcessingQueue : IDocumentProcessingQueue
{
    private readonly AiDocumentManagerDbContext _context;

    public DocumentProcessingQueue(AiDocumentManagerDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PendingDocument>> ListPendingAsync(int take, CancellationToken cancellationToken)
    {
        return await _context.Documents
            .AsNoTracking()
            .Where(document => document.ProcessingState == DocumentProcessingState.Processing)
            .OrderBy(document => document.UploadedAtUtc)
            .Take(take)
            .Select(document => new PendingDocument(document.Id, document.OwnerId))
            .ToListAsync(cancellationToken);
    }

    public Task MarkUnreadableAsync(Guid documentId, CancellationToken cancellationToken)
    {
        return _context.Documents
            .Where(document => document.Id == documentId && document.ProcessingState == DocumentProcessingState.Processing)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(document => document.ProcessingState, DocumentProcessingState.Unreadable)
                    .SetProperty(document => document.FileWithAssistant, false),
                cancellationToken);
    }
}
