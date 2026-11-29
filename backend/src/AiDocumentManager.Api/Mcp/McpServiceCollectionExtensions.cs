using AiDocumentManager.Api.OAuth;
using ModelContextProtocol.AspNetCore.Authentication;
using ModelContextProtocol.Authentication;
using OpenIddict.Abstractions;
using OpenIddict.Validation.AspNetCore;

namespace AiDocumentManager.Api.Mcp;

internal static class McpServiceCollectionExtensions
{
    public const string PolicyName = "mcp";

    private const string ServerName = "AI Document Manager";

    public static IServiceCollection AddAiDocumentManagerMcp(this IServiceCollection services, string publicUrl)
    {
        services.AddAuthentication().AddMcp(options =>
        {
            options.ForwardAuthenticate = OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme;
            options.ResourceMetadata = new ProtectedResourceMetadata
            {
                ResourceName = ServerName,
                ScopesSupported = [OAuthScopes.Read, OAuthScopes.Write]
            };
            options.Events.OnResourceMetadataRequest = context =>
            {
                var issuer = IssuerFor(publicUrl, context.HttpContext.Request);

                context.ResourceMetadata!.Resource = new Uri(issuer, OAuthServiceCollectionExtensions.McpPath).AbsoluteUri;
                context.ResourceMetadata.AuthorizationServers = [issuer.AbsoluteUri];

                return Task.CompletedTask;
            };
        });

        services.AddAuthorizationBuilder().AddPolicy(PolicyName, policy => policy
            .AddAuthenticationSchemes(McpAuthenticationDefaults.AuthenticationScheme)
            .RequireAuthenticatedUser()
            .RequireAssertion(context => context.User.HasScope(OAuthScopes.Read)));

        services.AddMcpServer(options => options.ServerInfo = new() { Name = ServerName, Version = "1.0" })
            .WithHttpTransport()
            .WithTools<DocumentReadTools>();

        return services;
    }

    private static Uri IssuerFor(string publicUrl, HttpRequest request)
    {
        return Uri.TryCreate(publicUrl, UriKind.Absolute, out var configured)
            ? configured
            : new Uri($"{request.Scheme}://{request.Host}{request.PathBase}");
    }
}
