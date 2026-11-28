using System.Net;
using System.Text.Json;
using AiDocumentManager.Api.Tests.Support;

namespace AiDocumentManager.Api.Tests;

public sealed class PagingTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public PagingTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Document_lists_walk_forwards_and_backwards_from_a_cursor()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");

        foreach (var name in new[] { "e.txt", "a.txt", "d.txt", "b.txt", "c.txt" })
        {
            await TestPeople.UploadAsync(user.Session, name, name);
        }

        var first = await ContentsAsync(user.Session, "pageSize=2");
        var second = await ContentsAsync(user.Session, $"pageSize=2&after={Next(first)}");
        var third = await ContentsAsync(user.Session, $"pageSize=2&after={Next(second)}");
        var backToSecond = await ContentsAsync(user.Session, $"pageSize=2&before={Previous(third)}");

        Assert.Equal(["a.txt", "b.txt"], Names(first));
        Assert.Equal(["c.txt", "d.txt"], Names(second));
        Assert.Equal(["e.txt"], Names(third));
        Assert.Equal(["c.txt", "d.txt"], Names(backToSecond));
        Assert.Equal(JsonValueKind.Null, first.GetProperty("documents").GetProperty("previousCursor").ValueKind);
        Assert.Equal(JsonValueKind.Null, third.GetProperty("documents").GetProperty("nextCursor").ValueKind);
        Assert.Equal(5, first.GetProperty("documents").GetProperty("totalCount").GetInt32());
        Assert.Equal(5 * "a.txt".Length, first.GetProperty("totalSizeInBytes").GetInt64());

        var everything = await ApiSession.JsonOf(await admin.GetAsync("/api/documents/all?pageSize=1"));

        Assert.Single(everything.GetProperty("items").EnumerateArray());
        Assert.True(everything.GetProperty("totalCount").GetInt32() >= 5);
    }

    [Theory]
    [InlineData("/api/folders/contents?pageSize=0")]
    [InlineData("/api/folders/contents?after=not-a-cursor")]
    [InlineData("/api/documents/shared?pageSize=201")]
    [InlineData("/api/documents/all?after=YQ&before=YQ")]
    public async Task Bad_page_requests_are_refused(string path)
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);

        Assert.Equal(HttpStatusCode.BadRequest, (await admin.GetAsync(path)).StatusCode);
    }

    private static async Task<JsonElement> ContentsAsync(ApiSession session, string query)
    {
        return await ApiSession.JsonOf(await session.GetAsync($"/api/folders/contents?{query}"));
    }

    private static string Next(JsonElement contents)
    {
        return contents.GetProperty("documents").GetProperty("nextCursor").GetString()!;
    }

    private static string Previous(JsonElement contents)
    {
        return contents.GetProperty("documents").GetProperty("previousCursor").GetString()!;
    }

    private static List<string> Names(JsonElement contents)
    {
        return contents.GetProperty("documents").GetProperty("items").EnumerateArray()
            .Select(item => item.GetProperty("name").GetString()!)
            .ToList();
    }
}
