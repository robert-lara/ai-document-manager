using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AiDocumentManager.Api.OAuth;

internal static class ApprovalDecision
{
    public const string ParameterName = "decision";
    public const string ReadOnly = "read";
    public const string ReadAndChange = "change";

    public static IReadOnlySet<string> AllowedScopes(string? decision)
    {
        return decision switch
        {
            ReadOnly => new HashSet<string> { OAuthScopes.Read, Scopes.OfflineAccess },
            ReadAndChange => new HashSet<string> { OAuthScopes.Read, OAuthScopes.Write, Scopes.OfflineAccess },
            _ => new HashSet<string>()
        };
    }
}
