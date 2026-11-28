using DocuVault.Application.Abstractions;
using DocuVault.Domain.Users;

namespace DocuVault.Application.Invitations.AcceptInvitation;

public sealed class AcceptInvitationCommandValidator : IValidator<AcceptInvitationCommand>
{
    public IReadOnlyList<string> Validate(AcceptInvitationCommand request)
    {
        var violations = PasswordRules.FindViolations(request.Password).ToList();

        if (string.IsNullOrWhiteSpace(request.Token))
        {
            violations.Add("The invitation link is incomplete.");
        }

        if (request.DisplayName.Length > AppUser.MaximumDisplayNameLength)
        {
            violations.Add($"A name cannot be longer than {AppUser.MaximumDisplayNameLength} characters.");
        }

        return violations;
    }
}
