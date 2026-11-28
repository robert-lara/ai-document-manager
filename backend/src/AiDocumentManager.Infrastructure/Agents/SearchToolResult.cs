namespace AiDocumentManager.Infrastructure.Agents;

internal sealed record SearchToolResult(Guid DocumentId, string Name, string FolderPath, string Snippet);
