namespace AiDocumentManager.Api.Tests.Support;

public sealed record TestUser(ApiSession Session, Guid Id, string Email);
