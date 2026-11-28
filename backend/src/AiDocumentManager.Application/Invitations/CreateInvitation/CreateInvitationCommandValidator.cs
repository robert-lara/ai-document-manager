using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Invitations.CreateInvitation;

public sealed class CreateInvitationCommandValidator : IValidator<CreateInvitationCommand>
{
    public IReadOnlyList<string> Validate(CreateInvitationCommand request)
    {
        var violations = EmailRules.FindViolations(request.Email).ToList();

        if (!Enum.IsDefined(request.Role))
        {
            violations.Add("The role is not valid.");
        }

        return violations;
    }
}
