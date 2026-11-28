namespace AiDocumentManager.Application.Users.TwoFactor;

public sealed record TwoFactorSetupDto(string SharedKey, string AuthenticatorUri);
