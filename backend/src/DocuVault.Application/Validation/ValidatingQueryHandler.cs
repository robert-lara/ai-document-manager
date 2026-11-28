using DocuVault.Application.Abstractions;
using DocuVault.Application.Exceptions;

namespace DocuVault.Application.Validation;

public sealed class ValidatingQueryHandler<TQuery, TResult> : IQueryHandler<TQuery, TResult>
{
    private readonly IQueryHandler<TQuery, TResult> _inner;
    private readonly IReadOnlyList<IValidator<TQuery>> _validators;

    public ValidatingQueryHandler(
        IQueryHandler<TQuery, TResult> inner,
        IEnumerable<IValidator<TQuery>> validators)
    {
        _inner = inner;
        _validators = validators.ToList();
    }

    public Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken)
    {
        var errors = _validators.SelectMany(validator => validator.Validate(query)).ToList();

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }

        return _inner.HandleAsync(query, cancellationToken);
    }
}
