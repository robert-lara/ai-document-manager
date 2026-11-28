using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Application.Invitations;

public sealed record InvitationDto(Guid Id, string Email, UserRole Role, DateTime CreatedAtUtc, DateTime ExpiresAtUtc);
