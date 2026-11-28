using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Documents.ListAllDocuments;

public sealed class ListAllDocumentsQueryValidator : IValidator<ListAllDocumentsQuery>
{
    public IReadOnlyList<string> Validate(ListAllDocumentsQuery request)
    {
        return request.Page.Validate();
    }
}
