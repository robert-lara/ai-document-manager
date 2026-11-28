using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Security;

namespace AiDocumentManager.Application.Invitations.ListInvitations;

public sealed class ListInvitationsQueryHandler : IQueryHandler<ListInvitationsQuery, IReadOnlyList<InvitationDto>>
{
    private readonly IInvitationRepository _invitations;
    private readonly AccessGuard _guard;
    private readonly TimeProvider _clock;

    public ListInvitationsQueryHandler(IInvitationRepository invitations, AccessGuard guard, TimeProvider clock)
    {
        _invitations = invitations;
        _guard = guard;
        _clock = clock;
    }

    public async Task<IReadOnlyList<InvitationDto>> HandleAsync(
        ListInvitationsQuery query,
        CancellationToken cancellationToken)
    {
        _guard.RequireAdmin();

        var pending = await _invitations.ListPendingAsync(_clock.GetUtcNow().UtcDateTime, cancellationToken);

        return pending
            .OrderByDescending(invitation => invitation.CreatedAtUtc)
            .Select(invitation => new InvitationDto(
                invitation.Id,
                invitation.Email,
                invitation.Role,
                invitation.CreatedAtUtc,
                invitation.ExpiresAtUtc))
            .ToList();
    }
}
