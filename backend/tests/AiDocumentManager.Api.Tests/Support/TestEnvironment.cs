namespace AiDocumentManager.Api.Tests.Support;

public static class TestEnvironment
{
    public static string SqlServer => Require("AI_DOCUMENT_MANAGER_TEST_SQLSERVER");

    public static string Blob => Require("AI_DOCUMENT_MANAGER_TEST_BLOB");

    private static string Require(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);

        return string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException($"Set {name} to run the tests. See CONTRIBUTING.md.")
            : value;
    }
}
