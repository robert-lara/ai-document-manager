using AiDocumentManager.Domain.Users;
using AiDocumentManager.Infrastructure.Email;
using AiDocumentManager.Infrastructure.Persistence;
using AiDocumentManager.Infrastructure.Storage;

namespace AiDocumentManager.Api.Setup;

public static class StartupChecks
{
    public static void RequireConfiguration(
        DatabaseOptions database,
        FileStorageOptions fileStorage,
        SendGridOptions sendGrid,
        string adminEmail,
        string publicUrl,
        bool isDevelopment)
    {
        var missing = new List<string>();

        if (string.IsNullOrWhiteSpace(database.ConnectionString))
        {
            missing.Add("Database__ConnectionString (your SQL Server or Azure SQL connection string)");
        }

        if (string.IsNullOrWhiteSpace(fileStorage.ConnectionString) && string.IsNullOrWhiteSpace(fileStorage.AccountUrl))
        {
            missing.Add("FileStorage__ConnectionString (your Azure Blob Storage connection string)");
        }

        if (!isDevelopment && !sendGrid.IsConfigured)
        {
            missing.Add("SendGrid__ApiKey and SendGrid__FromEmail (your SendGrid key and a verified sender address)");
        }

        if (EmailRules.FindViolations(adminEmail).Count > 0)
        {
            missing.Add("Setup__AdminEmail (the email address of the first administrator)");
        }

        if (!isDevelopment && !Uri.TryCreate(publicUrl, UriKind.Absolute, out _))
        {
            missing.Add("App__PublicUrl (the site's address, for example https://docs.example.com)");
        }

        if (missing.Count > 0)
        {
            throw new InvalidOperationException(
                $"AI Document Manager is missing required settings. Set these environment variables and start it again: {string.Join("; ", missing)}.");
        }
    }
}
