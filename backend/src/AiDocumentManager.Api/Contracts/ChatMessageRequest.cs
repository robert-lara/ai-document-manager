using AiDocumentManager.Application.Assistant;

namespace AiDocumentManager.Api.Contracts;

public sealed record ChatMessageRequest(ChatRole Role, string Content);
