namespace AiDocumentManager.Application.Exceptions;

public sealed class AssistantUnavailableException : Exception
{
    public AssistantUnavailableException()
        : base("The assistant is not configured. Set the Anthropic API key to enable it.")
    {
    }
}
