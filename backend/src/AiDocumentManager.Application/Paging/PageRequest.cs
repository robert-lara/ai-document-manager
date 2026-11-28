namespace AiDocumentManager.Application.Paging;

public sealed record PageRequest(string? After, string? Before, int PageSize)
{
    public const int DefaultPageSize = 50;
    public const int MaximumPageSize = 200;

    public bool IsBackwards => Before is not null;

    public PageCursor? Cursor => PageCursor.TryDecode(After ?? Before ?? string.Empty, out var cursor) ? cursor : null;

    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();

        if (PageSize is < 1 or > MaximumPageSize)
        {
            errors.Add($"Ask for between 1 and {MaximumPageSize} items per page.");
        }

        if (After is not null && Before is not null)
        {
            errors.Add("Ask for the page after or before a position, not both.");
        }
        else if ((After ?? Before) is { } token && !PageCursor.TryDecode(token, out _))
        {
            errors.Add("The page position is not valid.");
        }

        return errors;
    }
}
