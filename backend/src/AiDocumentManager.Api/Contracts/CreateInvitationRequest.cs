using AiDocumentManager.Domain.Users;

namespace AiDocumentManager.Api.Contracts;

public sealed record CreateInvitationRequest(string Email, UserRole Role);
