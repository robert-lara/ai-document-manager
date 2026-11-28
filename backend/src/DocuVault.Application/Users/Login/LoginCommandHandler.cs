using DocuVault.Application.Abstractions;
using DocuVault.Domain.Exceptions;
using DocuVault.Domain.Users;

namespace DocuVault.Application.Users.Login;

public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, CurrentUserDto>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;

    public LoginCommandHandler(IUserRepository users, IPasswordHasher hasher)
    {
        _users = users;
        _hasher = hasher;
    }

    public async Task<CurrentUserDto> HandleAsync(LoginCommand command, CancellationToken cancellationToken)
    {
        var user = await _users.FindByEmailAsync(EmailRules.Normalize(command.Email), cancellationToken);
        var passwordMatches = _hasher.Verify(user?.PasswordHash, command.Password);

        if (user is null || !user.IsActive || !passwordMatches)
        {
            throw new InvalidCredentialsException();
        }

        return CurrentUserDto.From(user);
    }
}
