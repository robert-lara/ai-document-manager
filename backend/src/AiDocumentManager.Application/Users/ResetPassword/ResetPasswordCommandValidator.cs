using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Users.ResetPassword;

public sealed class ResetPasswordCommandValidator : IValidator<ResetPasswordCommand>
{
    public IReadOnlyList<string> Validate(ResetPasswordCommand request)
    {
        return string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Token)
            ? ["The reset link is incomplete."]
            : [];
    }
}
