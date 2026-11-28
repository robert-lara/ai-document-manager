using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Users.TwoFactor;

public sealed class TwoFactorRequirement
{
    private readonly ISecurityPolicyRepository _policies;

    public TwoFactorRequirement(ISecurityPolicyRepository policies)
    {
        _policies = policies;
    }

    public async Task<bool> IsRequiredAsync(CancellationToken cancellationToken)
    {
        return (await _policies.GetAsync(cancellationToken)).RequireTwoFactor;
    }

    public async Task<bool> MustSetUpAsync(bool twoFactorEnabled, CancellationToken cancellationToken)
    {
        return !twoFactorEnabled && await IsRequiredAsync(cancellationToken);
    }
}
