using DocuVault.Domain.Users;

namespace DocuVault.Api.Contracts;

public sealed record CreateInvitationRequest(string Email, UserRole Role);
