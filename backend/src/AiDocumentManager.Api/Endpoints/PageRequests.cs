using AiDocumentManager.Application.Paging;

namespace AiDocumentManager.Api.Endpoints;

internal static class PageRequests
{
    public static PageRequest From(string? after, string? before, int? pageSize)
    {
        return new PageRequest(after, before, pageSize ?? PageRequest.DefaultPageSize);
    }
}
