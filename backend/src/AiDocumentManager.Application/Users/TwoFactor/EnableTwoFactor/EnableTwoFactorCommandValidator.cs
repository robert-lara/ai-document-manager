using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Users.TwoFactor.EnableTwoFactor;

public sealed class EnableTwoFactorCommandValidator : IValidator<EnableTwoFactorCommand>
{
    public IReadOnlyList<string> Validate(EnableTwoFactorCommand request)
    {
        return string.IsNullOrWhiteSpace(request.Code) ? ["Enter the 6-digit code from your authenticator app."] : [];
    }
}
