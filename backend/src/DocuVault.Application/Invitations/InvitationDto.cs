using DocuVault.Domain.Users;

namespace DocuVault.Application.Invitations;

public sealed record InvitationDto(Guid Id, string Email, UserRole Role, DateTime CreatedAtUtc, DateTime ExpiresAtUtc);
