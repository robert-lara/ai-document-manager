namespace AiDocumentManager.Infrastructure.Email;

public static class InvitationLink
{
    private const string AcceptInvitationPath = "/auth/accept-invitation";

    public static string Build(string baseUrl, string token)
    {
        return $"{baseUrl.TrimEnd('/')}{AcceptInvitationPath}?token={Uri.EscapeDataString(token)}";
    }
}
