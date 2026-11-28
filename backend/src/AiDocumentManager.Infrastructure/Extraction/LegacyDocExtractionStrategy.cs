using System.Text;
using AiDocumentManager.Domain.Documents;
using OpenMcdf;

namespace AiDocumentManager.Infrastructure.Extraction;

internal sealed class LegacyDocExtractionStrategy : ITextExtractionStrategy
{
    private const string MainStreamName = "WordDocument";
    private const string FirstTableStreamName = "0Table";
    private const string SecondTableStreamName = "1Table";
    private const int FlagsOffset = 0x0A;
    private const int UsesSecondTableMask = 0x0200;
    private const int MainTextLengthOffset = 0x4C;
    private const int PieceTableOffsetField = 0x1A2;
    private const int PieceTableLengthField = 0x1A6;
    private const byte PropertyModifiersMarker = 0x01;
    private const int PropertyModifiersHeaderSize = 3;
    private const int PieceTableHeaderSize = 5;
    private const int CharacterPositionSize = 4;
    private const int PieceDescriptorSize = 8;
    private const int PieceFileOffsetField = 2;
    private const uint CompressedPieceMask = 0x40000000;
    private const int WindowsLatinCodePage = 1252;

    public bool Supports(DocumentKind kind)
    {
        return kind == DocumentKind.Doc;
    }

    public Task<string> ExtractAsync(Stream content, CancellationToken cancellationToken)
    {
        return Task.Run(() => ReadText(content), cancellationToken);
    }

    private static string ReadText(Stream content)
    {
        using var container = RootStorage.Open(content, StorageModeFlags.LeaveOpen);
        var main = ReadStream(container, MainStreamName);
        var table = ReadStream(container, TableStreamNameOf(main));
        var mainTextLength = BitConverter.ToInt32(main, MainTextLengthOffset);
        var text = new StringBuilder();

        foreach (var piece in ReadPieces(main, table, mainTextLength))
        {
            text.Append(piece);
        }

        return WordTextCleaner.Clean(text.ToString());
    }

    private static string TableStreamNameOf(byte[] main)
    {
        var flags = BitConverter.ToUInt16(main, FlagsOffset);

        return (flags & UsesSecondTableMask) != 0 ? SecondTableStreamName : FirstTableStreamName;
    }

    private static byte[] ReadStream(RootStorage container, string name)
    {
        using var stream = container.OpenStream(name);
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);

        return buffer.ToArray();
    }

    private static IEnumerable<string> ReadPieces(byte[] main, byte[] table, int mainTextLength)
    {
        var tableStart = SkipPropertyModifiers(table, BitConverter.ToInt32(main, PieceTableOffsetField));
        var pieceTableLength = BitConverter.ToInt32(table, tableStart + 1);
        var positionsStart = tableStart + PieceTableHeaderSize;
        var pieceCount = (pieceTableLength - CharacterPositionSize) / (CharacterPositionSize + PieceDescriptorSize);
        var descriptorsStart = positionsStart + (pieceCount + 1) * CharacterPositionSize;

        for (var index = 0; index < pieceCount; index++)
        {
            var firstPosition = BitConverter.ToInt32(table, positionsStart + index * CharacterPositionSize);
            var lastPosition = BitConverter.ToInt32(table, positionsStart + (index + 1) * CharacterPositionSize);
            var characterCount = Math.Min(lastPosition, mainTextLength) - firstPosition;

            if (characterCount <= 0)
            {
                yield break;
            }

            var descriptorStart = descriptorsStart + index * PieceDescriptorSize;
            var fileOffsetField = BitConverter.ToUInt32(table, descriptorStart + PieceFileOffsetField);

            yield return ReadPieceText(main, fileOffsetField, characterCount);
        }
    }

    private static int SkipPropertyModifiers(byte[] table, int position)
    {
        var current = position;

        while (table[current] == PropertyModifiersMarker)
        {
            current += PropertyModifiersHeaderSize + BitConverter.ToUInt16(table, current + 1);
        }

        return current;
    }

    private static string ReadPieceText(byte[] main, uint fileOffsetField, int characterCount)
    {
        if ((fileOffsetField & CompressedPieceMask) != 0)
        {
            var compressedOffset = (int)((fileOffsetField & ~CompressedPieceMask) / 2);

            return WindowsLatin().GetString(main, compressedOffset, characterCount);
        }

        return Encoding.Unicode.GetString(main, (int)fileOffsetField, characterCount * 2);
    }

    private static Encoding WindowsLatin()
    {
        return CodePagesEncodingProvider.Instance.GetEncoding(WindowsLatinCodePage) ?? Encoding.Latin1;
    }
}
