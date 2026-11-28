namespace AiDocumentManager.Api.Contracts;

public sealed record TwoFactorLoginRequest(string? Code, string? RecoveryCode);
