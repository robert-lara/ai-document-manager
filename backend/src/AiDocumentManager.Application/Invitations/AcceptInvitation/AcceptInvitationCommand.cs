namespace AiDocumentManager.Application.Invitations.AcceptInvitation;

public sealed record AcceptInvitationCommand(string Token, string DisplayName, string Password);
