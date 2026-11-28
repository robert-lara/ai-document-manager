namespace AiDocumentManager.Application.Abstractions;

public interface IValidator<in TRequest>
{
    IReadOnlyList<string> Validate(TRequest request);
}
