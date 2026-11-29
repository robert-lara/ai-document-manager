using AiDocumentManager.Domain.Audit;
using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Domain.Folders;
using AiDocumentManager.Domain.Settings;
using AiDocumentManager.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AiDocumentManager.Infrastructure.Persistence;

public sealed class AiDocumentManagerDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public AiDocumentManagerDbContext(DbContextOptions<AiDocumentManagerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Folder> Folders => Set<Folder>();

    public DbSet<StoredDocument> Documents => Set<StoredDocument>();

    public DbSet<Invitation> Invitations => Set<Invitation>();

    public DbSet<DocumentGrant> DocumentGrants => Set<DocumentGrant>();

    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    public DbSet<SecurityPolicy> SecurityPolicies => Set<SecurityPolicy>();

    internal DbSet<PendingFileDeletion> PendingFileDeletions => Set<PendingFileDeletion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AiDocumentManagerDbContext).Assembly);
        modelBuilder.UseOpenIddict<Guid>();
    }
}
