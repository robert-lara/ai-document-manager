using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Folders.DeleteFolder;

public sealed class DeleteFolderCommandValidator : IValidator<DeleteFolderCommand>
{
    public IReadOnlyList<string> Validate(DeleteFolderCommand request)
    {
        if (request.FolderId == Guid.Empty)
        {
            return ["A folder id is required."];
        }

        return [];
    }
}
