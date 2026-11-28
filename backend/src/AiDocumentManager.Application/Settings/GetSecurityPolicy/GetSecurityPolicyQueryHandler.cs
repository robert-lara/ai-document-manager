using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Security;

namespace AiDocumentManager.Application.Settings.GetSecurityPolicy;

public sealed class GetSecurityPolicyQueryHandler : IQueryHandler<GetSecurityPolicyQuery, SecurityPolicyDto>
{
    private readonly ISecurityPolicyRepository _policies;
    private readonly AccessGuard _guard;

    public GetSecurityPolicyQueryHandler(ISecurityPolicyRepository policies, AccessGuard guard)
    {
        _policies = policies;
        _guard = guard;
    }

    public async Task<SecurityPolicyDto> HandleAsync(GetSecurityPolicyQuery query, CancellationToken cancellationToken)
    {
        _guard.RequireAdmin();

        return new SecurityPolicyDto((await _policies.GetAsync(cancellationToken)).RequireTwoFactor);
    }
}
