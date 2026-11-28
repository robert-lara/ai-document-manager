using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Documents.DownloadDocument;

public sealed class DownloadDocumentQueryValidator : IValidator<DownloadDocumentQuery>
{
    public IReadOnlyList<string> Validate(DownloadDocumentQuery request)
    {
        if (request.DocumentId == Guid.Empty)
        {
            return ["A document id is required."];
        }

        return [];
    }
}
