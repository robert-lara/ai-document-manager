using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;

namespace AiDocumentManager.Api.Tests.Support;

public static class OAuthFlow
{
    public const string Claude = "https://claude.ai/oauth/mcp-oauth-client-metadata";
    public const string ClaudeRedirect = "https://claude.ai/api/mcp/auth_callback";
    public const string ClaudeCode = "https://claude.ai/oauth/claude-code-client-metadata";
    public const string AllScopes = "documents.read documents.write offline_access";
    public const string Resource = "http://localhost/mcp";
    public const string State = "state-123";

    public static string NewVerifier()
    {
        return Base64UrlTextEncoder.Encode(RandomNumberGenerator.GetBytes(32));
    }

    public static Dictionary<string, string> AuthorizationRequest(string clientId, string redirectUri, string verifier, string scope = AllScopes)
    {
        return new Dictionary<string, string>
        {
            ["response_type"] = "code",
            ["client_id"] = clientId,
            ["redirect_uri"] = redirectUri,
            ["scope"] = scope,
            ["state"] = State,
            ["resource"] = Resource,
            ["code_challenge"] = Base64UrlTextEncoder.Encode(SHA256.HashData(Encoding.ASCII.GetBytes(verifier))),
            ["code_challenge_method"] = "S256"
        };
    }

    public static Task<HttpResponseMessage> ShowAsync(ApiSession session, Dictionary<string, string> request)
    {
        return session.GetAsync(QueryHelpers.AddQueryString("/connect/authorize", request!));
    }

    public static Task<HttpResponseMessage> ApproveAsync(ApiSession session, Dictionary<string, string> request, string decision)
    {
        return session.PostFormAsync("/connect/authorize", new Dictionary<string, string>(request) { ["decision"] = decision });
    }

    public static IDictionary<string, string> RedirectParameters(HttpResponseMessage response, string redirectUri)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        var location = response.Headers.Location!.ToString();

        Assert.StartsWith(redirectUri + "?", location);

        return QueryHelpers.ParseQuery(new Uri(location).Query).ToDictionary(pair => pair.Key, pair => pair.Value.ToString());
    }

    public static Task<HttpResponseMessage> RedeemAsync(ApiSession client, string clientId, string redirectUri, string code, string verifier)
    {
        return client.PostFormAsync("/connect/token", new Dictionary<string, string>
        {
            ["grant_type"] = "authorization_code",
            ["client_id"] = clientId,
            ["redirect_uri"] = redirectUri,
            ["code"] = code,
            ["code_verifier"] = verifier,
            ["resource"] = Resource
        });
    }

    public static Task<HttpResponseMessage> RefreshAsync(ApiSession client, string clientId, string refreshToken)
    {
        return client.PostFormAsync("/connect/token", new Dictionary<string, string>
        {
            ["grant_type"] = "refresh_token",
            ["client_id"] = clientId,
            ["refresh_token"] = refreshToken
        });
    }

    public static async Task<JsonElement> ConnectAsync(
        ApiSession person,
        ApiSession claude,
        string clientId,
        string redirectUri,
        string decision = "change",
        string scope = AllScopes)
    {
        var verifier = NewVerifier();
        var request = AuthorizationRequest(clientId, redirectUri, verifier, scope);
        var approval = RedirectParameters(await ApproveAsync(person, request, decision), redirectUri);

        Assert.Equal(State, approval["state"]);

        var tokens = await RedeemAsync(claude, clientId, redirectUri, approval["code"], verifier);

        Assert.Equal(HttpStatusCode.OK, tokens.StatusCode);

        return await ApiSession.JsonOf(tokens);
    }
}
