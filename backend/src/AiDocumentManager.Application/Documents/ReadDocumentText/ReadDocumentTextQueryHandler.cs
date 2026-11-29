using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Audit;

namespace AiDocumentManager.Application.Documents.ReadDocumentText;

public sealed class ReadDocumentTextQueryHandler : IQueryHandler<ReadDocumentTextQuery, DocumentTextDto>
{
    public const int MaximumCharacters = 100_000;

    private readonly IDocumentReader _documents;
    private readonly IAuditLog _audit;

    public ReadDocumentTextQueryHandler(IDocumentReader documents, IAuditLog audit)
    {
        _documents = documents;
        _audit = audit;
    }

    public async Task<DocumentTextDto> HandleAsync(ReadDocumentTextQuery query, CancellationToken cancellationToken)
    {
        var document = await _documents.GetTextAsync(query.DocumentId, MaximumCharacters, cancellationToken);

        await _audit.RecordAsync(AuditAction.ReadByClaude, document.Id, document.Name, cancellationToken);

        return document;
    }
}
