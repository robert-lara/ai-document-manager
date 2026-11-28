namespace DocuVault.Application.Invitations.AcceptInvitation;

public sealed record AcceptInvitationCommand(string Token, string DisplayName, string Password);
