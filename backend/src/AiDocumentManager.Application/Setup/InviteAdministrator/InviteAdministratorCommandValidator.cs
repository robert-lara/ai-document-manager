using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Setup.InviteAdministrator;

public sealed class InviteAdministratorCommandValidator : IValidator<InviteAdministratorCommand>
{
    public IReadOnlyList<string> Validate(InviteAdministratorCommand request)
    {
        return EmailRules.FindViolations(request.Email);
    }
}
