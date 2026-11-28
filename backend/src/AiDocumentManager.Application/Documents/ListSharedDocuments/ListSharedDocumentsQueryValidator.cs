using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Documents.ListSharedDocuments;

public sealed class ListSharedDocumentsQueryValidator : IValidator<ListSharedDocumentsQuery>
{
    public IReadOnlyList<string> Validate(ListSharedDocumentsQuery request)
    {
        return request.Page.Validate();
    }
}
