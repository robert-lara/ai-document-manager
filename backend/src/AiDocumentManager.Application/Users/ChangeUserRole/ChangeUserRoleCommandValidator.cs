using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Users.ChangeUserRole;

public sealed class ChangeUserRoleCommandValidator : IValidator<ChangeUserRoleCommand>
{
    public IReadOnlyList<string> Validate(ChangeUserRoleCommand request)
    {
        return Enum.IsDefined(request.Role) ? [] : ["The role is not valid."];
    }
}
