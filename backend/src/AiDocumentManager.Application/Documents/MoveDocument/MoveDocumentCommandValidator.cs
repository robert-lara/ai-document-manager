using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Documents.MoveDocument;

public sealed class MoveDocumentCommandValidator : IValidator<MoveDocumentCommand>
{
    public IReadOnlyList<string> Validate(MoveDocumentCommand request)
    {
        if (request.DocumentId == Guid.Empty)
        {
            return ["A document id is required."];
        }

        return [];
    }
}
