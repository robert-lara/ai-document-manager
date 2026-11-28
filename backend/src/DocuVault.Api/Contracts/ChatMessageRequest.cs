using DocuVault.Application.Assistant;

namespace DocuVault.Api.Contracts;

public sealed record ChatMessageRequest(ChatRole Role, string Content);
