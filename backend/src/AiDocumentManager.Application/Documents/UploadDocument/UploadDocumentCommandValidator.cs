using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Documents;

namespace AiDocumentManager.Application.Documents.UploadDocument;

public sealed class UploadDocumentCommandValidator : IValidator<UploadDocumentCommand>
{
    public IReadOnlyList<string> Validate(UploadDocumentCommand request)
    {
        var errors = new List<string>(ItemNameRules.FindViolations(request.FileName));

        if (!DocumentKindResolver.IsSupported(request.FileName))
        {
            errors.Add("Only pdf, doc, docx, md, txt, json and csv files can be uploaded.");
        }

        if (request.SizeInBytes <= 0)
        {
            errors.Add("The file is empty.");
        }

        if (request.SizeInBytes > UploadLimits.MaximumFileSizeInBytes)
        {
            errors.Add("The file is larger than the 50 MB limit.");
        }

        return errors;
    }
}
