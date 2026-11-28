namespace AiDocumentManager.Application.Assistant;

public sealed record AskAssistantQuery(IReadOnlyList<ChatTurn> Conversation);
