using AiDocumentManager.Api.Setup;
using AiDocumentManager.Infrastructure.Email;
using AiDocumentManager.Infrastructure.Persistence;
using AiDocumentManager.Infrastructure.Storage;

namespace AiDocumentManager.Api.Tests;

public sealed class StartupChecksTests
{
    [Fact]
    public void Missing_settings_are_named_in_one_clear_message()
    {
        var failure = Assert.Throws<InvalidOperationException>(() =>
            StartupChecks.RequireConfiguration(new DatabaseOptions(), new FileStorageOptions(), new SendGridOptions(), string.Empty, string.Empty, isDevelopment: false));

        Assert.Contains("Database__ConnectionString", failure.Message);
        Assert.Contains("FileStorage__ConnectionString", failure.Message);
        Assert.Contains("SendGrid__ApiKey", failure.Message);
        Assert.Contains("Setup__AdminEmail", failure.Message);
        Assert.Contains("App__PublicUrl", failure.Message);
    }

    [Fact]
    public void Development_does_not_need_sendgrid_but_always_needs_the_database_and_storage()
    {
        var failure = Assert.Throws<InvalidOperationException>(() =>
            StartupChecks.RequireConfiguration(new DatabaseOptions(), new FileStorageOptions(), new SendGridOptions(), "admin@example.com", string.Empty, isDevelopment: true));

        Assert.DoesNotContain("SendGrid", failure.Message);

        var database = new DatabaseOptions { ConnectionString = "Server=x" };
        var storage = new FileStorageOptions { ConnectionString = "UseDevelopmentStorage=true" };

        StartupChecks.RequireConfiguration(database, storage, new SendGridOptions(), "admin@example.com", string.Empty, isDevelopment: true);
    }

    [Fact]
    public void A_full_production_configuration_passes()
    {
        var database = new DatabaseOptions { ConnectionString = "Server=x" };
        var storage = new FileStorageOptions { AccountUrl = "https://account.blob.core.windows.net" };
        var sendGrid = new SendGridOptions { ApiKey = "key", FromEmail = "from@example.com" };

        StartupChecks.RequireConfiguration(database, storage, sendGrid, "admin@example.com", "https://docs.example.com", isDevelopment: false);
    }
}
