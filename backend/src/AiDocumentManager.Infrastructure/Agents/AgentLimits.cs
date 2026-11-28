namespace AiDocumentManager.Infrastructure.Agents;

internal static class AgentLimits
{
    public const int MaximumDocumentCharactersForAnalysis = 30_000;
    public const int MaximumDocumentCharactersForReading = 20_000;
    public const int MaximumSearchToolResults = 8;
    public const int MaximumOutputTokens = 2048;
    public const int MaximumTranscriptionTokens = 32_000;
}
