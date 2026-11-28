using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Folders.GetFolderContents;

public sealed class GetFolderContentsQueryValidator : IValidator<GetFolderContentsQuery>
{
    public IReadOnlyList<string> Validate(GetFolderContentsQuery request)
    {
        return request.Page.Validate();
    }
}
