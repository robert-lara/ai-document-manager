namespace AiDocumentManager.Api.Contracts;

public sealed record AskAssistantRequest(IReadOnlyList<ChatMessageRequest> Messages);
