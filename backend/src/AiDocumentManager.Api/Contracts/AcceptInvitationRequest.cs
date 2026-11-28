namespace AiDocumentManager.Api.Contracts;

public sealed record AcceptInvitationRequest(string Token, string DisplayName, string Password);
