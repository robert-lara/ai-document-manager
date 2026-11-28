using AiDocumentManager.Domain.Documents;
using AiDocumentManager.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiDocumentManager.Infrastructure.Persistence.Configurations;

internal sealed class DocumentGrantConfiguration : IEntityTypeConfiguration<DocumentGrant>
{
    public void Configure(EntityTypeBuilder<DocumentGrant> builder)
    {
        builder.ToTable("DocumentGrants");
        builder.HasKey(grant => new { grant.DocumentId, grant.UserId });
        builder.Property(grant => grant.GrantedAtUtc).HasConversion(UtcDateTimeConversion.Instance).IsRequired();
        builder.Ignore(grant => grant.GrantsNothing);
        builder.HasIndex(grant => grant.UserId);
        builder.HasOne<StoredDocument>()
            .WithMany()
            .HasForeignKey(grant => grant.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(grant => grant.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
