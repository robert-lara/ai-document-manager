namespace AiDocumentManager.Api.Contracts;

public sealed record ConnectedAppResponse(string Id, string AppName, IReadOnlyList<string> Scopes, DateTime? ConnectedAtUtc);
