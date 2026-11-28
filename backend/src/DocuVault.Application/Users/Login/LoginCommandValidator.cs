using DocuVault.Application.Abstractions;

namespace DocuVault.Application.Users.Login;

public sealed class LoginCommandValidator : IValidator<LoginCommand>
{
    public IReadOnlyList<string> Validate(LoginCommand request)
    {
        return string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password)
            ? ["Enter your email and password."]
            : [];
    }
}
