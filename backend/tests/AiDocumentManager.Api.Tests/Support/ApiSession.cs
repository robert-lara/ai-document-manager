using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AiDocumentManager.Api.Tests.Support;

public sealed class ApiSession
{
    private readonly HttpClient _client;

    public ApiSession(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = false
        });
        _client.DefaultRequestHeaders.Add("X-Requested-With", "ai-document-manager");
    }

    public Task<HttpResponseMessage> GetAsync(string path)
    {
        return _client.GetAsync(path);
    }

    public Task<HttpResponseMessage> PostAsync(string path, object? body = null)
    {
        return _client.PostAsJsonAsync(path, body ?? new { });
    }

    public Task<HttpResponseMessage> PostFormAsync(string path, IEnumerable<KeyValuePair<string, string>> fields)
    {
        return _client.PostAsync(path, new FormUrlEncodedContent(fields));
    }

    public Task<HttpResponseMessage> PutAsync(string path, object body)
    {
        return _client.PutAsJsonAsync(path, body);
    }

    public Task<HttpResponseMessage> DeleteAsync(string path)
    {
        return _client.DeleteAsync(path);
    }

    public Task<HttpResponseMessage> UploadAsync(string fileName, string text)
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(text), "file", fileName },
            { new StringContent("InChosenFolder"), "placement" }
        };

        return _client.PostAsync("/api/documents", form);
    }

    public Task<HttpResponseMessage> UploadIntoAsync(Guid folderId, string fileName, string text, string placement = "InChosenFolder")
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(text), "file", fileName },
            { new StringContent(folderId.ToString()), "folderId" },
            { new StringContent(placement), "placement" }
        };

        return _client.PostAsync("/api/documents", form);
    }

    public static async Task<JsonElement> JsonOf(HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }
}
