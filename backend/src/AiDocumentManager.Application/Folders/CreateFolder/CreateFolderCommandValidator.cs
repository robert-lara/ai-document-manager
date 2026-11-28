using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Application.Folders.CreateFolder;

public sealed class CreateFolderCommandValidator : IValidator<CreateFolderCommand>
{
    public IReadOnlyList<string> Validate(CreateFolderCommand request)
    {
        return ItemNameRules.FindViolations(request.Name);
    }
}
