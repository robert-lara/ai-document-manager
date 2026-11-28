using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Api.Setup;

internal sealed class PublicBaseUrl : IPublicBaseUrl
{
    private readonly string _configured;
    private readonly IHttpContextAccessor _accessor;

    public PublicBaseUrl(string configured, IHttpContextAccessor accessor)
    {
        _configured = configured;
        _accessor = accessor;
    }

    public string Value
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(_configured))
            {
                return _configured;
            }

            var request = _accessor.HttpContext?.Request
                ?? throw new InvalidOperationException("Set App__PublicUrl so emails can link to the site.");

            return $"{request.Scheme}://{request.Host}";
        }
    }
}
