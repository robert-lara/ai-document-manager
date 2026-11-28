using AiDocumentManager.Application.Paging;

namespace AiDocumentManager.Api.Endpoints;

internal static class PageRequests
{
    public static PageRequest From(int? page, int? pageSize)
    {
        return new PageRequest(page ?? 1, pageSize ?? PageRequest.DefaultPageSize);
    }
}
