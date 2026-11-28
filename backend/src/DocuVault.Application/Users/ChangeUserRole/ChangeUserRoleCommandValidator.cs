using DocuVault.Application.Abstractions;
using DocuVault.Domain.Users;

namespace DocuVault.Application.Users.ChangeUserRole;

public sealed class ChangeUserRoleCommandValidator : IValidator<ChangeUserRoleCommand>
{
    public IReadOnlyList<string> Validate(ChangeUserRoleCommand request)
    {
        return Enum.IsDefined(request.Role) ? [] : ["The role is not valid."];
    }
}
