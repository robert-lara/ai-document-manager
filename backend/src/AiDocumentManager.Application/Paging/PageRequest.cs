namespace AiDocumentManager.Application.Paging;

public sealed record PageRequest(int Page, int PageSize)
{
    public const int DefaultPageSize = 50;
    public const int MaximumPageSize = 200;
    public const int MaximumPage = 1_000_000;

    public int Skip => (Page - 1) * PageSize;

    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();

        if (Page is < 1 or > MaximumPage)
        {
            errors.Add($"Ask for a page between 1 and {MaximumPage}.");
        }

        if (PageSize is < 1 or > MaximumPageSize)
        {
            errors.Add($"Ask for between 1 and {MaximumPageSize} items per page.");
        }

        return errors;
    }
}
