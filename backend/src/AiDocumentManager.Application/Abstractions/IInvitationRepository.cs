using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Abstractions;

public interface IInvitationRepository
{
    Task<Invitation?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

    Task<Invitation> GetAsync(Guid invitationId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Invitation>> ListPendingAsync(DateTime nowUtc, CancellationToken cancellationToken);

    Task AddAsync(Invitation invitation, CancellationToken cancellationToken);

    Task UpdateAsync(Invitation invitation, CancellationToken cancellationToken);
}
