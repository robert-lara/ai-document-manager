using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Buffers.Text;

namespace AiDocumentManager.Application.Paging;

public sealed record PageCursor(string Name, Guid Id)
{
    private const int IdLength = 32;

    public string Encode()
    {
        return Base64Url.EncodeToString(Encoding.UTF8.GetBytes($"{Id:N}{Name}"));
    }

    public static bool TryDecode(string token, [NotNullWhen(true)] out PageCursor? cursor)
    {
        cursor = null;

        try
        {
            var text = Encoding.UTF8.GetString(Base64Url.DecodeFromChars(token));

            if (text.Length > IdLength && Guid.TryParseExact(text[..IdLength], "N", out var id))
            {
                cursor = new PageCursor(text[IdLength..], id);
            }
        }
        catch (FormatException)
        {
        }

        return cursor is not null;
    }
}
