using DocuVault.Application.Abstractions;
using DocuVault.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace DocuVault.Infrastructure.Security;

internal sealed class AspNetPasswordHasher : IPasswordHasher
{
    private const string TimingPassword = "timing-equaliser-password";

    private readonly PasswordHasher<AppUser> _hasher = new();
    private readonly string _timingHash;

    public AspNetPasswordHasher()
    {
        _timingHash = _hasher.HashPassword(null!, TimingPassword);
    }

    public string Hash(string password)
    {
        return _hasher.HashPassword(null!, password);
    }

    public bool Verify(string? passwordHash, string password)
    {
        var result = _hasher.VerifyHashedPassword(null!, passwordHash ?? _timingHash, password);

        return passwordHash is not null && result != PasswordVerificationResult.Failed;
    }
}
