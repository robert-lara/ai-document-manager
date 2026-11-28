using AiDocumentManager.Domain.Settings;

namespace AiDocumentManager.Application.Abstractions;

public interface ISecurityPolicyRepository
{
    Task<SecurityPolicy> GetAsync(CancellationToken cancellationToken);

    Task SaveAsync(SecurityPolicy policy, CancellationToken cancellationToken);
}
