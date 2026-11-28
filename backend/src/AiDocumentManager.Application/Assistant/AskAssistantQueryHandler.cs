using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Assistant;

public sealed class AskAssistantQueryHandler : IQueryHandler<AskAssistantQuery, AssistantAnswerDto>
{
    private readonly IDocumentAssistant _assistant;

    public AskAssistantQueryHandler(IDocumentAssistant assistant)
    {
        _assistant = assistant;
    }

    public Task<AssistantAnswerDto> HandleAsync(AskAssistantQuery query, CancellationToken cancellationToken)
    {
        return _assistant.AskAsync(query.Conversation, cancellationToken);
    }
}
