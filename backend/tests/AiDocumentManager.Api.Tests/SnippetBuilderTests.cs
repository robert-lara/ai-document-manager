using AiDocumentManager.Infrastructure.Search;

namespace AiDocumentManager.Api.Tests;

public sealed class SnippetBuilderTests
{
    [Fact]
    public void Marks_the_matching_word_and_cuts_long_text_with_ellipses()
    {
        var text = string.Concat(Enumerable.Repeat("filler words go here ", 60)) + "the invoice total is due " + string.Concat(Enumerable.Repeat("more filler ", 60));

        var snippet = SnippetBuilder.Build(text, ["invoice"]);

        Assert.Contains($"{SnippetMarkers.Start}invoice{SnippetMarkers.End}", snippet);
        Assert.StartsWith(SnippetMarkers.Ellipsis, snippet);
        Assert.EndsWith(SnippetMarkers.Ellipsis, snippet);
        Assert.True(snippet.Length < 400);
    }

    [Fact]
    public void Matches_word_prefixes_ignoring_case()
    {
        var snippet = SnippetBuilder.Build("Quarterly Budgeting review", ["budget"]);

        Assert.Equal($"Quarterly {SnippetMarkers.Start}Budgeting{SnippetMarkers.End} review", snippet);
    }

    [Fact]
    public void Starts_at_the_beginning_when_only_the_name_matched()
    {
        var snippet = SnippetBuilder.Build("plain text without the term", ["missing"]);

        Assert.Equal("plain text without the term", snippet);
    }

    [Fact]
    public void Empty_text_gives_an_empty_snippet()
    {
        Assert.Equal(string.Empty, SnippetBuilder.Build(string.Empty, ["a"]));
    }
}
