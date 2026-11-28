using DocuVault.Application.Abstractions;

namespace DocuVault.Application.Documents.DeleteDocument;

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
