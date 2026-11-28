namespace AiDocumentManager.Application.Assistant;

public sealed record ChatTurn(ChatRole Role, string Content);
