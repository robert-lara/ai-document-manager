using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Audit.ListAuditEntries;

public sealed class ListAuditEntriesQueryValidator : IValidator<ListAuditEntriesQuery>
{
    public const int MaximumTake = 200;

    public IReadOnlyList<string> Validate(ListAuditEntriesQuery request)
    {
        return request.Take is < 1 or > MaximumTake ? [$"Ask for between 1 and {MaximumTake} entries."] : [];
    }
}
