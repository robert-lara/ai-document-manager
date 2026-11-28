namespace AiDocumentManager.Application.Users.TwoFactor;

public sealed record TwoFactorStatusDto(bool Enabled, int RecoveryCodesLeft, bool Required);
