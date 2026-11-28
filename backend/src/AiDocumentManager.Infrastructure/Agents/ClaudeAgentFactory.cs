using Anthropic;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AiDocumentManager.Infrastructure.Agents;

internal sealed class ClaudeAgentFactory
{
    private readonly IAnthropicClient _client;
    private readonly AnthropicOptions _options;

    public ClaudeAgentFactory(IAnthropicClient client, AnthropicOptions options)
    {
        _client = client;
        _options = options;
    }

    public AIAgent CreateLightweightAgent(string name, string instructions)
    {
        var chatClient = _client.AsIChatClient(_options.LightweightModel, AgentLimits.MaximumOutputTokens);

        return new ChatClientAgent(chatClient, instructions, name);
    }

    public AIAgent CreateTranscriptionAgent(string name, string instructions)
    {
        var chatClient = _client.AsIChatClient(_options.LightweightModel, AgentLimits.MaximumTranscriptionTokens);

        return new ChatClientAgent(chatClient, instructions, name);
    }

    public AIAgent CreateAssistantAgent(string name, string instructions, IList<AITool> tools)
    {
        var chatClient = _client.AsIChatClient(_options.AssistantModel, AgentLimits.MaximumOutputTokens);

        return new ChatClientAgent(chatClient, instructions, name, tools: tools);
    }
}
