namespace AiDocumentManager.Application.Users.TwoFactor;

public sealed record RecoveryCodesDto(IReadOnlyList<string> RecoveryCodes);
