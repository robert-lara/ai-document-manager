using System.Text.Json;
using AiDocumentManager.Api.Tests.Support;
using AiDocumentManager.Infrastructure.Search;

namespace AiDocumentManager.Api.Tests;

public sealed class SearchSnippetTests : IClassFixture<AiDocumentManagerFactory>
{
    private readonly AiDocumentManagerFactory _factory;

    public SearchSnippetTests(AiDocumentManagerFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task A_match_deep_inside_a_large_document_gets_a_short_snippet_around_it()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var filler = string.Concat(Enumerable.Repeat("filler words go here ", 50_000));
        var text = filler + "the quokkaledger total is due " + filler;

        await TestPeople.UploadAsync(admin, "large.txt", text);
        await TestPeople.WaitUntilSearchableAsync(admin, "quokkaledger");

        var snippet = await SnippetForAsync(admin, "quokkaledger");

        Assert.Contains($"{SnippetMarkers.Start}quokkaledger{SnippetMarkers.End}", snippet);
        Assert.StartsWith(SnippetMarkers.Ellipsis, snippet);
        Assert.EndsWith(SnippetMarkers.Ellipsis, snippet);
        Assert.True(snippet.Length < 400);
        Assert.Equal(SnippetBuilder.Build(text, ["quokkaledger"]), snippet);
    }

    [Fact]
    public async Task A_word_inside_another_word_is_not_used_as_the_snippet_position()
    {
        var admin = await TestPeople.SignInAdministratorAsync(_factory);
        var text = "startwombatcase " + string.Concat(Enumerable.Repeat("padding ", 200)) + "wombatcase found here";

        await TestPeople.UploadAsync(admin, "words.txt", text);
        await TestPeople.WaitUntilSearchableAsync(admin, "wombatcase");

        var snippet = await SnippetForAsync(admin, "wombatcase");

        Assert.Contains($"{SnippetMarkers.Start}wombatcase{SnippetMarkers.End} found here", snippet);
        Assert.Equal(SnippetBuilder.Build(text, ["wombatcase"]), snippet);
    }

    private static async Task<string> SnippetForAsync(ApiSession session, string term)
    {
        var results = await ApiSession.JsonOf(await session.GetAsync($"/api/documents/search?text={term}"));

        return results.EnumerateArray().Single().GetProperty("snippet").GetString()!;
    }
}
