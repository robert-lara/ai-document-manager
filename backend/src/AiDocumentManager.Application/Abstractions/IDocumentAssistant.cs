using AiDocumentManager.Application.Assistant;

namespace AiDocumentManager.Application.Abstractions;

public interface IDocumentAssistant
{
    Task<AssistantAnswerDto> AskAsync(IReadOnlyList<ChatTurn> conversation, CancellationToken cancellationToken);
}
