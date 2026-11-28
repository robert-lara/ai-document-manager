using AiDocumentManager.Application.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace AiDocumentManager.Application.Users;

public static class IdentityResultExtensions
{
    public static void ThrowIfFailed(this IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new RequestValidationException(result.Errors.Select(error => error.Description).ToList());
        }
    }
}
