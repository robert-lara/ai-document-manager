using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Documents.ReadDocumentText;

public sealed class ReadDocumentTextQueryValidator : IValidator<ReadDocumentTextQuery>
{
    public IReadOnlyList<string> Validate(ReadDocumentTextQuery request)
    {
        if (request.DocumentId == Guid.Empty)
        {
            return ["A document id is required."];
        }

        return [];
    }
}
