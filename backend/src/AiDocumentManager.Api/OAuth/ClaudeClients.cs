using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AiDocumentManager.Api.OAuth;

internal static class ClaudeClients
{
    public const string Claude = "https://claude.ai/oauth/mcp-oauth-client-metadata";
    public const string ClaudeCode = "https://claude.ai/oauth/claude-code-client-metadata";

    public static async Task SeedClaudeClientsAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

        foreach (var descriptor in new[] { ClaudeApps(), ClaudeCodeApp() })
        {
            var existing = await manager.FindByClientIdAsync(descriptor.ClientId!);

            if (existing is null)
            {
                await manager.CreateAsync(descriptor);
            }
            else
            {
                await manager.UpdateAsync(existing, descriptor);
            }
        }
    }

    private static OpenIddictApplicationDescriptor ClaudeApps()
    {
        var descriptor = PublicClient(Claude, "Claude", ApplicationTypes.Web);

        descriptor.RedirectUris.Add(new Uri("https://claude.ai/api/mcp/auth_callback"));

        return descriptor;
    }

    private static OpenIddictApplicationDescriptor ClaudeCodeApp()
    {
        var descriptor = PublicClient(ClaudeCode, "Claude Code", ApplicationTypes.Native);

        descriptor.RedirectUris.Add(new Uri("http://localhost/callback"));
        descriptor.RedirectUris.Add(new Uri("http://127.0.0.1/callback"));

        return descriptor;
    }

    private static OpenIddictApplicationDescriptor PublicClient(string clientId, string displayName, string applicationType)
    {
        var descriptor = new OpenIddictApplicationDescriptor
        {
            ClientId = clientId,
            DisplayName = displayName,
            ClientType = ClientTypes.Public,
            ApplicationType = applicationType
        };

        descriptor.Permissions.UnionWith(
        [
            Permissions.Endpoints.Authorization,
            Permissions.Endpoints.Token,
            Permissions.GrantTypes.AuthorizationCode,
            Permissions.GrantTypes.RefreshToken,
            Permissions.ResponseTypes.Code,
            Permissions.Prefixes.Scope + OAuthScopes.Read,
            Permissions.Prefixes.Scope + OAuthScopes.Write
        ]);
        descriptor.Requirements.Add(Requirements.Features.ProofKeyForCodeExchange);

        return descriptor;
    }
}
