using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users.ForgotPassword;

public sealed class ForgotPasswordCommandHandler : ICommandHandler<ForgotPasswordCommand, Unit>
{
    private const string ResetPasswordPath = "/auth/reset-password";

    private readonly UserManager<AppUser> _users;
    private readonly IPasswordResetEmailSender _sender;
    private readonly IPublicBaseUrl _baseUrl;

    public ForgotPasswordCommandHandler(UserManager<AppUser> users, IPasswordResetEmailSender sender, IPublicBaseUrl baseUrl)
    {
        _users = users;
        _sender = sender;
        _baseUrl = baseUrl;
    }

    public async Task<Unit> HandleAsync(ForgotPasswordCommand command, CancellationToken cancellationToken)
    {
        var user = await _users.FindByEmailAsync(command.Email.Trim());

        if (user is null || !user.EmailConfirmed || UserLockout.IsDeactivated(user.LockoutEnd))
        {
            return Unit.Value;
        }

        var token = await _users.GeneratePasswordResetTokenAsync(user);
        var link = $"{_baseUrl.Value.TrimEnd('/')}{ResetPasswordPath}?email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(token)}";

        await _sender.SendAsync(user.Email!, link, cancellationToken);

        return Unit.Value;
    }
}
