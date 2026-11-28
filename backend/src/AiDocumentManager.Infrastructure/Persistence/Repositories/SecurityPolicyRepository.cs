using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Settings;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Persistence.Repositories;

internal sealed class SecurityPolicyRepository : ISecurityPolicyRepository
{
    private readonly AiDocumentManagerDbContext _context;

    public SecurityPolicyRepository(AiDocumentManagerDbContext context)
    {
        _context = context;
    }

    public async Task<SecurityPolicy> GetAsync(CancellationToken cancellationToken)
    {
        var stored = await _context.SecurityPolicies.FirstOrDefaultAsync(policy => policy.Id == SecurityPolicy.SingletonId, cancellationToken);

        return stored ?? SecurityPolicy.CreateDefault();
    }

    public async Task SaveAsync(SecurityPolicy policy, CancellationToken cancellationToken)
    {
        if (_context.Entry(policy).State == EntityState.Detached)
        {
            _context.SecurityPolicies.Add(policy);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
