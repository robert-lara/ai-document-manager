using OpenIddict.Server;
using static OpenIddict.Abstractions.OpenIddictConstants;
using static OpenIddict.Server.OpenIddictServerEvents;

namespace AiDocumentManager.Api.OAuth;

internal sealed class ClientMetadataDocumentSupport : IOpenIddictServerHandler<HandleConfigurationRequestContext>
{
    private const string SupportedMetadataName = "client_id_metadata_document_supported";

    public static OpenIddictServerHandlerDescriptor Descriptor { get; }
        = OpenIddictServerHandlerDescriptor.CreateBuilder<HandleConfigurationRequestContext>()
            .UseSingletonHandler<ClientMetadataDocumentSupport>()
            .SetOrder(int.MaxValue)
            .SetType(OpenIddictServerHandlerType.Custom)
            .Build();

    public ValueTask HandleAsync(HandleConfigurationRequestContext context)
    {
        context.TokenEndpointAuthenticationMethods.Add(ClientAuthenticationMethods.None);
        context.Metadata[SupportedMetadataName] = true;
        context.Scopes.Remove(Scopes.OpenId);

        return ValueTask.CompletedTask;
    }
}
