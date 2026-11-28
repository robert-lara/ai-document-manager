using DocuVault.Application.Abstractions;

namespace DocuVault.Application.Documents.MoveDocument;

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
