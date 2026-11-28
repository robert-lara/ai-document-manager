using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Invitations.CreateInvitation;

public sealed record CreateInvitationCommand(string Email, UserRole Role);
