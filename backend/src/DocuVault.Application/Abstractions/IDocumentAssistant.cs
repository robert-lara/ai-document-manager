using DocuVault.Application.Assistant;

namespace DocuVault.Application.Abstractions;

public interface IDocumentAssistant
{
    Task<AssistantAnswerDto> AskAsync(IReadOnlyList<ChatTurn> conversation, CancellationToken cancellationToken);
}
