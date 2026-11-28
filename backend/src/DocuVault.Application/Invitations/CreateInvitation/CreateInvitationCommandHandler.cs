using DocuVault.Application.Abstractions;
using DocuVault.Application.Security;
using DocuVault.Domain.Exceptions;
using DocuVault.Domain.Users;

namespace DocuVault.Application.Invitations.CreateInvitation;

public sealed class CreateInvitationCommandHandler : ICommandHandler<CreateInvitationCommand, InvitationCreatedDto>
{
    private readonly IInvitationRepository _invitations;
    private readonly IUserRepository _users;
    private readonly IInvitationTokenService _tokens;
    private readonly IInvitationEmailSender _emailSender;
    private readonly ICurrentUser _currentUser;
    private readonly AccessGuard _guard;
    private readonly TimeProvider _clock;

    public CreateInvitationCommandHandler(
        IInvitationRepository invitations,
        IUserRepository users,
        IInvitationTokenService tokens,
        IInvitationEmailSender emailSender,
        ICurrentUser currentUser,
        AccessGuard guard,
        TimeProvider clock)
    {
        _invitations = invitations;
        _users = users;
        _tokens = tokens;
        _emailSender = emailSender;
        _currentUser = currentUser;
        _guard = guard;
        _clock = clock;
    }

    public async Task<InvitationCreatedDto> HandleAsync(
        CreateInvitationCommand command,
        CancellationToken cancellationToken)
    {
        _guard.RequireAdmin();

        if (command.Role != UserRole.User && !_currentUser.IsSystemAdmin)
        {
            throw new AccessDeniedException();
        }

        var email = EmailRules.Normalize(command.Email);

        if (await _users.EmailExistsAsync(email, cancellationToken))
        {
            throw new DuplicateEmailException(email);
        }

        var generated = _tokens.Generate();
        var invitation = Invitation.Create(
            email,
            command.Role,
            generated.Hash,
            _currentUser.UserId,
            _clock.GetUtcNow().UtcDateTime,
            InvitationRules.Lifetime);

        await _invitations.AddAsync(invitation, cancellationToken);

        var emailSent = await _emailSender.SendAsync(invitation.Email, generated.Token, invitation.ExpiresAtUtc, cancellationToken);

        return new InvitationCreatedDto(invitation.Id, invitation.Email, invitation.Role, generated.Token, invitation.ExpiresAtUtc, emailSent);
    }
}
