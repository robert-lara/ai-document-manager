using System.Security.Claims;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Domain.Exceptions;
using AiDocumentManager.Domain.Users;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AiDocumentManager.Api.Security;

internal sealed class HttpCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public HttpCurrentUser(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public Guid UserId =>
        Guid.TryParse((Principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? Principal.FindFirstValue(Claims.Subject)), out var id) ? id : throw new AccessDeniedException();

    public UserRole Role =>
        Enum.TryParse<UserRole>((Principal.FindFirstValue(ClaimTypes.Role) ?? Principal.FindFirstValue(Claims.Role)), out var role) ? role : throw new AccessDeniedException();

    public bool IsAdmin => Role >= UserRole.Admin;

    public bool IsSystemAdmin => Role == UserRole.SystemAdmin;

    public bool IsConnectedApp => Principal.GetScopes().Length > 0;

    private ClaimsPrincipal Principal =>
        _accessor.HttpContext?.User is { Identity.IsAuthenticated: true } principal ? principal : throw new AccessDeniedException();
}
