using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.Exceptions;

namespace AiDocumentManager.Application.Validation;

public sealed class ValidatingCommandHandler<TCommand, TResult> : ICommandHandler<TCommand, TResult>
{
    private readonly ICommandHandler<TCommand, TResult> _inner;
    private readonly IReadOnlyList<IValidator<TCommand>> _validators;

    public ValidatingCommandHandler(
        ICommandHandler<TCommand, TResult> inner,
        IEnumerable<IValidator<TCommand>> validators)
    {
        _inner = inner;
        _validators = validators.ToList();
    }

    public Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        var errors = _validators.SelectMany(validator => validator.Validate(command)).ToList();

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }

        return _inner.HandleAsync(command, cancellationToken);
    }
}
