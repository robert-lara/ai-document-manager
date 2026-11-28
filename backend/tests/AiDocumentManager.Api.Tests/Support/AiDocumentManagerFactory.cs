using System.Net;
using Azure.Storage.Blobs;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace AiDocumentManager.Api.Tests.Support;

public sealed class AiDocumentManagerFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "root@example.com";
    public const string AdminPassword = "Root-Password-Strong-1";
    public const string UserPassword = "Correct-Horse-Battery-9";

    private readonly string _suffix = Guid.NewGuid().ToString("N");
    private readonly SemaphoreSlim _administratorLock = new(1, 1);
    private bool _administratorReady;

    public CapturingInvitationEmailSender Invitations { get; } = new();

    public CapturingPasswordResetEmailSender PasswordResets { get; } = new();

    public string Suffix => _suffix;

    public string KeysDirectory => Path.Combine(Path.GetTempPath(), $"ai-document-manager-keys-{_suffix}");

    public string DocumentsContainer => $"docs-{_suffix}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IInvitationEmailSender>(Invitations);
            services.AddSingleton<IPasswordResetEmailSender>(PasswordResets);
        });
        builder.UseSetting("DataProtection:KeysDirectory", KeysDirectory);
        builder.UseSetting("Database:ConnectionString", $"{TestEnvironment.SqlServer};Database=ai_document_manager_{_suffix}");
        builder.UseSetting("FileStorage:ConnectionString", TestEnvironment.Blob);
        builder.UseSetting("FileStorage:ContainerName", DocumentsContainer);
        builder.UseSetting("Setup:AdminEmail", AdminEmail);
        builder.UseSetting("App:PublicUrl", "http://localhost");
        builder.UseSetting("Anthropic:ApiKey", string.Empty);
        builder.UseSetting("Security:RequireSecureCookies", "false");
        builder.UseSetting("Security:LoginAttemptsPerMinute", "100000");
    }

    public async Task EnsureAdministratorAsync()
    {
        await _administratorLock.WaitAsync();

        try
        {
            if (_administratorReady)
            {
                return;
            }

            var accepted = await new ApiSession(this).PostAsync(
                "/api/auth/accept-invitation",
                new { token = Invitations.LatestTokenFor(AdminEmail), displayName = "Root", password = AdminPassword });

            Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
            _administratorReady = true;
        }
        finally
        {
            _administratorLock.Release();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DeleteTestResources();
        }

        base.Dispose(disposing);
    }

    private void DeleteTestResources()
    {
        try
        {
            using var scope = Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<AiDocumentManagerDbContext>().Database.EnsureDeleted();

            var blobs = new BlobServiceClient(TestEnvironment.Blob);
            blobs.GetBlobContainerClient(DocumentsContainer).DeleteIfExists();

            if (Directory.Exists(KeysDirectory))
            {
                Directory.Delete(KeysDirectory, recursive: true);
            }
        }
        catch (Exception)
        {
        }
    }
}
