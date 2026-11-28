using DocuVault.Application.Abstractions;
using DocuVault.Domain.Documents;

namespace DocuVault.Application.Folders.CreateFolder;

public sealed class CreateFolderCommandValidator : IValidator<CreateFolderCommand>
{
    public IReadOnlyList<string> Validate(CreateFolderCommand request)
    {
        return ItemNameRules.FindViolations(request.Name);
    }
}
