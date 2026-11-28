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
    public async Task Document_lists_come_back_one_page_at_a_time()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var user = await TestPeople.CreateUserAsync(_factory, admin, "User");

        await TestPeople.UploadAsync(user.Session, "a.txt", "first");
        await TestPeople.UploadAsync(user.Session, "b.txt", "second");
        await TestPeople.UploadAsync(user.Session, "c.txt", "third");

        var firstPage = await ApiSession.JsonOf(await user.Session.GetAsync("/api/folders/contents?pageSize=2"));
        var secondPage = await ApiSession.JsonOf(await user.Session.GetAsync("/api/folders/contents?page=2&pageSize=2"));

        Assert.Equal(["a.txt", "b.txt"], Names(firstPage.GetProperty("documents")));
        Assert.Equal(["c.txt"], Names(secondPage.GetProperty("documents")));
        Assert.Equal(3, firstPage.GetProperty("documents").GetProperty("totalCount").GetInt32());
        Assert.Equal(2, secondPage.GetProperty("documents").GetProperty("page").GetInt32());
        Assert.Equal("firstsecondthird".Length, firstPage.GetProperty("totalSizeInBytes").GetInt64());

        var everything = await ApiSession.JsonOf(await admin.GetAsync("/api/documents/all?pageSize=1"));

        Assert.Single(everything.GetProperty("items").EnumerateArray());
        Assert.True(everything.GetProperty("totalCount").GetInt32() >= 3);
    }

    [Theory]
    [InlineData("/api/folders/contents?pageSize=0")]
    [InlineData("/api/folders/contents?page=0")]
    [InlineData("/api/documents/shared?pageSize=201")]
    [InlineData("/api/documents/all?page=-1")]
    public async Task Bad_page_numbers_are_refused(string path)
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);

        Assert.Equal(HttpStatusCode.BadRequest, (await admin.GetAsync(path)).StatusCode);
    }

    private static List<string> Names(JsonElement page)
    {
        return page.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("name").GetString()!).ToList();
    }
}
