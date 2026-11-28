namespace DocuVault.Api.Contracts;

public sealed record AskAssistantRequest(IReadOnlyList<ChatMessageRequest> Messages);
