using DocuVault.Application.Abstractions;
using DocuVault.Application.Assistant;
using DocuVault.Application.Exceptions;

namespace DocuVault.Infrastructure.Agents;

internal sealed class DisabledDocumentAssistant : IDocumentAssistant
{
    public Task<AssistantAnswerDto> AskAsync(IReadOnlyList<ChatTurn> conversation, CancellationToken cancellationToken)
    {
        throw new AssistantUnavailableException();
    }
}
