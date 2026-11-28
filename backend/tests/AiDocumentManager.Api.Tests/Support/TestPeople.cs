using System.Net;
using System.Text.Json;

namespace AiDocumentManager.Api.Tests.Support;

public static class TestPeople
{
    public static async Task<ApiSession> SignInAdministratorAsync(AiDocumentManagerFactory factory)
    {
        await factory.EnsureAdministratorAsync();

        var session = new ApiSession(factory);
        var response = await session.PostAsync("/api/auth/login", new { email = AiDocumentManagerFactory.AdminEmail, password = AiDocumentManagerFactory.AdminPassword });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        return session;
    }

    public static async Task<TestUser> CreateUserAsync(AiDocumentManagerFactory factory, ApiSession inviter, string role)
    {
        var email = $"{role.ToLowerInvariant()}-{Guid.NewGuid():N}@example.com";
        var invitation = await inviter.PostAsync("/api/invitations", new { email, role });

        Assert.Equal(HttpStatusCode.Created, invitation.StatusCode);

        var token = (await ApiSession.JsonOf(invitation)).GetProperty("token").GetString();
        var session = new ApiSession(factory);
        var accepted = await session.PostAsync("/api/auth/accept-invitation", new { token, displayName = email, password = AiDocumentManagerFactory.UserPassword });

        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);

        var id = (await ApiSession.JsonOf(accepted)).GetProperty("id").GetGuid();

        return new TestUser(session, id, email);
    }

    public static async Task<Guid> UploadAsync(ApiSession session, string name, string text)
    {
        var response = await session.UploadAsync(name, text);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        return (await ApiSession.JsonOf(response)).GetProperty("documentId").GetGuid();
    }

    public static async Task<int> SearchCountAsync(ApiSession session, string text)
    {
        var response = await session.GetAsync($"/api/documents/search?text={Uri.EscapeDataString(text)}");

        return (await ApiSession.JsonOf(response)).GetArrayLength();
    }

    public static async Task WaitUntilSearchableAsync(ApiSession owner, string text)
    {
        var deadline = DateTime.UtcNow.AddSeconds(60);

        while (await SearchCountAsync(owner, text) == 0 && DateTime.UtcNow < deadline)
        {
            await Task.Delay(500);
        }
    }

    public static Task<HttpResponseMessage> GrantAsync(ApiSession systemAdmin, Guid documentId, Guid userId, bool view, bool read, bool delete)
    {
        return systemAdmin.PutAsync(
            $"/api/documents/{documentId}/grants/{userId}",
            new { canView = view, canRead = read, canDelete = delete });
    }
}
