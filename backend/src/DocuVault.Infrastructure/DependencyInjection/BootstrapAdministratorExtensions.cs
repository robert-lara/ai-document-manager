using DocuVault.Application.Abstractions;
using DocuVault.Domain.Users;
using DocuVault.Infrastructure.Persistence;
using DocuVault.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DocuVault.Infrastructure.DependencyInjection;

public static class BootstrapAdministratorExtensions
{
    public static async Task BootstrapAdministratorAsync(this IServiceProvider services, BootstrapOptions options)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<DocuVaultDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Bootstrap");

        if (!await context.Users.AnyAsync())
        {
            if (!options.IsConfigured)
            {
                logger.LogWarning(
                    "No users exist and Bootstrap:Email / Bootstrap:Password are not set (password needs {Length}+ characters). Nobody can sign in until they are configured.",
                    PasswordRules.MinimumLength);

                return;
            }

            await CreateFirstSystemAdministratorAsync(scope.ServiceProvider, context, options);
            logger.LogInformation("Created the first System Admin account for {Email}.", EmailRules.Normalize(options.Email));
        }

        await ClaimUnownedItemsAsync(context);
    }

    private static async Task CreateFirstSystemAdministratorAsync(
        IServiceProvider services,
        DocuVaultDbContext context,
        BootstrapOptions options)
    {
        var hasher = services.GetRequiredService<IPasswordHasher>();
        var clock = services.GetRequiredService<TimeProvider>();
        var user = AppUser.Create(
            options.Email,
            options.DisplayName,
            hasher.Hash(options.Password),
            UserRole.SystemAdmin,
            clock.GetUtcNow().UtcDateTime);

        context.Users.Add(user);
        await context.SaveChangesAsync();
    }

    private static async Task ClaimUnownedItemsAsync(DocuVaultDbContext context)
    {
        var ownerId = await context.Users
            .Where(user => user.Role == UserRole.SystemAdmin)
            .OrderBy(user => user.CreatedAtUtc)
            .Select(user => user.Id)
            .FirstOrDefaultAsync();

        if (ownerId == Guid.Empty)
        {
            return;
        }

        await context.Folders
            .Where(folder => folder.OwnerId == Guid.Empty)
            .ExecuteUpdateAsync(setters => setters.SetProperty(folder => folder.OwnerId, ownerId));
        await context.Documents
            .Where(document => document.OwnerId == Guid.Empty)
            .ExecuteUpdateAsync(setters => setters.SetProperty(document => document.OwnerId, ownerId));
    }
}
