using DocuVault.Application.Abstractions;
using DocuVault.Application.Users;
using DocuVault.Domain.Exceptions;
using DocuVault.Domain.Users;

namespace DocuVault.Application.Invitations.AcceptInvitation;

public sealed class AcceptInvitationCommandHandler : ICommandHandler<AcceptInvitationCommand, CurrentUserDto>
{
    private readonly IInvitationRepository _invitations;
    private readonly IUserRepository _users;
    private readonly IInvitationTokenService _tokens;
    private readonly IPasswordHasher _hasher;
    private readonly TimeProvider _clock;

    public AcceptInvitationCommandHandler(
        IInvitationRepository invitations,
        IUserRepository users,
        IInvitationTokenService tokens,
        IPasswordHasher hasher,
        TimeProvider clock)
    {
        _invitations = invitations;
        _users = users;
        _tokens = tokens;
        _hasher = hasher;
        _clock = clock;
    }

    public async Task<CurrentUserDto> HandleAsync(AcceptInvitationCommand command, CancellationToken cancellationToken)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var invitation = await _invitations.FindByTokenHashAsync(_tokens.HashOf(command.Token), cancellationToken);

        if (invitation is null || !invitation.IsUsable(now))
        {
            throw new InvalidInvitationException();
        }

        if (await _users.EmailExistsAsync(invitation.Email, cancellationToken))
        {
            throw new DuplicateEmailException(invitation.Email);
        }

        var user = AppUser.Create(invitation.Email, command.DisplayName, _hasher.Hash(command.Password), invitation.Role, now);

        await _users.AddAsync(user, cancellationToken);
        invitation.MarkAccepted(now);
        await _invitations.UpdateAsync(invitation, cancellationToken);

        return CurrentUserDto.From(user);
    }
}
