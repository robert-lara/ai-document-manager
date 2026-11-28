using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Invitations;
using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Setup.InviteAdministrator;

public sealed class InviteAdministratorCommandHandler : ICommandHandler<InviteAdministratorCommand, Unit>
{
    private static readonly Guid SystemSender = Guid.Empty;

    private readonly IUserDirectory _directory;
    private readonly IInvitationRepository _invitations;
    private readonly IInvitationTokenService _tokens;
    private readonly IInvitationEmailSender _sender;
    private readonly TimeProvider _clock;

    public InviteAdministratorCommandHandler(
        IUserDirectory directory,
        IInvitationRepository invitations,
        IInvitationTokenService tokens,
        IInvitationEmailSender sender,
        TimeProvider clock)
    {
        _directory = directory;
        _invitations = invitations;
        _tokens = tokens;
        _sender = sender;
        _clock = clock;
    }

    public async Task<Unit> HandleAsync(InviteAdministratorCommand command, CancellationToken cancellationToken)
    {
        if (await _directory.AnyAsync(cancellationToken))
        {
            return Unit.Value;
        }

        var now = _clock.GetUtcNow().UtcDateTime;
        var email = EmailRules.Normalize(command.Email);

        foreach (var pending in (await _invitations.ListPendingAsync(now, cancellationToken)).Where(item => item.Email == email))
        {
            var invitation = await _invitations.GetAsync(pending.Id, cancellationToken);

            invitation.Revoke(now);
            await _invitations.UpdateAsync(invitation, cancellationToken);
        }

        var generated = _tokens.Generate();
        var created = Invitation.Create(email, UserRole.SystemAdmin, generated.Hash, SystemSender, now, InvitationRules.Lifetime);

        await _invitations.AddAsync(created, cancellationToken);
        await _sender.SendAsync(created.Email, generated.Token, created.ExpiresAtUtc, cancellationToken);

        return Unit.Value;
    }
}
