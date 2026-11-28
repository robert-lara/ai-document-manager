using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Folders.MoveFolder;

public sealed class MoveFolderCommandValidator : IValidator<MoveFolderCommand>
{
    public IReadOnlyList<string> Validate(MoveFolderCommand request)
    {
        if (request.FolderId == Guid.Empty)
        {
            return ["A folder id is required."];
        }

        return [];
    }
}
