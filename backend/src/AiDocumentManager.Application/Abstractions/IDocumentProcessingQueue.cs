using AiDocumentManager.Application.Documents.ProcessDocument;

namespace AiDocumentManager.Application.Abstractions;

public interface IDocumentProcessingQueue
{
    Task<IReadOnlyList<PendingDocument>> ListPendingAsync(int take, CancellationToken cancellationToken);

    Task MarkUnreadableAsync(Guid documentId, CancellationToken cancellationToken);
}
