using AiDocumentManager.Infrastructure.Persistence;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AiDocumentManager.Api.OAuth;

internal static class OAuthServiceCollectionExtensions
{
    public const string AuthorizationPath = "/connect/authorize";
    public const string TokenPath = "/connect/token";
    public const string McpPath = "/mcp";

    private const int AccessTokenMinutes = 15;

    public static IServiceCollection AddAiDocumentManagerOAuth(this IServiceCollection services, string publicUrl, bool requireHttps)
    {
        services.AddOpenIddict()
            .AddCore(options => options
                .UseEntityFrameworkCore()
                .UseDbContext<AiDocumentManagerDbContext>()
                .ReplaceDefaultEntities<Guid>())
            .AddServer(options =>
            {
                options.SetAuthorizationEndpointUris(AuthorizationPath.TrimStart('/'))
                    .SetTokenEndpointUris(TokenPath.TrimStart('/'))
                    .AllowAuthorizationCodeFlow()
                    .AllowRefreshTokenFlow()
                    .RequireProofKeyForCodeExchange()
                    .RegisterScopes(OAuthScopes.Read, OAuthScopes.Write, Scopes.OfflineAccess)
                    .SetAccessTokenLifetime(TimeSpan.FromMinutes(AccessTokenMinutes))
                    .IgnoreResourcePermissions()
                    .AddEventHandler(ClientMetadataDocumentSupport.Descriptor);

                options.UseDataProtection();
                options.AddEphemeralEncryptionKey().AddEphemeralSigningKey();

                if (Uri.TryCreate(publicUrl, UriKind.Absolute, out var issuer))
                {
                    options.SetIssuer(issuer).RegisterResources(new Uri(issuer, McpPath));
                }
                else
                {
                    options.DisableResourceValidation();
                }

                var host = options.UseAspNetCore()
                    .EnableAuthorizationEndpointPassthrough()
                    .EnableTokenEndpointPassthrough();

                if (!requireHttps)
                {
                    host.DisableTransportSecurityRequirement();
                }
            })
            .AddValidation(options =>
            {
                options.UseLocalServer();
                options.UseDataProtection();
                options.UseAspNetCore();
                options.EnableAuthorizationEntryValidation();
                options.AddEventHandler(ConnectedAppTokenCheck.Descriptor);

                if (Uri.TryCreate(publicUrl, UriKind.Absolute, out var issuer))
                {
                    options.AddAudiences(new Uri(issuer, McpPath).AbsoluteUri);
                }
            });

        return services;
    }
}
