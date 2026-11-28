namespace DocuVault.Application.Assistant;

public sealed record AskAssistantQuery(IReadOnlyList<ChatTurn> Conversation);
