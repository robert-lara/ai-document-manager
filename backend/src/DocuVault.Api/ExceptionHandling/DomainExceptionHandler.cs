using DocuVault.Application.Exceptions;
using DocuVault.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DocuVault.Api.ExceptionHandling;

internal sealed class DomainExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var statusCode = StatusCodeOf(exception);

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            return false;
        }

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = exception.GetType().Name.Replace("Exception", string.Empty),
            Detail = exception.Message
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

        return true;
    }

    private static int StatusCodeOf(Exception exception)
    {
        return exception switch
        {
            FolderNotFoundException or DocumentNotFoundException or UserNotFoundException => StatusCodes.Status404NotFound,
            AccessDeniedException => StatusCodes.Status403Forbidden,
            InvalidCredentialsException => StatusCodes.Status401Unauthorized,
            DuplicateItemNameException or InvalidFolderMoveException or DuplicateEmailException => StatusCodes.Status409Conflict,
            RequestValidationException or InvalidItemNameException or InvalidInvitationException => StatusCodes.Status400BadRequest,
            UnsupportedDocumentKindException => StatusCodes.Status415UnsupportedMediaType,
            DocumentTextExtractionFailedException => StatusCodes.Status422UnprocessableEntity,
            AssistantUnavailableException => StatusCodes.Status503ServiceUnavailable,
            AssistantRequestFailedException => StatusCodes.Status502BadGateway,
            _ => StatusCodes.Status500InternalServerError
        };
    }
}
