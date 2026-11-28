using DocuVault.Application.Abstractions;
using DocuVault.Domain.Exceptions;
using DocuVault.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace DocuVault.Infrastructure.Persistence.Repositories;

internal sealed class InvitationRepository : IInvitationRepository
{
    private readonly DocuVaultDbContext _context;

    public InvitationRepository(DocuVaultDbContext context)
    {
        _context = context;
    }

    public Task<Invitation?> FindByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
    {
        return _context.Invitations.FirstOrDefaultAsync(item => item.TokenHash == tokenHash, cancellationToken);
    }

    public async Task<Invitation> GetAsync(Guid invitationId, CancellationToken cancellationToken)
    {
        var invitation = await _context.Invitations.FirstOrDefaultAsync(item => item.Id == invitationId, cancellationToken);

        return invitation ?? throw new InvalidInvitationException();
    }

    public async Task<IReadOnlyList<Invitation>> ListPendingAsync(DateTime nowUtc, CancellationToken cancellationToken)
    {
        var candidates = await _context.Invitations
            .AsNoTracking()
            .Where(item => item.AcceptedAtUtc == null && item.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);

        return candidates.Where(item => item.IsUsable(nowUtc)).ToList();
    }

    public async Task AddAsync(Invitation invitation, CancellationToken cancellationToken)
    {
        _context.Invitations.Add(invitation);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Invitation invitation, CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}
