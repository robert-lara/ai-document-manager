using Microsoft.AspNetCore.Mvc.Testing;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace AiDocumentManager.Api.Tests.Support;

public static class McpConnection
{
    public static Task<McpClient> OpenAsync(AiDocumentManagerFactory factory, string accessToken)
    {
        var transport = new HttpClientTransport(
            new HttpClientTransportOptions
            {
                Endpoint = new Uri("http://localhost/mcp"),
                TransportMode = HttpTransportMode.StreamableHttp,
                EnableStandaloneGetStream = false,
                AdditionalHeaders = new Dictionary<string, string> { ["Authorization"] = $"Bearer {accessToken}" }
            },
            factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false }));

        return McpClient.CreateAsync(transport);
    }

    public static async Task<CallToolResult> CallAsync(McpClient client, string tool, Dictionary<string, object?> arguments)
    {
        return await client.CallToolAsync(tool, arguments);
    }

    public static string TextOf(CallToolResult result)
    {
        return string.Concat(result.Content.OfType<TextContentBlock>().Select(block => block.Text));
    }
}
