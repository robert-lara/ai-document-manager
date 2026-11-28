namespace AiDocumentManager.Infrastructure.Agents;

public sealed class AnthropicOptions
{
    public string ApiKey { get; set; } = string.Empty;

    public string AssistantModel { get; set; } = "claude-sonnet-5-5";

    public string LightweightModel { get; set; } = "claude-haiku-5-5";

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey);
}
