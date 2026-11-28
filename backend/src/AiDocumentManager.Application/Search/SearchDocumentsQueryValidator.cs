using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Search;

public sealed class SearchDocumentsQueryValidator : IValidator<SearchDocumentsQuery>
{
    public const int MaximumTextLength = 200;

    public IReadOnlyList<string> Validate(SearchDocumentsQuery request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Text))
        {
            errors.Add("Search text is required.");
        }

        if (request.Text.Length > MaximumTextLength)
        {
            errors.Add($"Search text cannot be longer than {MaximumTextLength} characters.");
        }

        return errors;
    }
}
