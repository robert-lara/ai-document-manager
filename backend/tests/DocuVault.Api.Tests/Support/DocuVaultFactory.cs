using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;

namespace DocuVault.Api.Tests.Support;

public sealed class DocuVaultFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "root@example.com";
    public const string AdminPassword = "Root-Password-Strong-1";
    public const string UserPassword = "Correct-Horse-Battery-9";

    private readonly string _dataDirectory = Path.Combine(Path.GetTempPath(), "docuvault-tests-" + Guid.NewGuid().ToString("N"));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("DataDirectory", _dataDirectory);
        builder.UseSetting("Bootstrap:Email", AdminEmail);
        builder.UseSetting("Bootstrap:Password", AdminPassword);
        builder.UseSetting("Bootstrap:DisplayName", "Root");
        builder.UseSetting("Anthropic:ApiKey", string.Empty);
        builder.UseSetting("Security:RequireSecureCookies", "false");
        builder.UseSetting("Security:LoginAttemptsPerMinute", "100000");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        try
        {
            Directory.Delete(_dataDirectory, recursive: true);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
