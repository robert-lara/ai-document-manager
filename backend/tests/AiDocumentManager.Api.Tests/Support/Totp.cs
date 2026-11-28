using System.Security.Cryptography;

namespace AiDocumentManager.Api.Tests.Support;

public static class Totp
{
    private const string Base32Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
    private const int StepSeconds = 30;
    private const int Digits = 1_000_000;

    public static string Code(string sharedKey)
    {
        var key = DecodeBase32(sharedKey.Replace(" ", string.Empty).ToUpperInvariant());
        var counter = BitConverter.GetBytes(DateTimeOffset.UtcNow.ToUnixTimeSeconds() / StepSeconds);

        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(counter);
        }

        var hash = HMACSHA1.HashData(key, counter);
        var offset = hash[^1] & 0x0F;
        var binary = ((hash[offset] & 0x7F) << 24) | (hash[offset + 1] << 16) | (hash[offset + 2] << 8) | hash[offset + 3];

        return (binary % Digits).ToString("D6");
    }

    private static byte[] DecodeBase32(string text)
    {
        var bits = string.Concat(text.TrimEnd('=').Select(character => Convert.ToString(Base32Alphabet.IndexOf(character), 2).PadLeft(5, '0')));

        return Enumerable.Range(0, bits.Length / 8).Select(index => Convert.ToByte(bits.Substring(index * 8, 8), 2)).ToArray();
    }
}
