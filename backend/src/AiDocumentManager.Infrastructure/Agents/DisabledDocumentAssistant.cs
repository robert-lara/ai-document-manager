using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Assistant;
using AiDocumentManager.Application.Exceptions;

namespace AiDocumentManager.Infrastructure.Agents;

internal sealed class DisabledDocumentAssistant : IDocumentAssistant
{
    public Task<AssistantAnswerDto> AskAsync(IReadOnlyList<ChatTurn> conversation, CancellationToken cancellationToken)
    {
        throw new AssistantUnavailableException();
    }
}
