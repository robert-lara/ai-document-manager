using System.Security.Cryptography;
using System.Text;
using DocuVault.Application.Abstractions;
using DocuVault.Application.Invitations;
using System.Buffers.Text;

namespace DocuVault.Infrastructure.Security;

internal sealed class InvitationTokenService : IInvitationTokenService
{
    private const int TokenByteCount = 32;

    public GeneratedInvitationToken Generate()
    {
        var token = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenByteCount));

        return new GeneratedInvitationToken(token, HashOf(token));
    }

    public string HashOf(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
