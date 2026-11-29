using AiDocumentManager.Application.Exceptions;
using AiDocumentManager.Domain.Exceptions;
using ModelContextProtocol;

namespace AiDocumentManager.Api.Mcp;

internal static class ToolErrors
{
    public static async Task<T> ExplainAsync<T>(Func<Task<T>> tool)
    {
        try
        {
            return await tool();
        }
        catch (Exception exception) when (exception is DomainException or RequestValidationException)
        {
            throw new McpException(exception.Message);
        }
    }
}
