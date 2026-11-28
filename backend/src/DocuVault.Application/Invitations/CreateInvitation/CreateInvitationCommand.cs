using DocuVault.Domain.Users;

namespace DocuVault.Application.Invitations.CreateInvitation;

public sealed record CreateInvitationCommand(string Email, UserRole Role);
