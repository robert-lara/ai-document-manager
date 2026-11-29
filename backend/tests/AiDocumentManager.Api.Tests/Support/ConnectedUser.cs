namespace AiDocumentManager.Api.Tests.Support;

public sealed record ConnectedUser(ApiSession Session, Guid Id, string AccessToken);
