using DocuVault.Application.Abstractions;
using DocuVault.Domain.Users;

namespace DocuVault.Application.Invitations.CreateInvitation;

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
