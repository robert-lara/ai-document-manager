using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Documents.DeleteDocument;

public sealed class DeleteDocumentCommandValidator : IValidator<DeleteDocumentCommand>
{
    public IReadOnlyList<string> Validate(DeleteDocumentCommand request)
    {
        if (request.DocumentId == Guid.Empty)
        {
            return ["A document id is required."];
        }

        return [];
    }
}
