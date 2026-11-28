using DocuVault.Domain.Users;

namespace DocuVault.Application.Invitations.CreateInvitation;

public sealed record InvitationCreatedDto(Guid Id, string Email, UserRole Role, string Token, DateTime ExpiresAtUtc, bool EmailSent);
