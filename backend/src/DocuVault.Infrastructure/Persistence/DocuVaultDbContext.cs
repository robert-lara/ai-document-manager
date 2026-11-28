using DocuVault.Domain.Documents;
using DocuVault.Domain.Folders;
using DocuVault.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace DocuVault.Infrastructure.Persistence;

public sealed class DocuVaultDbContext : DbContext
{
    public DocuVaultDbContext(DbContextOptions<DocuVaultDbContext> options)
        : base(options)
    {
    }

    public DbSet<Folder> Folders => Set<Folder>();

    public DbSet<StoredDocument> Documents => Set<StoredDocument>();

    public DbSet<AppUser> Users => Set<AppUser>();

    public DbSet<Invitation> Invitations => Set<Invitation>();

    public DbSet<DocumentGrant> DocumentGrants => Set<DocumentGrant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DocuVaultDbContext).Assembly);
    }
}
